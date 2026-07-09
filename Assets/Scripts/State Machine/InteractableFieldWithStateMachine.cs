using UnityEngine;

public class InteractableFieldWithStateMachine : MonoBehaviour, IInteractable
{
    [SerializeField] private StateMachineManager stateMachineManager;
    public void OnClickAction()
    {
        if (stateMachineManager._currentState is EmptyState)
        {
            Debug.Log("Empty state clicked!");
            stateMachineManager.SwitchState(stateMachineManager.GrowingStateInstance);
        }
        else if (stateMachineManager._currentState is GrowingState)
        {
            Debug.Log("Growing state clicked!");
            stateMachineManager.SwitchState(stateMachineManager.HarvestStateInstance);
        }
        else if (stateMachineManager._currentState is HarvestState)
        {
            Debug.Log("Harvest state clicked!");
            stateMachineManager.SwitchState(stateMachineManager.EmptyStateInstance);
        }
    }

    private void OnDisable()
    {
    }
}
