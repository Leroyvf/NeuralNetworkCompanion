using UnityEngine;

public abstract class NNC_CompanionState : ScriptableObject
{
    [NNC_ExposeInTool("Name", order: -100)]
    public string Name = "";

    protected NNC_Companion companion;
    public NNC_Companion Companion => companion;
    protected Transform companionTransform;

    [NNC_ExposeInTool("Custom Movement", order: -1)]
    [SerializeField] protected bool OverrideMovement = false; 

    public virtual void InitialiseState(NNC_Companion comp, Transform trans)
    {
        companion = comp;
        companionTransform = trans;
    }
    public virtual void OnStateEnter()
    {

    }

    public virtual void StateUpdate()
    {

    }

    public virtual void OnStateExit()
    {

    }
   
    public virtual bool DoesStateOverrideMovement()
    {
        return OverrideMovement;
    }
}
