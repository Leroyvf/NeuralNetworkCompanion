using System;
using UnityEngine;

public class NNC_Sensor_ClosestEnemyHP : NNC_CompanionSensor
{
    public override int SensorSize => 1;

    [NNC_ExposeInTool("Detection Range")]
    [SerializeField] float maxDetectionRange = 5;

    [NNC_ExposeInTool("Distance Origin", ExposeFieldType.CompanionOrPlayer)]
    [SerializeField] CompanionOrPlayer sensorDistanceType;
    private Vector3 originPosition = Vector3.zero;

    [NNC_ExposeInTool("Check specific enemies")]
    public bool hasPriorityTarget = false;

    [NNC_ExposeInTool("Priority Enemy Type", ExposeFieldType.EnemyTypeDropdown)]
    public string priorityEnemyTypeName;

    private float[] sensorData = new float[1];

    /// <summary>
    /// This returns the values to be inputted into the Neural Network
    /// </summary>
    /// <returns>Values should be between -1 and 1</returns>
    public override float[] GetSensorData(Transform companionTransform)
    {
        
        switch (sensorDistanceType)
        {
            case CompanionOrPlayer.Companion:
                originPosition = companionTransform.position;
                break;
            case CompanionOrPlayer.Player:
                originPosition = NNC_Manager.Instance.GetPlayerTransform.position;
                break;
        }

        sensorData[0] = 0;
        if (maxDetectionRange <= 0)
        {            
            return sensorData;
        }
        if (hasPriorityTarget)
        {
            NNC_IHostileEntity entity = NNC_Manager.Instance.GetClosestHostileObjectOfTypeWithinRange(originPosition, maxDetectionRange, GetPriorityEnemyType());
            if (entity != null)
                sensorData[0] = entity.GetHealthPercentage();
        }
        else
        {
            NNC_IHostileEntity entity = NNC_Manager.Instance.GetClosestHostileObjectWithinRange(originPosition, maxDetectionRange);
            if (entity != null)
                sensorData[0] = entity.GetHealthPercentage();
        }

        return sensorData;
    }
    /// <summary>
    /// converts the priorityEnemyTypeName string into its corresponding type
    /// </summary>
    /// <returns></returns>
    public Type GetPriorityEnemyType()
    {
        if (string.IsNullOrEmpty(priorityEnemyTypeName))
            return null;
        return Type.GetType(priorityEnemyTypeName);
    }
}

