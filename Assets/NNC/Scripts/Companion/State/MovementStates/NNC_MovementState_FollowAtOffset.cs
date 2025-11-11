using UnityEngine;

public class NNC_MovementState_FollowAtOffset : NNC_MovementState
{
    [NNC_ExposeInTool("Follow distance")]
    [SerializeField] float followDistance;

    [NNC_ExposeInTool("Follow offset")]
    [SerializeField] Vector3 followoffset;
    public override Vector3 GetTargetPosition()
    {
        Vector3 targetPosition = new Vector3();
        targetPosition = followoffset.x * companionTransform.right + followoffset.z * companionTransform.forward;
        return NNC_Manager.Instance.GetPlayerTransform.position + followDistance * targetPosition;
    }
}

