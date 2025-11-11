using UnityEngine;

public class NNC_Demo_NeutralEntity : MonoBehaviour, NNC_INeutralEntity
{
    public Vector3 Position => transform.position;

    public float GetHealthPercentage()
    {
        throw new System.NotImplementedException();
    }

    public void TakeDamage(float amount)
    {
        throw new System.NotImplementedException();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
