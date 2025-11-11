using System;
using UnityEngine;

[Serializable]
public class NNC_NeuralTrainingData 
{
    public float[] Inputs;
    public float[] Outputs;
    public int DecayTime;
    public int DataStrength;

    public NNC_NeuralTrainingData(float[] inputs, float[] outputs, int decayTime, int dataStrength)
    {
        DecayTime = decayTime;
        Inputs = inputs;
        Outputs = outputs;
        DataStrength = dataStrength;
    }
}
