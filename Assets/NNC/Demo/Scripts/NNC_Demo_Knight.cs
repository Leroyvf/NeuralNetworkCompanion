using UnityEngine;

[RegisteredWithNNCManager]
public class NNC_Demo_Knight : NNC_Demo_Entity, NNC_INeutralEntity
{
    public Vector3 Position => transform.position;

    protected override void Start()
    {
        base.Start();
        NNC_Manager.Instance.AddToNeutralList(this);
    }
    protected override void Death()
    {
        NNC_Manager.Instance.RemoveFromNeutralList(this);
        base.Death();
    }
}
