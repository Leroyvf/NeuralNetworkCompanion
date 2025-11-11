using UnityEngine;

[CreateAssetMenu(menuName = "Neural Network Companion/States/Combat State")]
public class NNC_State_Combat : NNC_NeuralCompanionState
{
    public override void OnStateEnter()
    {
        base.OnStateEnter();
        Debug.Log("Entering Combat State");

    }

    public override void StateUpdate()
    {
        base.StateUpdate();
        
    }
    public override void OnStateExit()
    {
        Debug.Log("Leaving Combat State");
        base.OnStateExit();
    }
}
