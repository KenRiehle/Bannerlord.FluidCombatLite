using Bannerlord.FluidCombatReforged.Helper;
using Bannerlord.FluidCombatReforged.HotKeys;
using HarmonyLib;
using System;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.MissionViews;

namespace Bannerlord.FluidCombatReforged.Patches
{
    //Patch the polling thread that handles input
    [HarmonyPatch(typeof(MissionMainAgentController), "ControlTick")]
    static class FluidBlockingPatch
    {
        private static bool _cachedDefend = false;
        private static int _lastControllerDiagnostic = 0;
        public static Agent.MovementControlFlag PrevDefenseType = GameHelper.NoAttack;
        public static Agent.MovementControlFlag DefenseType = Agent.MovementControlFlag.DefendUp;

        public static bool RestrictBlockDirectionVert = false;
        public static bool RestrictBlockDirectionHoriz = false;
        public static bool IsChangeActive = true;
        public static float Threshold = 6f;
        public static float XSensitivity = 1f;
        public static float YSensitivity = 1f;

        private static Agent.MovementControlFlag GetDefenseType(Agent agent, float inputX, float inputY)
        {
            if (RestrictBlockDirectionVert)
            {
                if (inputY < 0)
                    return Agent.MovementControlFlag.DefendUp;
                else if (inputY > 0)
                    return Agent.MovementControlFlag.DefendDown;

                return Agent.MovementControlFlag.DefendUp;
            }
            else if (RestrictBlockDirectionHoriz)
            {
                if (inputX < 0)
                    return Agent.MovementControlFlag.DefendLeft;
                else if (inputX > 0)
                    return Agent.MovementControlFlag.DefendRight;

                return Agent.MovementControlFlag.DefendLeft;
            }

            if (FluidBlockKey.IsControllerDown)
            {
                float absX = MathF.Abs(inputX);
                float absY = MathF.Abs(inputY);

                if (absX > absY)
                {
                    if (inputX < 0f)
                        return Agent.MovementControlFlag.DefendLeft;

                    if (inputX > 0f)
                        return Agent.MovementControlFlag.DefendRight;
                }
                else if (absY > 0f)
                {
                    if (inputY < 0f)
                        return Agent.MovementControlFlag.DefendUp;

                    if (inputY > 0f)
                        return Agent.MovementControlFlag.DefendDown;
                }
            }

            return agent.GetDefendMovementFlag();
        }

        public static void Postfix(MissionMainAgentController __instance)
        {
            try
            {
                Agent mainAgent = __instance.Mission.MainAgent;
                bool controllerBlockDown =
    Input.IsGamepadActive &&
    (mainAgent.MovementFlags & Agent.MovementControlFlag.DefendDirMask) != 0;

                FluidBlockKey.SetControllerState(controllerBlockDown);
                float inputX;
                float inputY;

                if (FluidBlockKey.IsControllerDown)
                {
                    var rightStick = __instance.Mission.InputManager.GetControllerRightStickState();

                    inputX = rightStick.X;
                    inputY = -rightStick.Y;
                }
                else
                {
                    inputX = Input.MouseMoveX;
                    inputY = Input.MouseMoveY;
                }
                float inputWeight = (MathF.Abs(inputX) * XSensitivity + MathF.Abs(inputY) * YSensitivity) / 2f;
                float effectiveThreshold = FluidBlockKey.IsControllerDown ? 0.25f : Threshold;
                
                if (FluidBlockKey.IsKeyDown || _cachedDefend)
                {
                    _cachedDefend = false;

                    if (PrevDefenseType == GameHelper.NoAttack || inputWeight > effectiveThreshold)
                        DefenseType = GetDefenseType(mainAgent, inputX, inputY);

                    if (DefenseType != PrevDefenseType && IsChangeActive)
                    {
                        Agent.MovementControlFlag cachedType = PrevDefenseType;
                        PrevDefenseType = DefenseType;

                        if (cachedType != GameHelper.NoAttack)
                        {
                            if (FluidBlockKey.IsControllerDown)
                            {
                                mainAgent.MovementFlags &=
                                    ~(Agent.MovementControlFlag.DefendMask |
                                      Agent.MovementControlFlag.DefendBlock);
                            }

                            _cachedDefend = true;
                            return;
                        }
                    }

                    mainAgent.MovementFlags &= ~Agent.MovementControlFlag.DefendDirMask;
                    mainAgent.MovementFlags |= DefenseType;
                }
            }
            catch (Exception ex)
            {
                MessageHelper.HandleError("FluidBlock Failed", ex.ToString());
            }
        }
    }
}
