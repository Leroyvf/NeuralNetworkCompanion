using UnityEngine;

[RegisteredWithNNCManager]
public class NNC_Demo_Golem : NNC_Demo_Entity, NNC_IHostileEntity
{
    public Vector3 Position => transform.position;

    
    protected override void Start()
    {
        base.Start();
        NNC_Manager.Instance.AddToHostileList(this);
    }
    protected override void Death()
    {
        NNC_Manager.Instance.RemoveFromHostileList(this);
        base.Death();
    }

}
