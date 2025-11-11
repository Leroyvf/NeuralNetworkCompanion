using UnityEngine;

[CreateAssetMenu(menuName = "Neural Network Companion/Memory/Test")]
public class NNC_MemorySO : ScriptableObject
{
    public string CorrespondingNeuralNetworkName;
    public float[] Inputs;
    public float[] Outputs;
    public int DecayTime = 50;
    public int DataStrength = 3;

    
}
