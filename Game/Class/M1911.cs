using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;

using Engine = MonoEngine.MonoEngine;

namespace MyMonoGame.Class
{
    public class M1911 : BaseWeaponScript
    {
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
            ReloadTime = 1.7f;
            MaxClips = 8;
            MaxAmmos = 24;
            ChamberedClip = 1;
            ClipCostPerShoot = 1;
            NumberOfBullets = 1;
            CurrentFireMode = FireMode.Semi;

            base.Awake();
        }
    }
}
