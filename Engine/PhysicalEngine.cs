using Microsoft.Xna.Framework;

using MonoEngine.Class;
using MonoEngine.MonoUtils;

using MonoGame.Extended;
using MonoGame.Extended.Collisions;
using MonoGame.Extended.Collisions.Layers;

using System;
using System.Collections.Generic;

namespace MonoEngine
{
    public enum PhysicsFilter
    {
        Exclude,
        Include,
    }
    
    public enum PhysicsBroadphaseFilter
    {
        Static,
        Movable,
        All,
    }

    public readonly struct RaycastResult
    {
        public readonly GameObject GameObject;
        public readonly MonoCollisionActor MonoCollisionActor;
        public readonly Vector2 ContactPoint;
        public readonly Vector2 Normal;
        public readonly Vector2 Direction;
        public readonly float Distance;
        public readonly float Fraction;
        public readonly float ExitFraction;
        public readonly bool Hit;

        public RaycastResult(GameObject gameObject, MonoCollisionActor monoCollisionActor, Vector2 contactPoint, Vector2 normal, Vector2 direction, float distance, float fraction, float exitFraction, bool hit)
        {
            GameObject = gameObject;
            MonoCollisionActor = monoCollisionActor;
            ContactPoint = contactPoint;
            Normal = normal;
            Direction = direction;
            Distance = distance;
            Fraction = fraction;
            ExitFraction = exitFraction;
            Hit = hit;
        }

        public RaycastResult()
        {
            GameObject = null;
            MonoCollisionActor = null;
            ContactPoint = Vector2.Zero;
            Normal = Vector2.Zero;
            Direction = Vector2.Zero;
            Distance = 0.0f;
            Fraction = 0.0f;
            ExitFraction = 0.0f;
            Hit = false;
        }
    }

    public struct RaycastParams
    {
        public HashSet<MonoCollisionActor> FilterColliders;
        public PhysicsFilter FilterType;
        public PhysicsBroadphaseFilter BroadPhaseFilterType;

        public RaycastParams()
        {
            FilterColliders = new HashSet<MonoCollisionActor>();
            FilterType = PhysicsFilter.Exclude;
            BroadPhaseFilterType = PhysicsBroadphaseFilter.All;
        }

        public RaycastParams(HashSet<MonoCollisionActor> filterColliders, PhysicsFilter filterType = PhysicsFilter.Exclude, PhysicsBroadphaseFilter broadPhaseFilterType = PhysicsBroadphaseFilter.All)
        {
            FilterColliders = filterColliders;
            FilterType = filterType;
            BroadPhaseFilterType = broadPhaseFilterType;
        }
    }

    public readonly struct OverlapResult
    {
        public readonly GameObject GameObject;
        public readonly MonoCollisionActor MonoCollisionActor;
        public readonly Vector2 Normal;
        public readonly Vector2 MinimumTranslationVector;
        public readonly float PenetrationDepth;

        public OverlapResult(GameObject gameObject, MonoCollisionActor monoCollisionActor, Vector2 normal, Vector2 minimumTranslationVector, float penetrationDepth)
        {
            GameObject = gameObject;
            MonoCollisionActor = monoCollisionActor;
            Normal = normal;
            MinimumTranslationVector = minimumTranslationVector;
            PenetrationDepth = penetrationDepth;
        }

        public OverlapResult()
        {
            GameObject = null;
            MonoCollisionActor = null;
            Normal = Vector2.Zero;
            MinimumTranslationVector = Vector2.Zero;
            PenetrationDepth = 0.0f;
        }
    }

    public struct OverlapParams
    {
        public HashSet<MonoCollisionActor> FilterColliders;
        public PhysicsFilter FilterType;
        public PhysicsBroadphaseFilter BroadPhaseFilterType;

        public OverlapParams()
        {
            FilterColliders = new HashSet<MonoCollisionActor>();
            FilterType = PhysicsFilter.Exclude;
            BroadPhaseFilterType = PhysicsBroadphaseFilter.All;
        }

        public OverlapParams(HashSet<MonoCollisionActor> filterColliders, PhysicsFilter filterType = PhysicsFilter.Exclude, PhysicsBroadphaseFilter broadPhaseFilterType = PhysicsBroadphaseFilter.All)
        {
            FilterColliders = filterColliders;
            FilterType = filterType;
            BroadPhaseFilterType = broadPhaseFilterType;
        }
    }

    public sealed class PhysicalEngine
    {
        static public CollisionWorld2D CollisionWorld { get; private set; }

