using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

using MonoEngine;
using MonoEngine.Class;
using MonoEngine.MonoUtils;

using Engine = MonoEngine.MonoEngine;

using System.Collections.Generic;

namespace MyMonoGame.Class
{
    public class BaseWeaponScript : Behaviour
    {
        public Transform transform;

        public Vector2 WeaponOffset = Vector2.Zero;

        public bool Flip = false;

        protected Texture2D WeaponTexture;

        protected SoundEffect FireSound;
        protected SoundEffect DryFireSound;
        protected SoundEffect ReloadSound;

        protected Vector2 WeaponScale = Vector2.Zero;
        protected Vector2 FireAttachmentOffset = Vector2.Zero;

        protected float nextFireTime = Engine.TimeManager.CurrentTime;
        protected float MOA = 0.0f;
        protected float RPM = 1.0f;
        protected float MaxDistance = 0.0f;
        protected int MaxClips = 0;
        protected int MaxAmmos = 0;
        protected int ChamberedClip = 0;
        protected int currentClips = 0;
        protected int currentAmmos = 0;

        private SpriteRenderer spriteRenderer;

        private GameObject fireAttachmentObject;
        private Transform fireAttachmentTransform;

        private AudioSource fireAudioSource;
        private AudioSource dryFireAudioSource;

        public override void Awake()
        {
            fireAttachmentObject = new GameObject("fireAttachmentObject");
            fireAttachmentObject.Parent = GO;

            fireAttachmentTransform = fireAttachmentObject.AddComponent<Transform>();
            fireAudioSource = fireAttachmentObject.AddComponent<AudioSource>();
            dryFireAudioSource = fireAttachmentObject.AddComponent<AudioSource>();

            fireAudioSource.Is3D = true;
            dryFireAudioSource.Is3D = true;

            transform = GetOrAddComponent<Transform>();
            spriteRenderer = GetOrAddComponent<SpriteRenderer>();

            currentClips = MaxClips;
            currentAmmos = MaxAmmos;
        }

        public override void Start()
        {
            fireAttachmentTransform.LocalPosition = FireAttachmentOffset;

            fireAudioSource.Clip = FireSound;
            dryFireAudioSource.Clip = DryFireSound;

            spriteRenderer.Origin = new Vector2(0.5f, 0.5f);
            spriteRenderer.Texture = WeaponTexture;

            transform.Scale = WeaponScale;
        }

        public override void Update(GameTime gameTime)
        {
            spriteRenderer.FlipY = !Flip;
        }

        public virtual int GetClips()
        {
            return currentClips;
        }

        public virtual void SetClips(int number)
        {
            currentClips = int.Clamp(number, 0, MaxClips + ChamberedClip);
        }

        public virtual void TakeClips(int number)
        {
            SetClips(currentClips - number);
        }

        public virtual int GetAmmos()
        {
            return currentAmmos;
        }

        public virtual void SetAmmos(int number)
        {
            currentAmmos = int.Clamp(number, 0, MaxAmmos);
        }

        public virtual void TakeAmmos(int number)
        {
            SetAmmos(currentAmmos - number);
        }

        public virtual void PrimaryAttackHold() { }

        public virtual void PrimaryAttackRelease() { }

        public virtual void Reload() { }

        protected virtual void FireBullet() { }

        protected virtual RaycastParams GetWeaponRaycastParams() { return new RaycastParams(new HashSet<MonoCollisionActor>(), PhysicsFilter.Exclude, PhysicsBroadphaseFilter.All); }

        protected virtual bool CanPrimaryAttack() { return false; }

        protected virtual bool CanReload() { return false; }

        protected virtual void PlayFireSound()
        {
            fireAudioSource.PlayNoneBlock();
        }

        protected virtual void DryFire()
        {
            dryFireAudioSource.PlayNoneBlock();
        }

        protected virtual float GetNextFireTime()
        {
            return nextFireTime;
        }

        protected virtual void SetNextFireTime(float duration)
        {
            nextFireTime = Engine.TimeManager.CurrentTime + duration;
        }

        protected virtual Vector2 GetFirePos()
        {
            return fireAttachmentTransform.Position;
        }

        protected virtual Vector2 GetFireDirection(Vector2 origin)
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