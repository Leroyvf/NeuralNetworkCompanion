using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Neural Network Companion/States/Movement/Patrol")]
public class NNC_MovementState_PatrolRelativeToPlayer : NNC_MovementState
{
    [NNC_ExposeInTool("Patrolpoints relative to Player")]
    [SerializeField] List<Vector3> Patrolpoints = new();
    [NNC_ExposeInTool("Arrival distance")]
    [Tooltip("The distance when a patrolpoint is reached")][SerializeField] float patrolDistance;
    private float patrolDistanceSqr;
    private int counter = 0;

    public override Vector3 GetTargetPosition()
    {
        if ((companionTransform.position - Patrolpoints[counter]).sqrMagnitude <= patrolDistanceSqr)
        {
            counter++;
            if (counter >= Patrolpoints.Count)
                counter = 0;
        }
        return Patrolpoints[counter];
    }

    public override void InitialiseState(NNC_Companion comp, Transform trans)
    {
        base.InitialiseState(comp, trans);
        patrolDistanceSqr = patrolDistance * patrolDistance;
    }
}
