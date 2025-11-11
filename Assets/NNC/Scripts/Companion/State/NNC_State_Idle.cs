using UnityEngine;

[CreateAssetMenu(menuName = "Neural Network Companion/States/Idle State")]
public class NNC_State_Idle : NNC_CompanionState
{   
    public override void OnStateEnter()
    {
        base.OnStateEnter();
        Debug.Log("Entering Idle State");
    }
    public override void StateUpdate()
    {
        base.StateUpdate();
        
    }
    public override void OnStateExit()
    {
        Debug.Log("Leaving Idle State");
        base.OnStateExit();
    }
}
