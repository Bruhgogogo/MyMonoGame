using Microsoft.Xna.Framework;
using MonoGame.Extended;
using MonoGame.Extended.Collisions;
using System;
using System.Runtime.CompilerServices;

namespace MonoEngine.Class
{
    /// <summary>
    /// Adapter bridging a CollisionShape2D to the engine's collision world, carrying a back-reference to its owner GameObject.
    /// </summary>
    public sealed class MonoCollisionActor : ICollisionActor
    {
        static private int internalID = 0;

        /// <summary>
        /// The unique identifier assigned to this actor.
        /// </summary>
        public int Id { get; }

        public CollisionShape2D shape;
        public CollisionShape2D Shape => shape;

        /// <summary>
        /// The GameObject that owns this actor.
        /// </summary>
        public GameObject GO;

        public MonoCollisionActor(CollisionShape2D collisionShape, GameObject go)
        {
            Id = ++internalID;
            shape = collisionShape;
            GO = go;
        }
    }

    /// <summary>
    /// Base component that maintains a CollisionShape2D in the collision world, tracking transform changes and offset adjustments.
    /// </summary>
    public class Collider : Behaviour
    {
        public Transform transform;

        private Vector2 positionOffset = Vector2.Zero;

        /// <summary>
        /// Gets or sets a local-space position offset applied to the generated shape.
        /// </summary>
        public Vector2 PositionOffset
        {
            get => positionOffset;
            set
            {
                if (positionOffset == value)
                {
                    return;
                }

                positionOffset = value;
                offsetDirty = true;
            }
        }

        private float rotationOffset = 0.0f;

        /// <summary>
        /// Gets or sets a rotation offset in radians applied to the generated shape.
        /// </summary>
        public float RotationOffset
        {
            get => rotationOffset;
            set
            {
                if (rotationOffset == value)
                {
                    return;
                }

                rotationOffset = value;
                offsetDirty = true;
            }
        }

        private Vector2 scaleOffset = Vector2.One;

        /// <summary>
        /// Gets or sets a scale offset multiplied into the generated shape's size.
        /// </summary>
        public Vector2 ScaleOffset
        {
            get => scaleOffset;
            set
            {
                if (scaleOffset == value)
                {
                    return;
                }

                scaleOffset = value;
                offsetDirty = true;
            }
        }

        private bool isStatic = true;

        /// <summary>
        /// Gets or sets whether this collider is static. Cannot be changed after the component has started.
        /// </summary>
        public bool IsStatic
        {
            get
            {
                return isStatic;
            }
            set
            {
                if (Started)
                {
                    return;
                }

                isStatic = value;
            }
        }

        /// <summary>
        /// The current collision shape, rebuilt when the transform or offsets change.
        /// </summary>
        public CollisionShape2D Shape
        {
            get
            {
                return collisionActor.shape;
            }
        }

        protected MonoCollisionActor collisionActor;

        /// <summary>
        /// The collision-world actor backing this collider.
        /// </summary>
        public MonoCollisionActor CollisionActor
        {
            get
            {
                return collisionActor;
            }
        }

        protected Vector2 lastPosition;
        protected Vector2 lastScale;
        protected float lastRotation;

        private bool offsetDirty = false;

        public override void Awake()
        {
            transform = GetOrAddComponent<Transform>();
            RecordLastTransform();

            collisionActor = new MonoCollisionActor(BuildCollisionShape(), GO);
        }

        public override void Start()
        {
            PhysicalEngine.CollisionWorld.Insert(collisionActor, IsStatic ? PhysicalEngine.STATIC_LAYER_NAME : PhysicalEngine.MOVEABLE_LAYER_NAME);
        }

        public override void FixedUpdate(GameTime gameTime)
        {
            if (IsStatic)
            {
                return;
            }

            if (IsTransformChanged())
            {
                RecordLastTransform();
                collisionActor.shape = BuildCollisionShape();
            }

            if (offsetDirty)
            {
                offsetDirty = false;
                collisionActor.shape = BuildCollisionShape();
            }
        }

        protected override void OnDestroy()
        {
            if (PhysicalEngine.CollisionWorld.Contains(collisionActor))
            {
                PhysicalEngine.CollisionWorld.Remove(collisionActor);
            }
        }

        /// <summary>
        /// Returns whether the tracked transform has changed since the last record.
        /// </summary>
        protected bool IsTransformChanged()
        {
            return lastPosition != transform.Position || lastScale != transform.Scale || lastRotation != transform.Rotation;
        }

