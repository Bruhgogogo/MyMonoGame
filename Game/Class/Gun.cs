using Engine = MonoEngine.MonoEngine;

using MonoEngine.Class;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoEngine;
using System;
using MonoEngine.MonoUtils;
using System.Diagnostics;

namespace MyMonoGame.Class
{
    public class GunScript : Behaviour
    {
        const float MOA2Rad = 0.00029088821f;
        const float Rad2MOA = 3437.7468f;

        public Transform transform;
        public SpriteRenderer spriteRenderer;
        public Texture2D WeaponTexture = Engine.ResourceManager.Load<Texture2D>("Models/Weapons/Pistol");

        public Vector2 WeaponOffset = new Vector2(0.8f, 0.0f);
        public Vector2 WeaponScale = new Vector2(0.9f, 0.75f);
        public Vector2 FireAttachmentOffset = new Vector2(0.45f, 0.0f);

        public bool Flip = false;
        public float MOA = 7.0f;
        public float MaxDistance = 1500.0f;

        private GameObject fireAttachmentObject;
        private Transform fireAttachmentTransform;

        public override void Awake()
        {
            fireAttachmentObject = new GameObject("fireAttachmentObject");
            fireAttachmentObject.Parent = GO;

            fireAttachmentTransform = fireAttachmentObject.GetOrAddComponent<Transform>();

            transform = GetOrAddComponent<Transform>();
            spriteRenderer = GetOrAddComponent<SpriteRenderer>();
        }

        public override void Start()
        {
            fireAttachmentTransform.LocalPosition = FireAttachmentOffset;

            spriteRenderer.Origin = new Vector2(0.5f, 0.5f);
            spriteRenderer.Texture = WeaponTexture;

            transform.Scale = WeaponScale;
        }

        public override void Update(GameTime gameTime)
        {
            spriteRenderer.FlipY = !Flip;
        }

        public Vector2 GetFireAttachmentPos()
        {
            return fireAttachmentTransform.Position;
        }

        public Vector2 GetFireAttachmentFoward()
        {
            return fireAttachmentTransform.Forward;
        }

        public void Shoot()
        {
            Vector2 origin = GetFireAttachmentPos();

            float randomFactor = Random.Shared.NextSingle() * 2.0f - 1.0f;
            float halfAngle = MOA * MOA2Rad * 0.5f;
            Vector2 foward = GetFireAttachmentFoward();
            Vector2 direction = Vector2Ex.Rotate(foward, halfAngle * randomFactor);

            RaycastResult raycastResult = PhysicalEngine.Raycast(origin, direction * MaxDistance);
            if (!raycastResult.Hit) return;

            Debug.WriteLine(raycastResult.ContactPoint);
        }
    }
}