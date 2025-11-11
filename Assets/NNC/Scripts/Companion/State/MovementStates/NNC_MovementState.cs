using UnityEngine;

public abstract class NNC_MovementState : ScriptableObject
{
    [NNC_ExposeInTool("Name", order: -100)]
    public string Name = "";

    protected NNC_Companion companion;
    protected Transform companionTransform;
    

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
    /// <summary>
    /// return the targetposition
    /// </summary>
    /// <returns></returns>
    public virtual Vector3 GetTargetPosition()
    {
        return companionTransform.position;
    }
}
