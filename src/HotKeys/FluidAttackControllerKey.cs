using Bannerlord.ButterLib.HotKeys;
using Bannerlord.FluidCombatReforged.Helper;
using TaleWorlds.InputSystem;

namespace Bannerlord.FluidCombatReforged.HotKeys
{
    public class FluidAttackControllerKey : HotKeyBase
    {
        public FluidAttackControllerKey() : base(
            nameof(FluidAttackControllerKey),
            displayName: "Fluid Attack - Controller",
            description: "Enables Fluid Attack while holding the controller right trigger.",
            defaultKey: InputKey.ControllerRTrigger,
            category: SubModule.HotkeyCategory)
        {
            Predicate = IsKeyDownValid;
        }

        private bool IsKeyDownValid()
        {
            bool isAliveAndInBattle = GameHelper.IsAliveAndInBattle();

            if (!isAliveAndInBattle)
            {
                FluidAttackKey.SetControllerState(false);
            }

            return isAliveAndInBattle;
        }

        protected override void OnPressed()
        {
            FluidAttackKey.SetControllerState(true);
        }

        protected override void OnReleased()
        {
            FluidAttackKey.SetControllerState(false);
        }
    }
}
