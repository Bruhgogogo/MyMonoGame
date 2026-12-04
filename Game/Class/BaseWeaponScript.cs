using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoEngine;
using MonoEngine.Class;
using MonoEngine.MonoUtils;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using Engine = MonoEngine.MonoEngine;

namespace MyMonoGame.Class
{
    public class BaseWeaponScript : Behaviour
    {
        public Transform transform;
        public SpriteRenderer spriteRenderer;
        public Texture2D WeaponTexture = Engine.ResourceManager.Load<Texture2D>("Models/Weapons/Pistol");
        public SoundEffect FireSound = Engine.ResourceManager.Load<SoundEffect>("SFX/Weapons/PistolFire");

        public Vector2 WeaponOffset = new Vector2(0.8f, 0.0f);
        public Vector2 WeaponScale = new Vector2(0.9f, 0.75f);
        public Vector2 FireAttachmentOffset = new Vector2(0.45f, 0.0f);

        public bool Flip = false;
        public float MOA = 7.0f;
        public float RPM = 600.0f;
        public float MaxDistance = 1500.0f;

        protected float nextFireTime = Engine.TimeManager.CurrentTime;

        private GameObject fireAttachmentObject;
        private Transform fireAttachmentTransform;
        private AudioSource fireAudioSource;

        public override void Awake()
        {
            fireAttachmentObject = new GameObject("fireAttachmentObject");
            fireAttachmentObject.Parent = GO;

            fireAttachmentTransform = fireAttachmentObject.GetOrAddComponent<Transform>();
            fireAudioSource = fireAttachmentObject.GetOrAddComponent<AudioSource>();

            fireAudioSource.Is3D = true;

            transform = GetOrAddComponent<Transform>();
            spriteRenderer = GetOrAddComponent<SpriteRenderer>();
        }

        public override void Start()
        {
            fireAttachmentTransform.LocalPosition = FireAttachmentOffset;

            fireAudioSource.Clip = FireSound;

            spriteRenderer.Origin = new Vector2(0.5f, 0.5f);
            spriteRenderer.Texture = WeaponTexture;

            transform.Scale = WeaponScale;
        }

        public override void Update(GameTime gameTime)
        {
            spriteRenderer.FlipY = !Flip;
        }

        public virtual void PlayFireSound()
        {
            fireAudioSource.PlayNoneBlock();
        }

        public virtual float GetNextFireTime()
        {
            return nextFireTime;
        }

        public virtual void SetNextFireTime(float duration)
        {
            nextFireTime = Engine.TimeManager.CurrentTime + duration;
        }

        public virtual void Shoot()
        {
            if (Engine.TimeManager.CurrentTime < GetNextFireTime())
                return;

            SetNextFireTime(60.0f / RPM);
            PlayFireSound();

            RaycastParams raycastParams = new RaycastParams(new HashSet<MonoCollisionActor>(), PhysicsFilter.Exclude, PhysicsBroadphaseFilter.All);
            Vector2 origin = GetFirePos();
            Vector2 direction = GetFireDirection(origin);

            BulletManager.FireBullet(origin, direction, MaxDistance, MOA, raycastParams);
        }

        private Vector2 GetFirePos()
        {
            return fireAttachmentTransform.Position;
        }

        private Vector2 GetFireDirection(Vector2 origin)
        {
            Camera main = Camera.Main;
            if (!main)
                return Vector2.Zero;

            MouseState mouseState = Mouse.GetState();
            Vector2 mouseWorldPos = main.ScreenToWorld(new Vector2(mouseState.X, mouseState.Y));

            return Vector2Ex.DirectionTo(origin, mouseWorldPos);
        }
    }
}