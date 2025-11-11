using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Newtonsoft.Json;
using System;

public class NNC_NeuralNetwork
{

    int[] layerSizes;
    List<float[,]> weights;
    List<float[]> biases;
    float learningRate = 0.01f;

    private List<NNC_NeuralTrainingData> memories = new List<NNC_NeuralTrainingData>();

    public int MemoryCount => memories.Count;
    public NNC_NeuralNetworkSaveData SaveData { get; private set; }

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="layerSizes">How many nodes in each layer.</param>
    public NNC_NeuralNetwork(int[] layerSizes, float learningRate = 0.01f)
    {
        this.layerSizes = layerSizes;
        this.learningRate = learningRate;
        weights = new List<float[,]>();
        biases = new List<float[]>();

        System.Random rand = new System.Random();

        for (int i = 0; i < layerSizes.Length - 1; i++)
        {
            float[,] w = new float[layerSizes[i + 1], layerSizes[i]];
            float[] b = new float[layerSizes[i + 1]];

            for (int j = 0; j < w.GetLength(0); j++)
                for (int k = 0; k < w.GetLength(1); k++)
                    w[j, k] = (float)(rand.NextDouble() * 2 - 1);

            for (int j = 0; j < b.Length; j++)
                b[j] = (float)(rand.NextDouble() * 2 - 1);

            weights.Add(w);
            biases.Add(b);
        }
    }

    /// <summary>
    /// Creates starting trainingData based on the infromation in the memory
    /// </summary>
    /// <param name="memory"></param>
    public void LoadStartingMemory(NNC_MemorySO memory)
    {
        
        if (memory.Inputs.Length == layerSizes[0] && memory.Outputs.Length == layerSizes[layerSizes.Length - 1])
            memories.Add(new NNC_NeuralTrainingData(memory.Inputs, memory.Outputs, memory.DecayTime, memory.DataStrength));
        else
            Debug.LogWarning("The size of the memory doesnt match the neural Network");
    }

    float Sigmoid(float x) => 1f / (1f + Mathf.Exp(-x));
    float SigmoidDerivative(float x) => x * (1f - x);

    /// <summary>
    /// Does a Feedforward through the NN, to compute the outputs for a given input
    /// This doesnt do any training
    /// </summary>
    /// <param name="input">The input values for the NN</param>
    /// <returns></returns>
    public float[] ComputeNNOutput(float[] input)
    {
        float[] output = input;
        for (int i = 0; i < weights.Count; i++)
        {
            float[] layerInput = new float[weights[i].GetLength(0)];
            for (int j = 0; j < layerInput.Length; j++)
            {
                float sum = 0;
                for (int k = 0; k < output.Length; k++)
                    sum += weights[i][j, k] * output[k];
                sum += biases[i][j];
                layerInput[j] = Sigmoid(sum);
            }
            output = layerInput;
        }
        return output;
    }
    /// <summary>
    /// Train the network on a single example (input and target output).
    /// Updates weights and biases using backpropagation.
    /// </summary>
    /// <param name="input"></param>
    /// <param name="target"></param>
    public void Train(float[] input, float[] target)
    {
        List<float[]> activations = new List<float[]>() { input };
        List<float[]> weightedInputSums = new List<float[]>();

        // Forward pass: store all activations and weighted sums
        float[] current = input;
        for (int i = 0; i < weights.Count; i++)
        {
            float[] weightedInputSum = new float[weights[i].GetLength(0)];
            float[] activation = new float[weights[i].GetLength(0)];

            for (int j = 0; j < weightedInputSum.Length; j++)
            {
                weightedInputSum[j] = biases[i][j];
                for (int k = 0; k < current.Length; k++)
                    weightedInputSum[j] += weights[i][j, k] * current[k];
                activation[j] = Sigmoid(weightedInputSum[j]);
            }

            weightedInputSums.Add(weightedInputSum);
            activations.Add(activation);
            current = activation;
        }

        // Backpropagation
        float[] output = activations[^1];
        float[] delta = new float[output.Length];
        for (int i = 0; i < output.Length; i++)
            delta[i] = (target[i] - output[i]) * SigmoidDerivative(output[i]);

        for (int layer = weights.Count - 1; layer >= 0; layer--)
        {
            float[] prevActivation = activations[layer];
            float[,] weight = weights[layer];
            float[] bias = biases[layer];

            // Update weights and biases
            for (int i = 0; i < weight.GetLength(0); i++)
            {
                for (int j = 0; j < weight.GetLength(1); j++)
                {
                    weight[i, j] += learningRate * delta[i] * prevActivation[j];
                    weight[i, j] -= learningRate * 0.001f * weight[i, j]; // L2 regularization
                }
                bias[i] += learningRate * delta[i];
            }

            if (layer == 0) break;

            float[] nextDelta = new float[weight.GetLength(1)];
            for (int i = 0; i < weight.GetLength(1); i++)
            {
                float error = 0;
                for (int j = 0; j < weight.GetLength(0); j++)
                    error += weight[j, i] * delta[j];

                nextDelta[i] = error * SigmoidDerivative(activations[layer][i]);
            }
            delta = nextDelta;
        }
    }
    /// <summary>
    /// The neural network trains multiple times on the input data and desired output data.
    /// </summary>
    /// <param name="amount">how many trainings</param>
    /// <param name="input">float[] of the input data</param>
    /// <param name="target">float[] of the desired output</param>
    public void TrainMultipleTimes(int amount, float[] input, float[] target)
    {
        for (int i = 0; i < amount; i++)
        {
            Train(input, target);
        }
    }

