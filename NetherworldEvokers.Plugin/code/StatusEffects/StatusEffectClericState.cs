using System.Collections;
namespace NetherworldEvokers.StatusEffects
{
    class StatusEffectClericState : StatusEffectState
    {

        protected override IEnumerator OnTriggered(StatusEffectState.InputTriggerParams inputTriggerParams, StatusEffectState.OutputTriggerParams outputTriggerParams, ICoreGameManagers coreGameManagers)
        {
            CharacterState character = inputTriggerParams.associatedCharacter;
            
            yield break;
        }
    }
}