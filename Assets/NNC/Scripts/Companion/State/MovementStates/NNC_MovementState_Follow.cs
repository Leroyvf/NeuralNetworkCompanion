using UnityEngine;

[CreateAssetMenu(menuName = "Neural Network Companion/States/Movement/Follow")]
public class NNC_MovementState_Follow : NNC_MovementState
{
    [NNC_ExposeInTool("Follow distance")]
    [SerializeField] float followDistance;

    public override Vector3 GetTargetPosition()
    {
        return NNC_Manager.Instance.GetPlayerTransform.position - followDistance * companionTransform.forward ;
    }  
}
