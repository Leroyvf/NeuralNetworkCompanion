using UnityEngine;

public enum CompanionOrPlayer
{
    Companion,
    Player,
}

public abstract class NNC_CompanionSensor : ScriptableObject
{
    [NNC_ExposeInTool("Name", order: -100)]
    public string Name = "";
    /// <summary>
    /// This returns the values to be inputted into the Neural Network
    /// </summary>
    /// <returns>Values should be between -1 and 1</returns>
    public abstract float[] GetSensorData(Transform companionTransform);

    /// <summary>
    /// How many Sensorvalues this Sensor has
    /// </summary>
    public abstract int SensorSize { get; }
}
