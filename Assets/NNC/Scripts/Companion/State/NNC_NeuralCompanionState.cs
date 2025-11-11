using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class NNC_NeuralCompanionState : NNC_CompanionState
{
    public NNC_NeuralNetwork NeuralNetwork { get; private set; }
    [NNC_ExposeInTool("Neural Network Config", ExposeFieldType.NNConfig)]
    public NNC_NeuralNetworkConfig NNConfig;

    private int[] NNSize;
    [Tooltip("How many seconds should there be between potential Actions")] private float NNFrequency = 1f;



    [Header("Sensors")]
    protected List<NNC_CompanionSensor> sensors = new List<NNC_CompanionSensor>(1);

    [Header("States")]
    
    [SerializeField] protected List<NNC_CompanionAction> actions = new List<NNC_CompanionAction>(1);  
    private NNC_CompanionAction startAction = null;
    private NNC_CompanionAction currentAction = null;
    public string CurrentActionName => currentAction.Name;


    float timeCounter = 0;
    float timeUntilNextAction = 0;
    public override void OnStateEnter()
    {
        base.OnStateEnter();
        timeCounter = 0;
        timeUntilNextAction = 0;
        currentAction = null;
    }

    public override void StateUpdate()
    {
        base.StateUpdate();
        currentAction?.ActionUpdate();
        if ((currentAction == null || (timeCounter >= timeUntilNextAction && currentAction.hasFixedActionLength) || (!currentAction.hasFixedActionLength && currentAction.hasActionEnded)) && NNFrequency < timeCounter)
        { 
            RunActionNeuralNetwork();
            timeCounter = 0;
            timeUntilNextAction = currentAction.ActionTime;
        }
        else
        {
            timeCounter += Time.deltaTime;
        }
    }

    public override void OnStateExit()
    {
        base.OnStateExit();
    }

    /// <summary>
    /// Inititalises the neural State and gets the neural network settings from the config
    /// </summary>
    /// <param name="comp"></param>
    /// <param name="trans"></param>
    public override void InitialiseState(NNC_Companion comp, Transform trans)
    {
        base.InitialiseState(comp, trans);
        if (NNConfig == null)
        {
            Debug.LogWarning("No NeuralNetworkConfig in the " + Name + " NeuralState");
            return;
        }
        if (NNConfig.OutputType == NNOutputType.Action)
        {
            NNSize = NNConfig.NNSize.ToArray();
            sensors = NNConfig.Sensors;
            actions = NNConfig.OutputActions;
            startAction = actions[0];
            NNFrequency = NNConfig.NNFrequency;
        }
        else
            Debug.LogWarning("Wrong OutputType for the neuralStateNN");

        SetFreshNeuralNetwork();


        foreach (var action in actions)
        {
            action.InitialiseAction(this);
        }
    }
    /// <summary>
    /// Sets the neural network to the the network in the parameter
    /// </summary>
    /// <param name="network"></param>
    public void SetNeuralNetwork(NNC_NeuralNetwork network)
    {
        NeuralNetwork = network;
    }
    /// <summary>
    /// Sets the neural network as a fresh one with random parameters
    /// </summary>
    public void SetFreshNeuralNetwork()
    {
        int totalInputs = 0;
        foreach (var sensor in sensors)
        {
            totalInputs += sensor.SensorSize;
        }

        int totalOutputs = actions.Count;

        NNSize[0] = totalInputs;
        NNSize[NNSize.Length - 1] = totalOutputs;
        NeuralNetwork = new NNC_NeuralNetwork(NNSize);
    }
    

    /// <summary>
    /// Manages the activation of the ActionNeuralNetwork
    /// </summary>
    /// <returns></returns>
    protected void RunActionNeuralNetwork()
    {
        int actionIndex = GetHighestOutputIndex(NeuralNetwork.ComputeNNOutput(GetSensorInputData()));
        if (actionIndex >= 0 && actionIndex < actions.Count)
            StartAction(actions[actionIndex]);
        else
            Debug.LogWarning("Neural network output index out of bounds.");
    }

    
    /// <summary>
    /// returns the current neural network input Data
    /// </summary>
    /// <returns></returns>
    public float[] GetSensorInputData()
    {
        List<float> inputs = new List<float>();
        foreach (var sensor in sensors)
        {
            inputs.AddRange(sensor.GetSensorData(companionTransform));
        }
        return inputs.ToArray();
    }
    /// <summary>
    /// returns the current neural network output Data
    /// </summary>
    /// <returns></returns>
    public float[] GetOutputData()
    {
        return NeuralNetwork.ComputeNNOutput(GetSensorInputData());
    }
    /// <summary>
    /// Starts a new action
    /// </summary>
    /// <param name="action"></param>
    public void StartAction(NNC_CompanionAction action)
    {
        currentAction?.OnActionEnd();
        currentAction = action;
        bool validAction = !currentAction.OnActionStart();
        if(validAction)
            companion.CreateCurrentData(action, null, null, CompanionNeuralNetworkType.NeuralStates);
    }

    /// <summary>
    /// returns the index of the highest value in the float array
    /// </summary>
    /// <param name="values"></param>
    /// <returns></returns>
    protected int GetHighestOutputIndex(float[] values)
    {
        int maxIndex = 0;
        float maxValue = values[0];

        for (int i = 1; i < values.Length; i++)
        {
            if (values[i] > maxValue)
            {
                maxValue = values[i];
                maxIndex = i;
            }
        }

        return maxIndex;
    }

    public override bool DoesStateOverrideMovement()
    {
        if (currentAction != null)
            return currentAction.DoesStateOverrideMovement();
        else
            return OverrideMovement;
    }
}