        public const string STATIC_LAYER_NAME = "StaticLayer";
        public const string MOVEABLE_LAYER_NAME = "MoveableLayer";

        private readonly SizeF STATIC_LAYER_GRID_SIZE = new SizeF(256.0f, 256.0f);
        private readonly SizeF MOVEABLE_LAYER_GRID_SIZE = new SizeF(256.0f, 256.0f);

        private static readonly HashSet<MonoCollisionActor> EMPTY_ACTOR_HASH_SET = new HashSet<MonoCollisionActor>();

        static private Layer staticLayer;
        static private Layer moveableLayer;

        public PhysicalEngine()
        {
            CollisionWorld = new CollisionWorld2D();

            SpatialHash staticSpatial = new SpatialHash(STATIC_LAYER_GRID_SIZE);
            SpatialHash moveableSpatial = new SpatialHash(MOVEABLE_LAYER_GRID_SIZE);

            staticLayer = new Layer(staticSpatial) { IsDynamic = false };
            moveableLayer = new Layer(moveableSpatial) { IsDynamic = true };

            CollisionWorld.AddLayer(STATIC_LAYER_NAME, staticLayer);
            CollisionWorld.AddLayer(MOVEABLE_LAYER_NAME, moveableLayer);
            CollisionWorld.EnableCollisionBetweenLayers(STATIC_LAYER_NAME, MOVEABLE_LAYER_NAME);
            CollisionWorld.EnableCollisionBetweenLayers(MOVEABLE_LAYER_NAME, MOVEABLE_LAYER_NAME);
        }

        ref struct OverlapState
        {
            public MonoCollisionActor Target;
            public List<OverlapResult> Results;
            public OverlapParams Params;
        }

        /// <summary>
        /// Returns all colliders overlapping the given collider, filtered by the supplied parameters.
        /// </summary>
        static public List<OverlapResult> OverlapCollider(MonoCollisionActor targetMonoCollisionActor, OverlapParams overlapParams)
        {
            List<OverlapResult> results = new List<OverlapResult>();

            if (targetMonoCollisionActor == null)
            {
                return results;
            }

            OverlapState state = new OverlapState
            {
                Target = targetMonoCollisionActor,
                Params = overlapParams,
                Results = results,
            };

            void QueryLayer(Layer layer, ref OverlapState overlapState)
            {
                IEnumerable<ICollisionActor> query = layer.Space.Query(overlapState.Target.shape.BoundingBox);

                foreach (ICollisionActor colliderActor in query)
                {
                    MonoCollisionActor monoCollisionActor = (MonoCollisionActor)colliderActor;

                    if (monoCollisionActor == overlapState.Target)
                    {
                        continue;
                    }

                    bool shouldSkip = overlapState.Params.FilterType switch
                    {
                        PhysicsFilter.Include => !overlapState.Params.FilterColliders.Contains(monoCollisionActor),
                        PhysicsFilter.Exclude => overlapState.Params.FilterColliders.Contains(monoCollisionActor),
                        _ => false
                    };

                    if (shouldSkip)
                    {
                        continue;
                    }

                    CollisionShape2D shape2D = monoCollisionActor.shape;
                    if (!overlapState.Target.shape.TryGetCollision(shape2D, out CollisionResult2D result))
                    {
                        continue;
                    }

                    overlapState.Results.Add(new OverlapResult(monoCollisionActor.GO, monoCollisionActor, result.Normal, result.MinimumTranslationVector, result.PenetrationDepth));
                }
            }

            if (overlapParams.BroadPhaseFilterType == PhysicsBroadphaseFilter.Static || overlapParams.BroadPhaseFilterType == PhysicsBroadphaseFilter.All)
            {
                QueryLayer(staticLayer, ref state);
            }

            if (overlapParams.BroadPhaseFilterType == PhysicsBroadphaseFilter.Movable || overlapParams.BroadPhaseFilterType == PhysicsBroadphaseFilter.All)
            {
                QueryLayer(moveableLayer, ref state);
            }

            return results;
        }

        /// <summary>
        /// Returns all colliders overlapping the given collider across all layers, with no collider filtering.
        /// </summary>
        static public List<OverlapResult> OverlapCollider(MonoCollisionActor targetMonoCollisionActor)
        {
            OverlapParams overlapParams = new OverlapParams(EMPTY_ACTOR_HASH_SET, PhysicsFilter.Exclude, PhysicsBroadphaseFilter.All);
            return OverlapCollider(targetMonoCollisionActor, overlapParams);
        }

