using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;

using Engine = MonoEngine.MonoEngine;

namespace MyMonoGame.Class
{
    public class MP5 : BaseWeaponScript
    {
        protected override void LoadWeaponParams()
        {
            WeaponTexture = Engine.ResourceManager.Load<Texture2D>("Models/Weapons/Submachine");
            FireSound = Engine.ResourceManager.Load<SoundEffect>("SFX/Weapons/SubmachineFire");

            WeaponOffset = new Vector2(0.8f, 0.0f);
            WeaponScale = new Vector2(0.9f, 0.65f);
            FireAttachmentOffset = new Vector2(0.45f, 0.0f);

            MOA = 5.0f;
            RPM = 800.0f;
            MaxDistance = 1800.0f;
            ReloadTime = 1.7f;
            MaxClips = 30;
            MaxAmmos = 90;
            ChamberedClip = 1;
            ClipCostPerShoot = 1;
            NumberOfBullets = 1;
            CurrentFireMode = FireMode.Auto;
            FlipX = true;
        }
    }
}
