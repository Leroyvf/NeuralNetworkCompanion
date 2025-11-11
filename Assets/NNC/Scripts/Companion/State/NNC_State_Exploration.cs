using UnityEngine;

[CreateAssetMenu(menuName = "Neural Network Companion/States/Exploration State")]
public class NNC_State_Exploration : NNC_NeuralCompanionState
{  
    public override void OnStateEnter()
    {
        base.OnStateEnter();
        Debug.Log("Entering Exploration State");
    }

    public override void StateUpdate()
    {
        base.StateUpdate();
    }
    public override void OnStateExit()
    {
        base.OnStateExit();
        Debug.Log("Leaving Exploration State");
    }
}
