using UnityEngine;

public interface NNC_IHostileEntity 
{
    public Vector3 Position { get; }
    public void TakeDamage(float amount);
    public float GetHealthPercentage();
}
