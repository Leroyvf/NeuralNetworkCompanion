using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Neural Network Companion/Sensors/Interactable Object Distance Sensor")]
public class NNC_Sensor_DistanceToClosestInteractableObject : NNC_CompanionSensor
{
    public override int SensorSize => 1;

    [NNC_ExposeInTool("Max Detection Range")]
    public float MaxSensorRange = 5;

    [NNC_ExposeInTool("Distance Origin", ExposeFieldType.CompanionOrPlayer)]
    [SerializeField] CompanionOrPlayer sensorDistanceType;
    private Vector3 originPosition = Vector3.zero;

    [NNC_ExposeInTool("Check specific objects")]
    public bool hasPriorityTarget = false;

    private float[] sensorData = new float[1];

    [NNC_ExposeInTool("Priority Object Type", ExposeFieldType.InteractableObjectDropdown)]
    public string priorityObjectTypeName;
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
            sensorData[0] = NNC_Manager.Instance.GetDistanceToClosestInteractableObjectOfTypeWithinRange(originPosition, MaxSensorRange, GetPriorityInteractableObjectType()) / (MaxSensorRange * MaxSensorRange);
        else
            sensorData[0] = NNC_Manager.Instance.GetDistanceToClosestInteractableObjectWithinRange(originPosition, MaxSensorRange) / (MaxSensorRange * MaxSensorRange);

        return sensorData;
    }

    /// <summary>
    /// converts the priorityEnemyTypeName string into its corresponding type
    /// </summary>
    /// <returns></returns>
    public Type GetPriorityInteractableObjectType()
    {
        if (string.IsNullOrEmpty(priorityObjectTypeName))
            return null;
        return Type.GetType(priorityObjectTypeName);
    }
}
