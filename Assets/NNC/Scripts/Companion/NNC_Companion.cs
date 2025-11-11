using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class NNC_Companion : MonoBehaviour
{
    [SerializeField] string companionName = "";
    public string CompanionName => companionName;

    #region Movement
    [Header("Movement")]
    [SerializeField, Tooltip("Should the movement be decided by a NeuralNetwork?")] private bool useNNMovement = true;
    
    public NNC_NeuralNetwork MovementNN { get; private set; }
    private int[] MovementNNSize;
    [Tooltip("How many seconds should there be between potential Stateswitches")]private float MovementNNFrequency = 1f;
    private List<NNC_CompanionSensor> movementSensors = new List<NNC_CompanionSensor>();


    private List<NNC_MovementState> movementStates = new List<NNC_MovementState>();
    private NNC_MovementState startMovementState;
    private NNC_MovementState currentMovementState;
    private NavMeshAgent navAgent;
    #endregion

    [Header("Neural Network")]
    [SerializeField] private NNC_NeuralNetworkConfig companionNNConfig;
    [SerializeField] private NNC_NeuralNetworkConfig movementNNConfig;
    [SerializeField] private List<NNC_TrainingData> trainingData;
    [SerializeField] private bool loadFileDataOnStart = false;
    [SerializeField] private string fileDataName;
    
    public NNC_NeuralNetwork CompanionStateNeuralNetwork { get; private set; }
    private int[] NNSize;
    private float NNFrequency = 1f;


    [Header("Sensors")]
    private List<NNC_CompanionSensor> sensors = new List<NNC_CompanionSensor>();

    [Header("States")]
    private List<NNC_CompanionState> states = new List<NNC_CompanionState>();
    private NNC_CompanionState startState;
    private List<NNC_NeuralCompanionState> neuralStates = new List<NNC_NeuralCompanionState>();
    private NNC_CompanionState currentState;

    public string CurrentStateName => currentState.Name;

    [SerializeField, Tooltip("How many past decisions should be saved")] private int amountOfDecisionsSaved = 5;
    private List<CurrentNNData> lastActionDecisions = new();
    private List<CurrentNNData> lastMovementDecisions = new();
    private List<CurrentNNData> lastStateDecisions = new();
    private int decisionCounter = 0;

    [Header("UI")]
    [SerializeField] NNC_CompanionPopupUI popupUI;
    public NNC_AnimatorInfo animatorInfo;

    private void Awake()
    {
        navAgent = GetComponent<NavMeshAgent>();
    }
    private void Start()
    {
        NNC_Manager.Instance.AddToCompanionList(this);
        InitialiseNeuralNetworks();
        
        currentHealth = maxHealth;
    }
            
    /// <summary>
    /// Initialises the Neural Networks from the NNConfigs
    /// </summary>
    private void InitialiseNeuralNetworks()
    {
        if (movementNNConfig == null)
        {
            Debug.LogWarning("No NeuralNetworkConfig in the MovementNN");
        }
        else if (movementNNConfig.OutputType == NNOutputType.Movement)
        {
            MovementNNSize = movementNNConfig.NNSize.ToArray();
            movementSensors = movementNNConfig.Sensors;
            movementStates = movementNNConfig.OutputMovement;
            startMovementState = movementStates[0];
            MovementNNFrequency = movementNNConfig.NNFrequency;
        }
        else
            Debug.LogWarning("Wrong OutputType for the movementNN");

        if (companionNNConfig == null)
        {
            Debug.LogWarning("No NeuralNetworkConfig in the companionNN");
        }
        else if (companionNNConfig.OutputType == NNOutputType.State)
        {
            NNSize = companionNNConfig.NNSize.ToArray();
            sensors = companionNNConfig.Sensors;
            states = companionNNConfig.OutputStates;
            startState = states[0];
            NNFrequency = companionNNConfig.NNFrequency;
            
        }
        else
            Debug.LogWarning("Wrong OutputType for the companionNN");

        //construct the neural networks, making sure there wont be any out of bounds issues later
        if (CompanionStateNeuralNetwork == null)
            SetFreshNeuralNetwork();
        if (MovementNN == null)
            SetFreshMovementNeuralNetwork();

        
        //initialise each State in StateNN
        foreach (var state in states)
        {
            state.InitialiseState(this, transform);
        }
        

        //initialise each State in movementNN
        foreach (var state in movementStates)
        {
            state.InitialiseState(this, transform);
        }
        neuralStates = FilterNeuralCompanionStates(states);

        LoadStartingTrainingData();
        currentState = startState;
        currentMovementState = startMovementState;

        //check if neural network parameters should be loaded from file
        if (!loadFileDataOnStart)
            TrainStartingNeuralNetworks();
        else if (fileDataName != null)
        {
            string folder = NNC_Manager.Instance.GetFolderPath();
            string path = Path.Combine(folder, fileDataName, CompanionName);
            Debug.Log("Loading from File: " + path);
            LoadAllNeuralNetworks(path);
        }
            


        StartCoroutine(StateNeuralNetwork());
        StartCoroutine(MovementNeuralNetwork());
    }
    /// <summary>
    /// Loads the Starting Training Data for all neural networks
    /// </summary>
    private void LoadStartingTrainingData()
    {
        
        for (int i = 0; i < trainingData.Count; i++)
        {
            CompanionStateNeuralNetwork.LoadStartingMemory(trainingData[i].companionNN);
            MovementNN.LoadStartingMemory(trainingData[i].movementNN);
            for (int j = 0; j < GetNeuralNetworkStatesCount(); j++)
            {
                neuralStates[j].NeuralNetwork.LoadStartingMemory(trainingData[i].neuralStates[j]);
            }
        }
    }


    private void Update()
    {
        currentState.StateUpdate();
        if (!currentState.DoesStateOverrideMovement() && useNNMovement)
        {
            currentMovementState.StateUpdate();
            Vector3 Targetposition = currentMovementState.GetTargetPosition();
            MoveTo(Targetposition);
        }
    }
    /// <summary>
    /// Moves the companion to the targetPosition
    /// </summary>
    /// <param name="targetposition"></param>
    private void MoveTo(Vector3 targetposition)
    {
        if (navAgent!= null)
        {
            navAgent.isStopped = false;
            navAgent.SetDestination(targetposition);
        }
        else
            Debug.LogWarning("No NavMeshAgent found on Companion!");
    }

    /// <summary>
    /// The player interacts with the companion
    /// </summary>
    public void OnInteract()
    {
        if (popupUI != null && !popupUI.isActiveAndEnabled)
        {
            popupUI.Show(this);
        }
        else if (popupUI == null)
        {
            Debug.LogWarning("CompanionPopupUI not assigned.");
        }
    }
    /// <summary>
    /// A reference to this companions animatordata
    /// </summary>
    /// <returns></returns>
    public NNC_AnimatorInfo GetAnimatorInfo()
    {
        return animatorInfo;
    }

    /// <summary>
    /// Manages the activation of the StateNeuralNetwork
    /// </summary>
    /// <returns></returns>
    IEnumerator StateNeuralNetwork()
    {
        while(true)
        {
            int stateIndex = GetHighestOutputIndex(EvaluateNeuralNetwork());
            if (stateIndex >= 0 && stateIndex < states.Count)
                SwapState(states[stateIndex]);
            else
                Debug.LogWarning("Neural network output index out of bounds.");
            yield return new WaitForSeconds(NNFrequency);
        }
    }
    /// <summary>
    /// Manages the activation of the movement NeuralNetwork
    /// </summary>
    /// <returns></returns>
    IEnumerator MovementNeuralNetwork()
    {
        while (true)
        {
            int stateIndex = GetHighestOutputIndex(EvaluateMovementNeuralNetwork());
            if (stateIndex >= 0 && stateIndex < movementStates.Count)
                SwapMovementState(movementStates[stateIndex]);
            else
                Debug.LogWarning("Neural network output index out of bounds.");
            yield return new WaitForSeconds(MovementNNFrequency);
        }
    }



    
    /// <summary>
    /// Creates a new companion neural network with random values
    /// </summary>
    public void SetFreshNeuralNetwork()
    {
        int totalInputs = 0;
        foreach (var sensor in sensors)
        {
            totalInputs += sensor.SensorSize;
        }

        int totalOutputs = states.Count;
        NNSize[0] = totalInputs;
        NNSize[NNSize.Length - 1] = totalOutputs;
        CompanionStateNeuralNetwork = new NNC_NeuralNetwork(NNSize);
    }
    /// <summary>
    /// Creates a new movement neural network with random values
    /// </summary>
    public void SetFreshMovementNeuralNetwork()
    {
        int totalInputs = 0;
        foreach (var sensor in movementSensors)
        {
            totalInputs += sensor.SensorSize;
        }

        int totalOutputs = movementStates.Count;

        MovementNNSize[0] = totalInputs;
        MovementNNSize[MovementNNSize.Length - 1] = totalOutputs;
        MovementNN = new NNC_NeuralNetwork(MovementNNSize);
    }
    /// <summary>
    /// Gets all the sensordata and places them into a single float[]
    /// </summary>
    /// <returns>sensordata</returns>
    private float[] GetSensorInputs()
    {
        List<float> inputs = new List<float>();
        foreach (var sensor in sensors)
        {
            inputs.AddRange(sensor.GetSensorData(transform));
        }
        return inputs.ToArray();
    }
    /// <summary>
    /// Gets all the sensordata and places them into a single float[]
    /// </summary>
    /// <returns>sensordata</returns>
    private float[] GetMovementSensorInputs()
    {
        List<float> inputs = new List<float>();
        foreach (var sensor in movementSensors)
        {
            inputs.AddRange(sensor.GetSensorData(transform));
        }
        return inputs.ToArray();
    }

    /// <summary>
    /// Swap the state of the neuralStateMachine
    /// </summary>
    /// <param name="state">The new state</param>
    public void SwapState(NNC_CompanionState state)
    {
        if (state.name.Equals(currentState.name))
        {
            return;
        }
        else 
        {
            Debug.Log("Swapping State from " + currentState.name+ " to " + state.name);
            CreateCurrentData(null, state, null, CompanionNeuralNetworkType.CompanionState);
            currentState?.OnStateExit();
            currentState = state;
            currentState?.OnStateEnter();
        }
    }
    /// <summary>
    /// Swap the state of the movement Neural network
    /// </summary>
    /// <param name="state">The new state</param>
    public void SwapMovementState(NNC_MovementState state)
    {
        if (state.name.Equals(currentMovementState.name))
        {
            return;
        }
        else
        {
            Debug.Log("Swapping State from " + currentMovementState.name + " to " + state.name);
            CreateCurrentData(null, null, state, CompanionNeuralNetworkType.Movement);
            currentMovementState?.OnStateExit();
            currentMovementState = state;
            currentMovementState?.OnStateEnter();
        }
    }


    /// <summary>
    /// Gets the companion neural network input values from the sensors.
    /// Then calculates the output with those values.
    /// </summary>
    /// <returns>The float array containing all the output values</returns>
    public float[] EvaluateNeuralNetwork()
    {
        float[] output = CompanionStateNeuralNetwork.ComputeNNOutput(GetSensorInputs());
        return output;
    }
    /// <summary>
    /// Gets the movement neural network input values from the sensors.
    /// Then calculates the output with those values.
    /// </summary>
    /// <returns>The float array containing all the output values</returns>
    public float[] EvaluateMovementNeuralNetwork()
    {
        float[] output = MovementNN.ComputeNNOutput(GetMovementSensorInputs());
        return output;
    }
    /// <summary>
    /// trains all the starting neural networks
    /// </summary>
    public void TrainStartingNeuralNetworks()
    {
        for (int i = 0; i < companionNNConfig.trainingAmount; i++)
        {
            CompanionStateNeuralNetwork.TrainFromMemories();
        }
        for (int i = 0; i < movementNNConfig.trainingAmount; i++)
        {
            MovementNN.TrainFromMemories();
        }

        foreach (NNC_CompanionState state in states)
        {
            if (state is NNC_NeuralCompanionState neuralState)
            {
                for (int i = 0; i < neuralState.NNConfig.trainingAmount; i++)
                {
                    neuralState.NeuralNetwork.TrainFromMemories();
                }
            }
        }
    }
    /// <summary>
    /// trains all the neural networks
    /// </summary>
    public void TrainNeuralNetworks()
    {
        CompanionStateNeuralNetwork.TrainFromMemories();
        MovementNN.TrainFromMemories();

        foreach (NNC_CompanionState state in states)
        {
            if (state is NNC_NeuralCompanionState neuralState)
            {
                neuralState.NeuralNetwork.TrainFromMemories();
            }
        }
    }
    /// <summary>
    /// rewards the neural network by creating a positive memory it trains on
    /// </summary>
    /// <param name="forCompanionStateNN"></param>
    /// <param name="forMovementNN"></param>
    /// <param name="forActiveNeuralState"></param>
    /// <param name="thisMemoryStrength"></param>
    public void CreatePositiveMemory(bool forCompanionStateNN, bool forMovementNN, bool forActiveNeuralState, int thisMemoryStrength = 1)
    {
        if (forCompanionStateNN)
            CompanionStateNeuralNetwork.SaveCurrentDataAsMemory(GetSensorInputs(), true, (int)companionNNConfig.memoryDecayTime, thisMemoryStrength);
        if (forMovementNN)
            MovementNN.SaveCurrentDataAsMemory(GetMovementSensorInputs(), true, (int)movementNNConfig.memoryDecayTime, thisMemoryStrength);
        if (forActiveNeuralState)
        {
            if (currentState is NNC_NeuralCompanionState neuralState)
            {
                neuralState.NeuralNetwork.SaveCurrentDataAsMemory(neuralState.GetSensorInputData(), true, (int)neuralState.NNConfig.memoryDecayTime, thisMemoryStrength);
            }
        }
    }
    /// <summary>
    /// rewards a past decision of the neural network by creating a positive memory it trains on
    /// </summary>
    /// <param name="datatype"></param>
    /// <param name="sensorData"></param>
    /// <param name="thisMemoryStrength"></param>
    public void CreatePositiveMemoryFromData(CompanionNeuralNetworkType datatype, float[] sensorData, int thisMemoryStrength = 1)
    {
        switch (datatype)
        {
            case CompanionNeuralNetworkType.CompanionState:
                CompanionStateNeuralNetwork.SaveCurrentDataAsMemory(sensorData, true, (int)companionNNConfig.memoryDecayTime, thisMemoryStrength);
                break;
            case CompanionNeuralNetworkType.Movement:
                MovementNN.SaveCurrentDataAsMemory(sensorData, true, (int)movementNNConfig.memoryDecayTime, thisMemoryStrength);
                break;
            case CompanionNeuralNetworkType.NeuralStates:
                if (currentState is NNC_NeuralCompanionState neuralState)
                {
                    neuralState.NeuralNetwork.SaveCurrentDataAsMemory(sensorData, true, (int)neuralState.NNConfig.memoryDecayTime, thisMemoryStrength);
                }
                break;
            default:
                break;
        }
    }
    /// <summary>
    /// Punishes the neural network by creating a negative memory it trains on
    /// </summary>
    /// <param name="forCompanionStateNN"></param>
    /// <param name="forMovementNN"></param>
    /// <param name="forActiveNeuralState"></param>
    public void CreateNegativeMemory(bool forCompanionStateNN, bool forMovementNN, bool forActiveNeuralState, int thisMemoryStrength = 1)
    {
        if (forCompanionStateNN)
            CompanionStateNeuralNetwork.SaveCurrentDataAsMemory(GetSensorInputs(), false, (int)companionNNConfig.memoryDecayTime, thisMemoryStrength);
        if (forMovementNN)
            MovementNN.SaveCurrentDataAsMemory(GetMovementSensorInputs(), false, (int)movementNNConfig.memoryDecayTime, thisMemoryStrength);
        if (forActiveNeuralState)
        {
            if (currentState is NNC_NeuralCompanionState neuralState)
            {
                neuralState.NeuralNetwork.SaveCurrentDataAsMemory(neuralState.GetSensorInputData(), false, (int)neuralState.NNConfig.memoryDecayTime, thisMemoryStrength);
            }
        }
    }
    /// <summary>
    /// Punishes a past decision of the neural network by creating a negative memory it trains on
    /// </summary>
    /// <param name="forCompanionStateNN"></param>
    /// <param name="forMovementNN"></param>
    /// <param name="forActiveNeuralState"></param>
    public void CreateNegativeMemoryFromData(CompanionNeuralNetworkType datatype, float[] sensorData, int thisMemoryStrength = 1)
    {
        switch (datatype)
        {
            case CompanionNeuralNetworkType.CompanionState:
                CompanionStateNeuralNetwork.SaveCurrentDataAsMemory(sensorData, false, (int)companionNNConfig.memoryDecayTime, thisMemoryStrength);
                break;
            case CompanionNeuralNetworkType.Movement:
                MovementNN.SaveCurrentDataAsMemory(sensorData, false, (int)movementNNConfig.memoryDecayTime, thisMemoryStrength);
                break;
            case CompanionNeuralNetworkType.NeuralStates:
                if (currentState is NNC_NeuralCompanionState neuralState)
                {
                    neuralState.NeuralNetwork.SaveCurrentDataAsMemory(sensorData, false, (int)neuralState.NNConfig.memoryDecayTime, thisMemoryStrength);
                }
                break;
            default:
                break;
        }
    }
    /// <summary>
    /// Creates a struct of the last decision, which is stored in a list to be referenced later
    /// </summary>
    /// <param name="activeAction"></param>
    public void CreateCurrentData(NNC_CompanionAction activeAction, NNC_CompanionState newState, NNC_MovementState newMovementState, CompanionNeuralNetworkType decisionType)
    {
        switch (decisionType)
        {
            case CompanionNeuralNetworkType.CompanionState:
                if (newState == null || currentState == null)
                    return;
                break;
            case CompanionNeuralNetworkType.Movement:
                if (newMovementState == null || currentMovementState == null)
                    return;
                break;
            case CompanionNeuralNetworkType.NeuralStates:
                if (activeAction == null)
                    return;
                break;
            default:
                break;
        }

        StateData stateData = new StateData();
        stateData.previousState = currentState;
        stateData.previousStateName = currentState.Name;
        stateData.state = newState;
        stateData.stateName = newState?.Name;
        stateData.SensorCompanionInputData = GetSensorInputs();

        MovementData movementData = new MovementData();
        movementData.movement = newMovementState;
        movementData.movementName = newMovementState?.Name;
        movementData.previousMovement = currentMovementState;
        movementData.previousMovementName = currentMovementState.Name;
        movementData.SensorMovementInputData = GetMovementSensorInputs();

        ActionData actionData = new ActionData();
        actionData.action = activeAction;
        actionData.actionName = activeAction?.Name;

        if (currentState is NNC_NeuralCompanionState neuralState)
            actionData.SensorNeuralStateInputData = neuralState.GetSensorInputData();

        CurrentNNData currentNNData = new CurrentNNData();
        currentNNData.decisionType = decisionType;
        currentNNData.stateData = stateData;
        currentNNData.movementData = movementData;
        currentNNData.actionData = actionData;
        currentNNData.DecisionID = decisionCounter;
        decisionCounter++;
        currentNNData.timeOfDecision = Time.time;

        if(decisionType == CompanionNeuralNetworkType.NeuralStates)
        {
            lastActionDecisions.Add(currentNNData);
            if (lastActionDecisions.Count > amountOfDecisionsSaved)
                lastActionDecisions.RemoveAt(0);
        } 
        else if (decisionType == CompanionNeuralNetworkType.CompanionState)
        {
            lastStateDecisions.Add(currentNNData);
            if (lastStateDecisions.Count > amountOfDecisionsSaved)
                lastStateDecisions.RemoveAt(0);
        }
        else if (decisionType == CompanionNeuralNetworkType.Movement)
        {
            lastMovementDecisions.Add(currentNNData);
            if (lastMovementDecisions.Count > amountOfDecisionsSaved)
                lastMovementDecisions.RemoveAt(0);
        }

    }
    /// <summary>
    /// Gets the Actiondata on the last actions.
    /// </summary>
    /// <returns></returns>
    public List<ActionData> GetPastActions()
    {
        List<ActionData> pastActions = new List<ActionData>();
        for (int i = 0; i < lastActionDecisions.Count; i++)
        {
            if (lastActionDecisions[i].decisionType == CompanionNeuralNetworkType.NeuralStates)
            {
                
                ActionData tempActionData = new();
                tempActionData = lastActionDecisions[i].actionData;
                tempActionData.DecisionID = lastActionDecisions[i].DecisionID;
                tempActionData.timeOfDecision = lastActionDecisions[i].timeOfDecision;
                pastActions.Add(tempActionData);
                    
            }
        }
        return pastActions;
    }
    /// <summary>
    /// Gets the Statedata on the last states.
    /// </summary>
    /// <returns></returns>
    public List<StateData> GetPastStates()
    {
        List<StateData> pastStates = new List<StateData>();
        for (int i = 0; i < lastStateDecisions.Count; i++)
        {
            if (lastStateDecisions[i].decisionType == CompanionNeuralNetworkType.CompanionState)
            {
                StateData tempStateData = new();
                tempStateData = lastStateDecisions[i].stateData;
                tempStateData.DecisionID = lastStateDecisions[i].DecisionID;
                tempStateData.timeOfDecision = lastStateDecisions[i].timeOfDecision;
                pastStates.Add(tempStateData);
            }
        }
        return pastStates;
    }
    /// <summary>
    /// Gets the Movementdata on the last movements.
    /// </summary>
    /// <returns></returns>
    public List<MovementData> GetPastMovements()
    {
        List<MovementData> pastMovements = new List<MovementData>();
        for (int i = 0; i < lastMovementDecisions.Count; i++)
        {
            if (lastMovementDecisions[i].decisionType == CompanionNeuralNetworkType.Movement)
            {
                MovementData tempMovementData = new();
                tempMovementData = lastMovementDecisions[i].movementData;
                tempMovementData.DecisionID = lastMovementDecisions[i].DecisionID;
                tempMovementData.timeOfDecision = lastMovementDecisions[i].timeOfDecision;
                pastMovements.Add(tempMovementData);
            }
        }
        return pastMovements;
    }
    /// <summary>
    /// returns the index of the highest value in the float array
    /// </summary>
    /// <param name="values"></param>
    /// <returns></returns>
    private int GetHighestOutputIndex(float[] values)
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

    /// <summary>
    /// Saves all neural networks from their respective jsons
    /// </summary>
    /// <param name="path"></param>
    public void SaveAllNeuralNetworks(string path)
    {
        string statepath = Path.Combine(path, "StateNN.json");
        CompanionStateNeuralNetwork.SaveToFile(statepath);

        string movementpath = Path.Combine(path, "MovementNN.json");
        MovementNN.SaveToFile(movementpath);

        foreach (NNC_CompanionState state in states)
        {
            if (state is NNC_NeuralCompanionState neuralState)
            {
                string nnpath = Path.Combine(path, state.Name + ".json");
                neuralState.NeuralNetwork.SaveToFile(nnpath);

            }
            
        }
    }
    /// <summary>
    /// Loads all neural networks from their respective jsons
    /// </summary>
    /// <param name="path"></param>
    public void LoadAllNeuralNetworks(string path)
    {
        string statepath = Path.Combine(path, "StateNN.json");
        CompanionStateNeuralNetwork = NNC_NeuralNetwork.LoadFromFile(statepath);

        string movementpath = Path.Combine(path, "MovementNN.json");
        MovementNN = NNC_NeuralNetwork.LoadFromFile(movementpath);

        foreach (NNC_CompanionState state in states)
        {
            if (state is NNC_NeuralCompanionState neuralState)
            {
                string nnpath = Path.Combine(path, state.Name + ".json");
                neuralState.SetNeuralNetwork(NNC_NeuralNetwork.LoadFromFile(nnpath));

            }

        }
    }
    /// <summary>
    /// Calculates the input for the respective neural network
    /// </summary>
    /// <param name="NNType"></param>
    /// <param name="neuralStateIndex">Index of the neuralState</param>
    /// <returns>neural network inputs as float[]</returns>
    public float[] GetNeuralNetworkInputs(CompanionNeuralNetworkType NNType, int neuralStateIndex = 0)
    {
        switch (NNType)
        {
            case CompanionNeuralNetworkType.CompanionState:
                return GetSensorInputs();
            case CompanionNeuralNetworkType.Movement:
                return GetMovementSensorInputs();
            case CompanionNeuralNetworkType.NeuralStates:
                if (neuralStateIndex < neuralStates.Count)
                {
                    return neuralStates[neuralStateIndex].GetSensorInputData();
                }
                else
                    Debug.LogError("The neuralStateIndex is out of bounds.");
                return null;
        }
        Debug.LogError("NeuralNetworkType not found on Companion");
        return null;
    }
    /// <summary>
    /// Calculates the output for the respective neural network
    /// </summary>
    /// <param name="NNType"></param>
    /// <param name="neuralStateIndex">Index of the neuralState</param>
    /// <returns>neural network outputs as float[]</returns>
    public float[] GetNeuralNetworkOutputs(CompanionNeuralNetworkType NNType, int neuralStateIndex = 0)
    {
        switch (NNType)
        {
            case CompanionNeuralNetworkType.CompanionState:
                return EvaluateNeuralNetwork();
            case CompanionNeuralNetworkType.Movement:
                return EvaluateMovementNeuralNetwork();
            case CompanionNeuralNetworkType.NeuralStates: 
                if (neuralStateIndex < neuralStates.Count)
                {
                    return neuralStates[neuralStateIndex].GetOutputData();
                }
                else
                    Debug.LogError("The neuralStateIndex is out of bounds.");
                return null;
        }
        Debug.LogError("NeuralNetworkType not found on Companion");
        return null;
    }
    /// <summary>
    /// Gets the name for the respective neural network
    /// </summary>
    /// <param name="NNType"></param>
    /// <param name="neuralStateIndex">Index of the neuralState</param>
    /// <returns>string of the NeuralNetwork name</returns>
    public string GetCorrespondingNNName(CompanionNeuralNetworkType NNType, int neuralStateIndex = 0)
    {
        switch (NNType)
        {
            case CompanionNeuralNetworkType.CompanionState:
                return "CompanionNN";
            case CompanionNeuralNetworkType.Movement:
                return "MovementNN";
            case CompanionNeuralNetworkType.NeuralStates:
                if (neuralStateIndex < neuralStates.Count)
                {
                    return neuralStates[neuralStateIndex].Name + "NN";
                }
                else
                    Debug.LogError("The neuralStateIndex is out of bounds.");
                return null;
        }
        Debug.LogError("NeuralNetworkType not found on Companion");
        return null;
    }

    public int GetNeuralNetworkStatesCount()
    {
        return neuralStates.Count;
    }
    /// <summary>
    /// Checks all the NNC_CompanionStates in list and then adds all NNC_NeuralCompanionState to a list
    /// </summary>
    /// <param name="list"></param>
    /// <returns>List<NNC_NeuralCompanionState></returns>
    private List<NNC_NeuralCompanionState> FilterNeuralCompanionStates(List<NNC_CompanionState> list)
    {
        List<NNC_NeuralCompanionState> neuralStateList = new();
        for (int i = 0; i < list.Count; i++)
        {
            if (list[i] is NNC_NeuralCompanionState nState)
            {
                neuralStateList.Add(nState);
            }
        }
        return neuralStateList;
    }


    [SerializeField] float maxHealth = 100;
    private float currentHealth;

    public float CurrentHealth => currentHealth;
    

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        if (currentHealth < 0)
            currentHealth = 0;
    }

    public float GetHealthPercentage()
    {
        return currentHealth / maxHealth;
    }

    

}

public enum CompanionNeuralNetworkType
{
    CompanionState,
    Movement,
    NeuralStates,
}

public struct ActionData
{
    public NNC_CompanionAction action;
    public string actionName;

    public float[] SensorNeuralStateInputData;

    public int DecisionID;
    public float timeOfDecision;
}

public struct StateData
{
    public NNC_CompanionState state;
    public NNC_CompanionState previousState;
    public string stateName;
    public string previousStateName;

    public float[] SensorCompanionInputData;

    public int DecisionID;
    public float timeOfDecision;
}

public struct MovementData
{
    public NNC_MovementState movement;
    public string movementName;
    public NNC_MovementState previousMovement;
    public string previousMovementName;
    public float[] SensorMovementInputData;

    public int DecisionID;
    public float timeOfDecision;
}

public struct CurrentNNData
{
    public int DecisionID;
    public float timeOfDecision;
    public CompanionNeuralNetworkType decisionType;
    public StateData stateData;
    public MovementData movementData;
    public ActionData actionData;
}