        /// <summary>
        /// Returns all colliders overlapping an oriented box, filtered by the supplied parameters.
        /// </summary>
        static public List<OverlapResult> OverlapBox(Vector2 center, Vector2 size, float rotation, OverlapParams overlapParams)
        {
            float c = MathF.Cos(rotation);
            float s = MathF.Sin(rotation);

            Vector2 axisX = new Vector2(c, s);
            Vector2 axisY = new Vector2(-s, c);
            Vector2 halfExtent = size * 0.5f;

            OrientedBoundingBox2D OBB = new OrientedBoundingBox2D(center, axisX, axisY, halfExtent);
            CollisionShape2D collisionShape = new CollisionShape2D(OBB);

            MonoCollisionActor monoCollisionActor = new MonoCollisionActor(collisionShape, null);
            return OverlapCollider(monoCollisionActor, overlapParams);
        }

        /// <summary>
        /// Returns all colliders overlapping an oriented box across all layers, with no collider filtering.
        /// </summary>
        static public List<OverlapResult> OverlapBox(Vector2 center, Vector2 size, float rotation)
        {
            OverlapParams overlapParams = new OverlapParams(EMPTY_ACTOR_HASH_SET, PhysicsFilter.Exclude, PhysicsBroadphaseFilter.All);
            return OverlapBox(center, size, rotation, overlapParams);
        }

        /// <summary>
        /// Returns all colliders overlapping a circle, filtered by the supplied parameters.
        /// </summary>
        static public List<OverlapResult> OverlapSphere(Vector2 center, float radius, OverlapParams overlapParams)
        {
            BoundingCircle2D circle2D = new BoundingCircle2D(center, radius);
            CollisionShape2D collisionShape = new CollisionShape2D(circle2D);

            MonoCollisionActor monoCollisionActor = new MonoCollisionActor(collisionShape, null);
            return OverlapCollider(monoCollisionActor, overlapParams);
        }

        /// <summary>
        /// Returns all colliders overlapping a circle across all layers, with no collider filtering.
        /// </summary>
        static public List<OverlapResult> OverlapSphere(Vector2 center, float radius)
        {
            OverlapParams overlapParams = new OverlapParams(EMPTY_ACTOR_HASH_SET, PhysicsFilter.Exclude, PhysicsBroadphaseFilter.All);
            return OverlapSphere(center, radius, overlapParams);
        }

        ref struct RaycastState
        {
            public GameObject BestGameObject;
            public MonoCollisionActor BestMonoCollision;
            public float BestEnterTime;
            public float BestExitTime;
        }

        /// <summary>
        /// Casts a ray and returns the closest hit, filtered by the supplied parameters.
        /// </summary>
        static public RaycastResult Raycast(Vector2 origin, Vector2 direction, RaycastParams raycastParams)
        {
            if (direction == Vector2.Zero)
            {
                return new RaycastResult();
            }

            LineSegment2D lineSegment = new LineSegment2D(origin, origin + direction);

            RaycastState state = new RaycastState
            {
                BestGameObject = null,
                BestMonoCollision = null,
                BestEnterTime = float.MaxValue,
                BestExitTime = float.MaxValue,
            };

            void QueryLayer(Layer layer, ref RaycastState raycastState)
            {
                IEnumerable<ICollisionActor> query = layer.Space.Query(lineSegment.GetBounds());

                foreach (ICollisionActor colliderActor in query)
                {
                    MonoCollisionActor monoCollisionActor = (MonoCollisionActor)colliderActor;

                    bool shouldSkip = raycastParams.FilterType switch
                    {
                        PhysicsFilter.Include => !raycastParams.FilterColliders.Contains(monoCollisionActor),
                        PhysicsFilter.Exclude => raycastParams.FilterColliders.Contains(monoCollisionActor),
                        _ => false
                    };

                    if (shouldSkip)
                    {
                        continue;
                    }

                    CollisionShape2D shape2D = monoCollisionActor.shape;
                    if (!shape2D.Intersects(lineSegment, out float? enterTime, out float? exitTime))
                    {
                        continue;
                    }

                    float currentEnterTime = (float)enterTime;

                    if (currentEnterTime < raycastState.BestEnterTime)
                    {
                        raycastState.BestEnterTime = currentEnterTime;
                        raycastState.BestExitTime = (float)exitTime;
                        raycastState.BestGameObject = monoCollisionActor.GO;
                        raycastState.BestMonoCollision = monoCollisionActor;
                    }
                }
            }

            if (raycastParams.BroadPhaseFilterType == PhysicsBroadphaseFilter.Static || raycastParams.BroadPhaseFilterType == PhysicsBroadphaseFilter.All)
            {
                QueryLayer(staticLayer, ref state);
            }

            if (raycastParams.BroadPhaseFilterType == PhysicsBroadphaseFilter.Movable || raycastParams.BroadPhaseFilterType == PhysicsBroadphaseFilter.All)
            {
                QueryLayer(moveableLayer, ref state);
            }

            if (!state.BestGameObject)
            {
                return new RaycastResult();
            }

            Vector2 enterPoint = lineSegment.GetPoint(state.BestEnterTime);
            Vector2 exitPoint = lineSegment.GetPoint(state.BestExitTime);
            Vector2 center = (enterPoint + exitPoint) * 0.5f;

            Vector2 rayDirection = lineSegment.Direction;
            Vector2 lateralAxis = new Vector2(-rayDirection.Y, rayDirection.X);

            CollisionShape2D bestColliderShape = state.BestMonoCollision.Shape;
            Vector2 boundsSize = bestColliderShape.BoundingBox.Max - bestColliderShape.BoundingBox.Min;

            float characteristicLength = MathF.Max(boundsSize.X, boundsSize.Y);
            float probeHalfLength = MathFEx.Clamp(characteristicLength * 1e-4f, 1e-5f, 1e-2f);
            float probeHalfWidth = probeHalfLength;

            OrientedBoundingBox2D probeObb = new OrientedBoundingBox2D(center, rayDirection, lateralAxis, new Vector2(probeHalfLength, probeHalfWidth));
            CollisionShape2D probeShape = new CollisionShape2D(probeObb);

            if (!probeShape.TryGetCollision(bestColliderShape, out CollisionResult2D collisionResult))
            {
                return new RaycastResult();
            }

            return new RaycastResult(state.BestGameObject, state.BestMonoCollision, enterPoint, collisionResult.Normal, rayDirection, (lineSegment.Start - enterPoint).Length(), state.BestEnterTime, state.BestExitTime, true);
        }

