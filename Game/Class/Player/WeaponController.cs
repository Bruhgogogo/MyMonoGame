using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

using MonoEngine.Class;
using MonoEngine.MonoUtils;

namespace MyMonoGame.Class
{
    public readonly struct WeaponCommand
    {
        public readonly Vector2 MouseWorldPos;
        public readonly ButtonState PrimaryAttackState;
        public readonly bool ReloadRequested;
        public readonly bool IsFacingRight;

        public WeaponCommand(Vector2 mouseWorldPos, ButtonState primaryAttackState, bool reloadRequested, bool isFacingRight)
        {
            MouseWorldPos = mouseWorldPos;
            PrimaryAttackState = primaryAttackState;
            ReloadRequested = reloadRequested;
            IsFacingRight = isFacingRight;
        }
    }

    public class WeaponController : Component
    {
        public Transform transform;
        private BaseWeaponScript weaponScript;

        public override void Awake()
        {
            transform = GetOrAddComponent<Transform>();
        }

        public void DeployWeapon(BaseWeaponScript weapon)
        {
            if (weaponScript == weapon)
            {
                return;
            }

            weaponScript = weapon;
            weaponScript.Deploy();
        }

        public void HolsterWeapon()
        {
            if (!weaponScript)
            {
                return;
            }

            weaponScript.Holster();
            weaponScript = null;
        }

        private void ProcessWeaponLook(Vector2 mouseWorldPos, bool isFacingRight)
        {
            weaponScript.Flip = isFacingRight;

            float angle = Vector2Ex.Angle(transform.Position, mouseWorldPos);
            weaponScript.transform.LocalRotation = angle;
            weaponScript.transform.LocalPosition = Vector2.Rotate(weaponScript.WeaponOffset, angle);
        }

        private void ProcessWeapon(ButtonState mouseButtonState, bool reloadRequested)
        {
            if (mouseButtonState == ButtonState.Pressed)
            {
                weaponScript.PrimaryAttackHold();
            }
            else if (mouseButtonState == ButtonState.Released)
            {
                weaponScript.PrimaryAttackRelease();
            }

            if (reloadRequested)
            {
                weaponScript.Reload();
            }
        }

        public void Update(WeaponCommand command)
        {
            if (!weaponScript)
            {
                return;
            }

            ProcessWeaponLook(command.MouseWorldPos, command.IsFacingRight);
            ProcessWeapon(command.PrimaryAttackState, command.ReloadRequested);
        }
    }
}
