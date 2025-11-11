using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Neural Network Companion/Sensors/Friendly Amount Sensor")]
public class NNC_Sensor_AmountOfFriendliesInRange : NNC_CompanionSensor
{
    [NNC_ExposeInTool("Max Detection Range")]
    public float maxDetectionRange = 5;

    [NNC_ExposeInTool("Max Detection Amount")]
    public float maxDetectionAmount = 5;
    public override int SensorSize => 1;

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
        if (maxDetectionRange <= 0)
        {
            sensorData[0] = 0;
            return sensorData;
        }
        if (hasPriorityTarget)
            sensorData[0] = NNC_Manager.Instance.GetAmountOfFriendliesOfTypeWithinRange(companionTransform.position, maxDetectionRange,GetPriorityFriendlyType()) / (maxDetectionAmount);
        else
            sensorData[0] = NNC_Manager.Instance.GetAmountOfFriendliesWithinRange(companionTransform.position, maxDetectionRange) / (maxDetectionAmount);

        return sensorData;
    }
    /// <summary>
    /// converts the priorityEnemyTypeName string into its corresponding type
    /// </summary>
    /// <returns></returns>
    public Type GetPriorityFriendlyType()
    {
        if (string.IsNullOrEmpty(priorityFriendlyTypeName)) 
            return null;
        return Type.GetType(priorityFriendlyTypeName);
    }
}
