using Bannerlord.ButterLib.HotKeys;
using Bannerlord.FluidCombatReforged.Helper;
using TaleWorlds.InputSystem;

namespace Bannerlord.FluidCombatReforged.HotKeys
{
    public class FluidBlockControllerKey : HotKeyBase
    {
        public FluidBlockControllerKey() : base(
            nameof(FluidBlockControllerKey),
            displayName: "Fluid Defend - Controller",
            description: "Enables Fluid Defend while holding the controller left trigger.",
            defaultKey: InputKey.ControllerLTrigger,
            category: SubModule.HotkeyCategory)
        {
            Predicate = IsKeyDownValid;
        }

        private bool IsKeyDownValid()
        {
            bool isAliveAndInBattle = GameHelper.IsAliveAndInBattle();

            if (!isAliveAndInBattle)
            {
                FluidBlockKey.SetControllerState(false);
            }

            return isAliveAndInBattle;
        }

        protected override void OnPressed()
        {
            FluidBlockKey.SetControllerState(true);
        }

        protected override void OnReleased()
        {
            FluidBlockKey.SetControllerState(false);
        }
    }
}
