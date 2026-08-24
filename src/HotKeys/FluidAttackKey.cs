using Bannerlord.ButterLib.HotKeys;
using Bannerlord.FluidCombatReforged.Helper;
using Bannerlord.FluidCombatReforged.HotKeys;
using Bannerlord.FluidCombatReforged.Patches;
using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.InputSystem;
using TaleWorlds.MountAndBlade;

namespace Bannerlord.FluidCombatReforged
{
    class FluidAttackKey : HotKeyBase
	{
        private static bool _keyboardIsDown = false;
        private static bool _controllerIsDown = false;

        public static bool IsKeyDown
        {
            get => _keyboardIsDown || _controllerIsDown;
            set => _keyboardIsDown = value;
        }
        public static bool IsControllerDown => _controllerIsDown;
        public static void SetControllerState(bool isDown)
        {
            if (isDown && !_controllerIsDown)
            {
                FluidAttackingPatch.PrevAttackType = 0U;
                UpdateSettings();
            }

            _controllerIsDown = isDown;
        }

        public FluidAttackKey() : base(nameof(FluidAttackKey),
            displayName: "Fluid Attack",
            description: "Allows you to attack from different directions while holding the key.",
			defaultKey: InputKey.RightControl,
            category: SubModule.HotkeyCategory)
        {
			Predicate = IsKeyDownValid;
		}

		private bool IsKeyDownValid()
		{
            var isAliveAndInBattle = GameHelper.IsAliveAndInBattle();

            if (!isAliveAndInBattle)
                OnReleased();

            return isAliveAndInBattle;
        }

        private static void UpdateSettings()
        {
			try
			{
				if (Mission.Current.MainAgent.MountAgent != null)
				{
					FluidAttackingPatch.RestrictAttackDirectionVert = FluidCombatSettings.Instance!.AttackRestrictionHorseback.SelectedIndex == 1;
					FluidAttackingPatch.RestrictAttackDirectionHoriz = FluidCombatSettings.Instance!.AttackRestrictionHorseback.SelectedIndex == 2;
					FluidAttackingPatch.IsChangeActive = FluidCombatSettings.Instance!.AttackActiveOnHorseback;
					FluidAttackingPatch.Threshold = FluidCombatSettings.Instance!.AttackHorsebackInputThreshold;
					FluidAttackingPatch.XSensitivity = FluidCombatSettings.Instance!.AttackHorsebackXSensitivity;
					FluidAttackingPatch.YSensitivity = FluidCombatSettings.Instance!.AttackHorsebackYSensitivity;
				}
				else
				{
					FluidAttackingPatch.RestrictAttackDirectionVert = FluidCombatSettings.Instance!.AttackRestriction.SelectedIndex == 1;
                    FluidAttackingPatch.RestrictAttackDirectionHoriz = FluidCombatSettings.Instance.AttackRestriction.SelectedIndex == 2;
                    FluidAttackingPatch.IsChangeActive = true;
                    FluidAttackingPatch.Threshold = FluidCombatSettings.Instance!.AttackInputThreshold;
					FluidAttackingPatch.XSensitivity = FluidCombatSettings.Instance!.AttackXSensitivity;
					FluidAttackingPatch.YSensitivity = FluidCombatSettings.Instance!.AttackYSensitivity;
				}
			}
			catch (Exception ex)
			{
                MessageHelper.HandleError("FluidAttack Settings Failed", ex.ToString());
            }
		}

		protected override void OnPressed()
		{
			FluidAttackingPatch.PrevAttackType = 0U;
			UpdateSettings();
			IsKeyDown = true;
		}

		protected override void OnReleased()
		{
			IsKeyDown = false;
		}
	}
}
