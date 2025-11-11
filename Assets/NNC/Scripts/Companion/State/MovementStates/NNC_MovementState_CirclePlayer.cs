using UnityEngine;

[CreateAssetMenu(menuName = "Neural Network Companion/States/Movement/CirclePlayer")]
public class NNC_MovementState_CirclePlayer : NNC_MovementState
{
    [NNC_ExposeInTool("Circle distance")]
    [SerializeField] float circleDistance = 3;
    public override Vector3 GetTargetPosition()
    {
        Vector3 offset = Quaternion.Euler(0, Time.time * 50f, 0) * Vector3.forward * circleDistance;
        Vector3 circlePoint = NNC_Manager.Instance.GetPlayerTransform.position + offset;
        return circlePoint;
    }

}
