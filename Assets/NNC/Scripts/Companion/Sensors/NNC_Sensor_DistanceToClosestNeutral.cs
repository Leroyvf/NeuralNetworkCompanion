using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Neural Network Companion/Sensors/Closest Neutral Distance Sensor")]
public class NNC_Sensor_DistanceToClosestNeutral: NNC_CompanionSensor
{
    [NNC_ExposeInTool("Max Detection Range")]
    public float maxDetectionRange = 5;
    public override int SensorSize => 1;

    [NNC_ExposeInTool("Distance Origin", ExposeFieldType.CompanionOrPlayer)]
    [SerializeField] CompanionOrPlayer sensorDistanceType;
    private Vector3 originPosition = Vector3.zero;

    [NNC_ExposeInTool("Check specific neutrals")]
    public bool hasPriorityTarget = false;

    [NNC_ExposeInTool("Priority Neutral Type", ExposeFieldType.NeutralTypeDropdown)]
    public string priorityNeutralTypeName;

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
            sensorData[0] = NNC_Manager.Instance.GetDistanceToClosestNeutralObjectOfTypeWithinRange(originPosition, maxDetectionRange,GetPrioritNeutralType()) / (maxDetectionRange * maxDetectionRange);
        else
            sensorData[0] = NNC_Manager.Instance.GetDistanceToClosestNeutralObjectWithinRange(originPosition, maxDetectionRange) / (maxDetectionRange * maxDetectionRange);

        return sensorData;
    }
    /// <summary>
    /// converts the priorityEnemyTypeName string into its corresponding type
    /// </summary>
    /// <returns></returns>
    public Type GetPrioritNeutralType()
    {
        if (string.IsNullOrEmpty(priorityNeutralTypeName)) 
            return null;
        return Type.GetType(priorityNeutralTypeName);
    }
}
