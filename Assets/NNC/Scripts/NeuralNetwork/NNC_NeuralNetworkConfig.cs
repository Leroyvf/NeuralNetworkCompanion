using System.Collections.Generic;
using UnityEngine;

public class NNC_NeuralNetworkConfig : ScriptableObject
{
    [NNC_ExposeInTool("Name", order: -100)]
    public string Name = "";

    [NNC_ExposeInTool("NN Size")]
    public List<int> NNSize = new();

    [NNC_ExposeInTool("Evaluation Frequency")]
    [Tooltip("How many seconds between NN evaluations")] public float NNFrequency = 1f;

    [NNC_ExposeInTool("Learning Rate")]
    public float learningRate = 0.01f;

    [NNC_ExposeInTool("Starting Training Amount")]
    public float trainingAmount = 20;

    [NNC_ExposeInTool("Memory Decay Time")]
    public float memoryDecayTime = 10;

    [NNC_ExposeInTool("Sensors", ExposeFieldType.NeuralStateSensors)]
    public List<NNC_CompanionSensor> Sensors = new List<NNC_CompanionSensor>();

    [NNC_ExposeInTool("Output Type", ExposeFieldType.NNOutputtype)]
    public NNOutputType OutputType;

    [NNC_ExposeInTool("States", ExposeFieldType.OutputSO)]
    public List<NNC_CompanionState> OutputStates = new List<NNC_CompanionState>();

    [NNC_ExposeInTool("Actions", ExposeFieldType.OutputSO)]
    public List<NNC_CompanionAction> OutputActions = new List<NNC_CompanionAction>();

    [NNC_ExposeInTool("Movements", ExposeFieldType.OutputSO)]
    public List<NNC_MovementState> OutputMovement = new List<NNC_MovementState>();
}

public enum NNOutputType
{
    NoneChosen,
    Action,
    State,
    Movement
}