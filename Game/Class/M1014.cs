using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;

using Engine = MonoEngine.MonoEngine;

namespace MyMonoGame.Class
{
    public class M1014 : BaseWeaponScript
    {
        public override void Awake()
        {
            WeaponTexture = Engine.ResourceManager.Load<Texture2D>("Models/Weapons/Shotgun");
            FireSound = Engine.ResourceManager.Load<SoundEffect>("SFX/Weapons/ShotgunFire");

            WeaponOffset = new Vector2(1.0f, 0.0f);
            WeaponScale = new Vector2(1.8f, 1.5f);
            FireAttachmentOffset = new Vector2(0.6f, 0.0f);

            MOA = 45.0f;
            RPM = 300.0f;
            MaxDistance = 400.0f;
            ReloadTime = 1.7f;
            MaxClips = 4;
            MaxAmmos = 12;
            ChamberedClip = 1;
            ClipCostPerShoot = 1;
            NumberOfBullets = 9;
            CurrentFireMode = FireMode.Semi;

            base.Awake();
        }
    }
}
