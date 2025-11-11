using UnityEngine;
using UnityEngine.AI;

public class NNC_Sensor_Speed : NNC_CompanionSensor
{
    public override int SensorSize => 1;


    private Transform statOriginTransform;

    float[] sensordata = new float[1];
    /// <summary>
    /// This returns the values to be inputted into the Neural Network
    /// </summary>
    /// <returns>Values should be between -1 and 1</returns>
    public override float[] GetSensorData(Transform companionTransform)
    {
        sensordata[0] = companionTransform.GetComponent<NavMeshAgent>().velocity.magnitude;
        return sensordata;
    }
}
