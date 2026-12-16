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
        protected enum FireMode
        {
            Semi,
            Auto
        }

        public Transform transform;

        public Vector2 WeaponOffset = Vector2.Zero;

        public bool Flip = false;

        protected Texture2D WeaponTexture;

        protected SoundEffect FireSound;
        protected SoundEffect DryFireSound;
        protected SoundEffect ReloadSound;

        protected Vector2 WeaponScale = Vector2.Zero;
        protected Vector2 FireAttachmentOffset = Vector2.Zero;

        protected bool Flip2 = false;
        protected bool FlipX = false;
        protected bool Deployed = false;
        protected bool Reloading = false;

        protected float nextFireTime = Engine.TimeManager.CurrentTime;
        protected float nextReloadTime = Engine.TimeManager.CurrentTime;

        protected float MOA = 0.0f;
        protected float RPM = 1.0f;
        protected float MaxDistance = 0.0f;

        protected float ReloadTime = 0.0f;

        protected FireMode CurrentFireMode = FireMode.Semi;

        protected int MaxClips = 0;
        protected int MaxAmmos = 0;
        protected int ChamberedClip = 0;
        protected int ClipCostPerShoot = 0;

        protected int NumberOfBullets = 0;

        private SpriteRenderer spriteRenderer;

        private GameObject fireAttachmentObject;
        private Transform fireAttachmentTransform;

        private AudioSource fireAudioSource;
        private AudioSource dryFireAudioSource;

        private bool semiAutoLock = false;
        private int currentClips = 0;
        private int currentAmmos = 0;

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

            LoadWeaponParams();

            currentClips = MaxClips;
            currentAmmos = MaxAmmos;
        }

        protected virtual void LoadWeaponParams() { }

        public override void Start()
        {
            fireAttachmentTransform.LocalPosition = FireAttachmentOffset;

            fireAudioSource.Clip = FireSound;
            dryFireAudioSource.Clip = DryFireSound;

            spriteRenderer.Texture = WeaponTexture;

            transform.Scale = WeaponScale;
        }

        public override void Update(GameTime gameTime)
        {
            spriteRenderer.FlipY = Flip2 ? Flip : !Flip;
            spriteRenderer.FlipX = FlipX;

            if (ShouldFinishReload())
            {
                FinishReload();
            }
        }

        protected virtual bool ShouldFinishReload()
        {
            return Engine.TimeManager.CurrentTime >= GetNextReloadTime() && Reloading;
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

        public virtual void AddClips(int number)
        {
            SetClips(currentClips + number);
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

        public virtual void AddAmmos(int number)
        {
            SetAmmos(currentAmmos + number);
        }

        public virtual void Deploy() 
        {
            Deployed = true;
        }

        public virtual void Holster() 
        {
            Deployed = false;
            Reloading = false;
        }

        public virtual void PrimaryAttackHold() 
        {
            if (!CanPrimaryAttack())
            {
                return;
            }

            if (CurrentFireMode == FireMode.Semi)
            {
                semiAutoLock = true;
            }

            SetNextFireTime(60.0f / RPM);
            SetNextReloadTime(60.0f / RPM);
            TakeClips(ClipCostPerShoot);
            PlayFireSound();
            FireBullet();
        }

        public virtual void PrimaryAttackRelease() 
        {
            semiAutoLock = false;
        }

        protected virtual bool CanPrimaryAttack()
        {
            if (Engine.TimeManager.CurrentTime < GetNextFireTime())
            {
                return false;
            }

            if (GetClips() == 0)
            {
                DryFire();
                return false;
            }

            if (semiAutoLock)
            {
                return false;
            }

            return true;
        }

        public virtual void Reload()
        {
            if (!CanReload())
            {
                return;
            }

            if (GetCanTake() == 0)
            {
                return;
            }

            Reloading = true;

            SetNextReloadTime(ReloadTime);
            SetNextFireTime(ReloadTime);
        }

        public virtual void FinishReload()
        {
            Reloading = false;

            int canTake = GetCanTake();
            if (canTake == 0)
            {
                return;
            }

            AddClips(canTake);
            TakeAmmos(canTake);
        }

        protected virtual bool CanReload()
        {
            if (Engine.TimeManager.CurrentTime < GetNextReloadTime())
            {
                return false;
            }

            if (GetClips() == MaxClips + ChamberedClip)
            {
                return false;
            }

            if (GetAmmos() == 0)
            {
                return false;
            }

            return true;
        }

        protected virtual int GetCanTake()
        {
            bool isEmptyReload = GetClips() == 0;

            int ammoDelta = MaxClips - GetClips();
            if (!isEmptyReload)
            {
                ammoDelta += ChamberedClip;
            }

            return int.Min(ammoDelta, GetAmmos());
        }

        protected virtual void FireBullet()
        {
            Vector2 origin = GetFirePosition();
            Vector2 direction = GetFireDirection(origin);

            BulletManager.FireBullet(origin, direction, MaxDistance, MOA, NumberOfBullets);
        }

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

        protected virtual float GetNextReloadTime()
        {
            return nextReloadTime;
        }

        protected virtual void SetNextReloadTime(float duration)
        {
            nextReloadTime = Engine.TimeManager.CurrentTime + duration;
        }

        protected virtual Vector2 GetFirePosition()
        {
            return fireAttachmentTransform.Position;
        }

        protected virtual Vector2 GetFireDirection(Vector2 origin)
        {
            Camera main = Camera.Main;
            if (!main)
            {
                return Vector2.Zero;
            }

            MouseState mouseState = Mouse.GetState();
            Vector2 mouseWorldPos = main.ScreenToWorld(new Vector2(mouseState.X, mouseState.Y));

            return Vector2Ex.DirectionTo(origin, mouseWorldPos);
        }
    }
}