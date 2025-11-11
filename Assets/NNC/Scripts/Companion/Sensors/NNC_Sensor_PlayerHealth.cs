using UnityEngine;

public class NNC_Sensor_Health : NNC_CompanionSensor
{
    public override int SensorSize => 1;

    float[] sensordata = new float[1];

    [NNC_ExposeInTool("Health of", ExposeFieldType.CompanionOrPlayer)]
    [SerializeField] CompanionOrPlayer statOrigin;

    private Transform statOriginTransform;
    /// <summary>
    /// This returns the values to be inputted into the Neural Network
    /// </summary>
    /// <returns>Values should be between -1 and 1</returns>
    public override float[] GetSensorData(Transform companionTransform)
    {
        switch (statOrigin)
        {
            case CompanionOrPlayer.Companion:
                statOriginTransform = companionTransform;
                sensordata[0] = statOriginTransform.GetComponent<NNC_Companion>().GetHealthPercentage();
                break;
            case CompanionOrPlayer.Player:
                statOriginTransform = NNC_Manager.Instance.GetPlayerTransform;
                sensordata[0] = statOriginTransform.GetComponent<NNC_Demo_PlayerControl>().GetHealthPercentage();
                break;
        }
       
        return sensordata;
    }  
}
