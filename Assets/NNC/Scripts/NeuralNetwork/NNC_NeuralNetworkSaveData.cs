using System;
using System.Collections.Generic;

[Serializable]
public class NNC_NeuralNetworkSaveData
{
    public int[] layerSizes;
    public List<float[]> weights; //flattened from float[,]
    public List<int[]> weightDimensions;
    public List<float[]> biases;
    public float learningRate = 0.1f;
    public List<NNC_NeuralTrainingData> memories;

    public NNC_NeuralNetworkSaveData(int[] layerSizes, List<float[]> weights, List<int[]> weightDimensions, List<float[]> biases, float learningRate, List<NNC_NeuralTrainingData> memories)
    {
        this.layerSizes = layerSizes;
        this.weights = weights;
        this.weightDimensions = weightDimensions;
        this.biases = biases;
        this.learningRate = learningRate;
        this.memories = memories;
    }
}