    #region Memories
    /// <summary>
    /// Creates a memory from the current Sensordata.
    /// </summary>
    /// <param name="input">Sensordata</param>
    /// <param name="positiveMemory">true if reward, false if punishment</param>
    /// <param name="decayTime">how long the memory is active</param>
    /// <param name="dataStrength">how many times the memory gets applied</param>
    public void SaveCurrentDataAsMemory(float[] input, bool positiveMemory, int decayTime = 1, int dataStrength = 1)
    {
        float[] output = ComputeNNOutput(input);
        float maxValue = -1;
        int maxIndex = 0;

        //get the output which has the highest value
        for (int i = 0; i < output.Length; i++)
        {
            if (output[i] > maxValue)
            {
                maxValue = output[i];
                maxIndex = i;
            }
        }

        //change the values in the float[] based on positive or negative memory
        if (positiveMemory)
        {
            for (int i = 0; i < output.Length; i++)
            {
                output[i] = 0;
            }
            output[maxIndex] = 1;
        }
        else if (!positiveMemory)
        {
            for (int i = 0; i < output.Length; i++)
            {
                output[i] = 1;
            }
            output[maxIndex] = 0;
        }

        NNC_NeuralTrainingData tempMemory = new NNC_NeuralTrainingData(input, output, decayTime, dataStrength);
        memories.Add(tempMemory);
    }

    /// <summary>
    /// The neural network trains based on its stored memories.
    /// Each memory then lowers its decayTime by 1. If it reaches 0 the memory gets removed.
    /// </summary>
    public void TrainFromMemories()
    {
        for (int i = memories.Count - 1; i >= 0; i--)
        {
            TrainMultipleTimes(memories[i].DataStrength, memories[i].Inputs, memories[i].Outputs);
            memories[i].DecayTime -= 1;

            if (memories[i].DecayTime <= 0)
                memories.RemoveAt(i);
        }
    }

    #endregion

    #region SaveSystem
    /// <summary>
    /// The neural Network data gets saved to a file.
    /// </summary>
    /// <param name="path">The path where to find the file.</param>
    public void SaveToFile(string path)
    {
        List<float[]> tempweights = new List<float[]>();
        List<int[]> tempweightDimensions = new List<int[]>();

        //Turn the weight matrix into a list
        foreach (var matrix in weights)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            float[] flat = new float[rows * cols];
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    flat[i * cols + j] = matrix[i, j];
            tempweights.Add(flat);
            tempweightDimensions.Add(new int[] { rows, cols });
        }
        NNC_NeuralNetworkSaveData data = new NNC_NeuralNetworkSaveData(layerSizes, tempweights, tempweightDimensions, biases,learningRate, memories);
       


        Debug.Log($"Bias count: {data.biases?.Count}");
        Debug.Log($"Weights count: {data.weights?.Count}");
        Debug.Log($"WeightDimensions count: {data.weightDimensions?.Count}");
        Debug.Log($"Memories count: {data.memories?.Count}");

        //string json = JsonUtility.ToJson(data, true);  //Unity JsonUtility doesnt work with List<float[]>
        string json = JsonConvert.SerializeObject(data, Formatting.Indented);
        File.WriteAllText(path, json);
    }
    /// <summary>
    /// The neural Network data gets loaded from a file.
    /// </summary>
    /// <param name="path">The path where to find the file.</param>
    /// <returns></returns>
    public static NNC_NeuralNetwork LoadFromFile(string path)
    {
        if (!File.Exists(path))
        {
            Debug.LogError("Trying to load neural Network from file but file at " + path + " doesnt exists");
            return null;
        }
        string json = File.ReadAllText(path);

        //Unity JsonUtility doesnt work with List<float[]>
        //You need to import Newtonsoft package from the package manager
        //CLick the + then add by name. Name:com.unity.nuget.newtonsoft-json
        NNC_NeuralNetworkSaveData data = JsonConvert.DeserializeObject<NNC_NeuralNetworkSaveData>(json);

        NNC_NeuralNetwork nn = new NNC_NeuralNetwork(data.layerSizes);
        nn.biases = data.biases;
        nn.learningRate = data.learningRate;

        //Turns the list into a matrix
        nn.weights = new List<float[,]>();
        for (int i = 0; i < data.weights.Count; i++)
        {
            int rows = data.weightDimensions[i][0];
            int cols = data.weightDimensions[i][1];
            float[,] matrix = new float[rows, cols];

            float[] flat = data.weights[i];
            for (int j = 0; j < flat.Length; j++)
                matrix[j / cols, j % cols] = flat[j];  //j / cols - Finds the row number, j % cols - Finds the column number

            nn.weights.Add(matrix);
        }
        nn.memories = data.memories;
        return nn;
    }

    #endregion
}
