using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Neural Network Companion/Sensors/Closest Enemy Distance Sensor")]
public class NNC_Sensor_DistanceToClosestEnemy : NNC_CompanionSensor
{
    [NNC_ExposeInTool("Max Detection Range")]
    public float maxDetectionRange = 5;
    public override int SensorSize => 1;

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

        if (hasPriorityTarget)
            sensorData[0] = NNC_Manager.Instance.GetDistanceToClosestHostileObjectOfTypeWithinRange(originPosition, maxDetectionRange,GetPriorityEnemyType()) / (maxDetectionRange * maxDetectionRange);
        else
            sensorData[0] = NNC_Manager.Instance.GetDistanceToClosestHostileObjectWithinRange(originPosition, maxDetectionRange) / (maxDetectionRange * maxDetectionRange);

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