        /// <summary>
        /// Casts a ray while honoring a single collider filter, defaulting to excluding it across all layers.
        /// </summary>
        static public RaycastResult Raycast(Vector2 origin, Vector2 direction, MonoCollisionActor collider, PhysicsFilter raycastFilter = PhysicsFilter.Exclude, PhysicsBroadphaseFilter raycastBroadphaseFilter = PhysicsBroadphaseFilter.All)
        {
            HashSet<MonoCollisionActor> filter = new HashSet<MonoCollisionActor> { collider };
            RaycastParams raycastParams = new RaycastParams(filter, raycastFilter, raycastBroadphaseFilter);
            return Raycast(origin, direction, raycastParams);
        }

        /// <summary>
        /// Casts a ray across all layers with no collider filtering.
        /// </summary>
        static public RaycastResult Raycast(Vector2 origin, Vector2 direction)
        {
            RaycastParams raycastParams = new RaycastParams(EMPTY_ACTOR_HASH_SET, PhysicsFilter.Exclude, PhysicsBroadphaseFilter.All);
            return Raycast(origin, direction, raycastParams);
        }

        public void UpdatePhysics(GameTime gameTime)
        {
            CollisionWorld.RebuildDynamicLayers();

            void Query(string firstLayer, string secondLayer)
            {
                foreach (CollisionPair2D pair in CollisionWorld.QueryCollisionPairs(firstLayer, secondLayer))
                {
                    MonoCollisionActor first = (MonoCollisionActor)pair.First;
                    MonoCollisionActor second = (MonoCollisionActor)pair.Second;

                    List<Behaviour> firstBehaviours = first.GO.GetComponents<Behaviour>();
                    List<Behaviour> secondBehaviours = second.GO.GetComponents<Behaviour>();

                    PhysicsBody firstPhysicsBody3D = first.GO.GetComponent<PhysicsBody>();
                    PhysicsBody secondPhysicsBody3D = second.GO.GetComponent<PhysicsBody>();

                    foreach (Behaviour firstBehaviour in firstBehaviours)
                    {
                        firstBehaviour?.OnCollision(pair.FirstResult, second.GO, secondPhysicsBody3D);
                    }

                    foreach (Behaviour secondBehaviour in secondBehaviours)
                    {
                        secondBehaviour?.OnCollision(pair.SecondResult, first.GO, firstPhysicsBody3D);
                    }
                }
            }

            Query(MOVEABLE_LAYER_NAME, STATIC_LAYER_NAME);
            Query(MOVEABLE_LAYER_NAME, MOVEABLE_LAYER_NAME);
        }
    }
}