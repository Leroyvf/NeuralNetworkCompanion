using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Neural Network Companion/Sensors/Neutral Amount Sensor")]
public class NNC_Sensor_AmountOfNeutralsInRange : NNC_CompanionSensor
{
    [NNC_ExposeInTool("Max Detection Range")]
    public float maxDetectionRange = 5;

    [NNC_ExposeInTool("Max Detection Amount")]
    public float maxDetectionAmount = 5;
    public override int SensorSize => 1;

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
        if (maxDetectionRange <= 0)
        {
            sensorData[0] = 0;
            return sensorData;
        }
        if (hasPriorityTarget)
            sensorData[0] = NNC_Manager.Instance.GetAmountOfNeutralsOfTypeWithinRange(companionTransform.position, maxDetectionRange,GetPriorityEnemyType()) / (maxDetectionAmount);
        else
            sensorData[0] = NNC_Manager.Instance.GetAmountOfNeutralsWithinRange(companionTransform.position, maxDetectionRange) / (maxDetectionAmount);

        return sensorData;
    }
    /// <summary>
    /// converts the priorityEnemyTypeName string into its corresponding type
    /// </summary>
    /// <returns></returns>
    public Type GetPriorityEnemyType()
    {
        if (string.IsNullOrEmpty(priorityNeutralTypeName)) 
            return null;
        return Type.GetType(priorityNeutralTypeName);
    }
}