        /// <summary>
        /// Snapshots the current transform for change detection.
        /// </summary>
        protected void RecordLastTransform()
        {
            lastPosition = transform.Position;
            lastScale = transform.Scale;
            lastRotation = transform.Rotation;
        }

        /// <summary>
        /// Tests whether this collider's shape intersects another collider's shape.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IntersectsWith(Collider otherCollider)
        {
            return Shape.Intersects(otherCollider.Shape);
        }

        /// <summary>
        /// Tests whether this collider's shape intersects a line.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IntersectsWith(Line2D line2D)
        {
            return Shape.Intersects(line2D);
        }

        /// <summary>
        /// Tests whether this collider's shape intersects a line segment.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IntersectsWith(LineSegment2D lineSegment2D)
        {
            return Shape.Intersects(lineSegment2D);
        }

        /// <summary>
        /// Tests whether this collider's shape intersects a ray.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IntersectsWith(Ray2D ray2D)
        {
            return Shape.Intersects(ray2D);
        }

        /// <summary>
        /// Tests intersection with a line segment and returns the entry and exit parametric times.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IntersectsWith(LineSegment2D lineSegment2D, out float? TimeMin, out float? TimeMax)
        {
            return Shape.Intersects(lineSegment2D, out TimeMin, out TimeMax);
        }

        /// <summary>
        /// Tests intersection with a ray and returns the entry and exit parametric times.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IntersectsWith(Ray2D ray2D, out float? TimeMin, out float? TimeMax)
        {
            return Shape.Intersects(ray2D, out TimeMin, out TimeMax);
        }

        /// <summary>
        /// Tests whether this collider's bounding box intersects another collider's bounding box.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool BoundingBoxIntersectsWith(Collider otherCollider)
        {
            return Shape.BoundingBox.Intersects(otherCollider.Shape.BoundingBox);
        }

        /// <summary>
        /// Tests whether this collider's bounding box intersects a line segment's bounds.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool BoundingBoxIntersectsWith(LineSegment2D lineSegment2D)
        {
            return Shape.BoundingBox.Intersects(lineSegment2D.GetBounds());
        }

        /// <summary>
        /// Resolves a collision between this collider's shape and another collider's shape.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ResovleCollision(Collider otherCollider, out CollisionResult2D result)
        {
            return Shape.TryGetCollision(otherCollider.Shape, out result);
        }

        /// <summary>
        /// Resolves a collision between this collider's bounding box and another collider's bounding box.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ResovleBoundingBoxCollision(Collider otherCollider, out CollisionResult2D result)
        {
            return Shape.BoundingBox.TryGetCollision(otherCollider.Shape.BoundingBox, out result);
        }

        /// <summary>
        /// Builds the collision shape for this collider. Implemented by derived classes.
        /// </summary>
        protected virtual CollisionShape2D BuildCollisionShape() { throw new NotSupportedException("MonoEngine: Attempt to call BuildCollisionShape on base Collider"); }
    }

    /// <summary>
    /// A box-shaped collider generating an oriented bounding box from the transform and offsets.
    /// </summary>
    public class ColliderBox : Collider
    {
        protected override CollisionShape2D BuildCollisionShape()
        {
            float c = MathF.Cos(transform.Rotation + RotationOffset);
            float s = MathF.Sin(transform.Rotation + RotationOffset);

            Vector2 center = transform.Position + PositionOffset;
            Vector2 axisX = new Vector2(c, s);
            Vector2 axisY = new Vector2(-s, c);
            Vector2 halfExtent = transform.Scale * ScaleOffset * 0.5f;

            OrientedBoundingBox2D OBB = new OrientedBoundingBox2D(center, axisX, axisY, halfExtent);
            return new CollisionShape2D(OBB);
        }
    }

    /// <summary>
    /// A circle-shaped collider generating a bounding circle from the transform position and largest scale axis.
    /// </summary>
    public class ColliderSphere : Collider
    {
        protected override CollisionShape2D BuildCollisionShape()
        {
            BoundingCircle2D circle2D = new BoundingCircle2D(transform.Position, MathF.Max(transform.Scale.X, transform.Scale.Y) * MathF.Max(ScaleOffset.X, ScaleOffset.Y));
            return new CollisionShape2D(circle2D);
        }
    }
}