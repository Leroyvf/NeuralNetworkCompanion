using UnityEngine;

[CreateAssetMenu(menuName = "Neural Network Companion/Sensors/Distance Sensor")]
public class NNC_Sensor_DistanceToPlayer: NNC_CompanionSensor
{
    private float[] sensorData = new float[1];

    [NNC_ExposeInTool("Detection Range")]
    public float range = 5;


    /// <summary>
    /// This returns the values to be inputted into the Neural Network
    /// </summary>
    /// <returns>Values should be between -1 and 1</returns>
    public override float[] GetSensorData(Transform companionTransform)
    {
        sensorData[0] = (NNC_Manager.Instance.GetPlayerTransform.position - companionTransform.position).sqrMagnitude / (range * range);
        return sensorData;
    }
    /// <summary>
    /// converts the priorityEnemyTypeName string into its corresponding type
    /// </summary>
    /// <returns></returns>
    public override int SensorSize => 1;
}
