using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Neural Network Companion/Sensors/Closest Friendly Distance Sensor")]
public class NNC_Sensor_DistanceToClosestFriendly: NNC_CompanionSensor
{
    [NNC_ExposeInTool("Max Detection Range")]
    public float maxDetectionRange = 5;
    public override int SensorSize => 1;

    [NNC_ExposeInTool("Distance Origin", ExposeFieldType.CompanionOrPlayer)]
    [SerializeField] CompanionOrPlayer sensorDistanceType;
    private Vector3 originPosition = Vector3.zero;

    [NNC_ExposeInTool("Only check specific friends")]
    public bool hasPriorityTarget = false;

    [NNC_ExposeInTool("Priority Friendly Type", ExposeFieldType.FriendlyTypeDropdown)]
    public string priorityFriendlyTypeName;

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
            sensorData[0] = NNC_Manager.Instance.GetDistanceToClosestFriendlyObjectOfTypeWithinRange(originPosition, maxDetectionRange, GetPrioritFriendlyType()) / (maxDetectionRange * maxDetectionRange);
        else
            sensorData[0] = NNC_Manager.Instance.GetDistanceToClosestFriendlyObjectWithinRange(originPosition, maxDetectionRange) / (maxDetectionRange * maxDetectionRange);

        return sensorData;
    }
    /// <summary>
    /// converts the priorityEnemyTypeName string into its corresponding type
    /// </summary>
    /// <returns></returns>
    public Type GetPrioritFriendlyType()
    {
        if (string.IsNullOrEmpty(priorityFriendlyTypeName)) 
            return null;
        return Type.GetType(priorityFriendlyTypeName);
    }
}
