using System;
using UnityEngine;
using UnityEngine.AI;

public abstract class NNC_CompanionAction : ScriptableObject
{
    [NNC_ExposeInTool("Name", order: -100)]
    public string Name = "";

    [NNC_ExposeInTool("Custom Movement", order: -3)]
    public bool OverrideMovement = false;

    [NNC_ExposeInTool("Fixed Actionlength", order: -2)]
    public bool hasFixedActionLength = false;

    [NNC_ExposeInTool("Actionlength in Seconds", order: -1)]
    [SerializeField] protected int actionTime = 1;
    public bool hasActionEnded = false;
    public int ActionTime => actionTime;

    protected NNC_NeuralCompanionState parentState;
    protected NavMeshAgent navAgent;

    protected Vector3 targetPosition;
    public virtual void InitialiseAction(NNC_NeuralCompanionState parentState)
    {
        this.parentState = parentState;
        navAgent = parentState.Companion.GetComponent<NavMeshAgent>();
    }

    public virtual bool OnActionStart()
    {
        return hasActionEnded;
    }
    public virtual void ActionUpdate()
    {
        if (OverrideMovement)
        {
            UpdateTargetPosition();
            MoveTo(targetPosition);
        }
    }


    public virtual void OnActionEnd()
    {
        hasActionEnded = false;
    }
    /// <summary>
    /// Returns a bool to show if this action has custom movement
    /// </summary>
    /// <returns></returns>
    public virtual bool DoesStateOverrideMovement()
    {
        if (hasActionEnded)
            return false;
        return OverrideMovement;
    }
    protected virtual void UpdateTargetPosition()
    {
        targetPosition = parentState.Companion.transform.position;
    }
    /// <summary>
    /// Moves the companion to the targetPosition
    /// </summary>
    /// <param name="targetposition"></param>
    protected void MoveTo(Vector3 targetposition)
    {
        if (navAgent != null)
        {
            navAgent.isStopped = false;
            navAgent.SetDestination(targetposition);
        }
        
    }
    /// <summary>
    /// Stops all movement of the companion
    /// </summary>
    protected void StopMovement()
    {
        if (navAgent != null)
        {
            navAgent.isStopped = true;
            navAgent.velocity = Vector3.zero;
        }
        else
            Debug.LogWarning("No NavMeshAgent found on Companion!");
    }
    /// <summary>
    /// Sets hasActionEnded to true
    /// </summary>
    protected void SetActionEnded()
    {
        hasActionEnded = true;
        
    }
}