using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Neural Network Companion/Sensors/InteractableObjects Amount Sensor")]
public class NNC_Sensor_AmountOfInteractableObjectsInRange : NNC_CompanionSensor
{
    [NNC_ExposeInTool("Max Detection Range")]
    public float maxDetectionRange = 5;

    [NNC_ExposeInTool("Max Detection Amount")]
    public float maxDetectionAmount = 5;
    public override int SensorSize => 1;

    [NNC_ExposeInTool("Only check specific objects")]
    public bool hasPriorityTarget = false;

    [NNC_ExposeInTool("Priority InteractableObjects Type", ExposeFieldType.InteractableObjectDropdown)]
    public string priorityInteractableObjectsTypeName;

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
            sensorData[0] = NNC_Manager.Instance.GetAmountOfInteractableObjectsOfTypeWithinRange(companionTransform.position, maxDetectionRange,GetPriorityInteractableObjectType()) / (maxDetectionAmount);
        else
            sensorData[0] = NNC_Manager.Instance.GetAmountOfInteractableObjectsWithinRange(companionTransform.position, maxDetectionRange) / (maxDetectionAmount);

        return sensorData;
    }
    /// <summary>
    /// converts the priorityEnemyTypeName string into its corresponding type
    /// </summary>
    /// <returns></returns>
    public Type GetPriorityInteractableObjectType()
    {
        if (string.IsNullOrEmpty(priorityInteractableObjectsTypeName)) 
            return null;
        return Type.GetType(priorityInteractableObjectsTypeName);
    }
}
