using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;

using MonoEngine;

using Engine = MonoEngine.MonoEngine;

namespace MyMonoGame.Class
{
    public class M1911 : BaseWeaponScript
    {
        private bool holdLeftMouse = false;

        public override void Awake()
        {
            WeaponTexture = Engine.ResourceManager.Load<Texture2D>("Models/Weapons/Pistol");
            FireSound = Engine.ResourceManager.Load<SoundEffect>("SFX/Weapons/PistolFire");

            WeaponOffset = new Vector2(0.8f, 0.0f);
            WeaponScale = new Vector2(0.9f, 0.65f);
            FireAttachmentOffset = new Vector2(0.45f, 0.0f);

            MOA = 7.0f;
            RPM = 600.0f;
            MaxDistance = 1500.0f;
            MaxClips = 8;
            MaxAmmos = 24;
            ChamberedClip = 1;

            base.Awake();
        }

        protected override bool CanPrimaryAttack()
        {
            if (holdLeftMouse)
                return false;

            if (Engine.TimeManager.CurrentTime < GetNextFireTime())
                return false;

            if (GetClips() == 0)
            {
                DryFire();
                return false;
            }

            return true;
        }

        public override void PrimaryAttackHold()
        {
            if (!CanPrimaryAttack())
                return;

            holdLeftMouse = true;

            SetNextFireTime(60.0f / RPM);
            PlayFireSound();
            TakeClips(1);
            FireBullet();
        }

        public override void PrimaryAttackRelease()
        {
            holdLeftMouse = false;
        }

        protected override void FireBullet()
        {
            RaycastParams raycastParams = GetWeaponRaycastParams();
            Vector2 origin = GetFirePos();
            Vector2 direction = GetFireDirection(origin);

            BulletManager.FireBullet(origin, direction, MaxDistance, MOA, raycastParams);
        }

        protected override bool CanReload()
        {
            if (GetClips() == MaxClips + ChamberedClip)
                return false;

            if (GetAmmos() == 0)
                return false;

            return true;
        }

        public override void Reload()
        {
            if (!CanReload())
                return;

            bool isEmptyReload = GetClips() == 0;

            int ammoDelta = MaxClips - GetClips();
            if (!isEmptyReload) ammoDelta += ChamberedClip;

            int canTake = int.Min(ammoDelta, GetAmmos());
            if (canTake == 0) return;

            TakeClips(-canTake);
            TakeAmmos(canTake);
        }
    }
}
