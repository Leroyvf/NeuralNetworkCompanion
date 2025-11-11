using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Unity.Burst.Intrinsics.X86.Avx;

public class NNC_CompanionPopupUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] List<GameObject> actionPanels = new ();
    [SerializeField] List<GameObject> movementPanels = new();
    [SerializeField] List<GameObject> statePanels = new();
    [SerializeField] Button closeButton;
    [SerializeField] TMP_Text stateText;
    [SerializeField] TMP_Dropdown nnSelectorDropdown;
    [SerializeField] GameObject contentBoxActions;
    [SerializeField] GameObject actionPrefab;
    [SerializeField] GameObject contentBoxMovement;
    [SerializeField] GameObject movementPrefab;
    [SerializeField] GameObject contentBoxState;
    [SerializeField] GameObject statePrefab;
    [SerializeField] TMP_InputField inputfieldSaveName;
    NNC_Companion companion;

    List<ActionData> currentActionList;

    [SerializeField] Slider strengthField;
    [SerializeField] TMP_Text sliderOutput;
    private int NNAdjustmentStrength = 3;
    
    void Start()
    {
        closeButton.onClick.AddListener(Hide);
        Hide(); // ensure it starts hidden
    }

    /// <summary>
    /// Opens up the popup UI window
    /// </summary>
    /// <param name="comp">The companion whose data is displayed</param>
    public void Show(NNC_Companion comp)
    {
        Time.timeScale = 0f;
        gameObject.SetActive(true);
        companion = comp;

        AssignActions();
        AssignStates();
        AssignMovements();

        //The UI shows which state the companion is in
        stateText.text = "Companion is in the " + comp.CurrentStateName + " state.";
        nnSelectorDropdown.options[2].text = "Current State: " + comp.CurrentStateName;
        nnSelectorDropdown.RefreshShownValue();

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    /// <summary>
    /// Disables the popup window
    /// </summary>
    public void Hide()
    {
        Time.timeScale = 1f;
        gameObject.SetActive(false);
        CleanUpPanels();
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }
    /// <summary>
    /// Activates the decision display of the corresponding dropdown selection
    /// </summary>
    public void onDropDownChange()
    {
        switch (nnSelectorDropdown.value)
        {
            case 0:
                contentBoxState.SetActive(true);
                contentBoxMovement.SetActive(false);
                contentBoxActions.SetActive(false);
                break;
            case 1:
                contentBoxState.SetActive(false);
                contentBoxMovement.SetActive(true);
                contentBoxActions.SetActive(false);
                break;
            case 2:
                contentBoxState.SetActive(false);
                contentBoxMovement.SetActive(false);
                contentBoxActions.SetActive(true);
                break;
            default:
                break;
        }
    }
    /// <summary>
    /// Removes everything in the decisionPanels
    /// </summary>
    private void CleanUpPanels()
    {
        for (int i = actionPanels.Count-1; i >= 0; i--)
        {
            Destroy(actionPanels[i]);
        }
        for (int i = statePanels.Count - 1; i >= 0; i--)
        {
            Destroy(statePanels[i]);
        }
        for (int i = movementPanels.Count - 1; i >= 0; i--)
        {
            Destroy(movementPanels[i]);
        }
        movementPanels.Clear();
        statePanels.Clear();
        actionPanels.Clear();
    }

    /// <summary>
    /// Gets the Action decisions from the companion and adds them to the action decision UI panel
    /// </summary>
    private void AssignActions()
    {
        List<ActionData> currentActionList = companion.GetPastActions();
        for (int i = 0; i < currentActionList.Count; i++)
        {
            GameObject newPanel = Instantiate(actionPrefab, contentBoxActions.transform);
            actionPanels.Insert(0, newPanel);
            int capturedIndex = i;
            newPanel.transform.SetAsFirstSibling();
            newPanel.transform.GetChild(0).GetComponent<TMP_Text>().text = currentActionList[i].actionName;
            newPanel.transform.GetChild(1).GetComponent<TMP_Text>().text = Mathf.Round(Time.time - currentActionList[i].timeOfDecision) + "s ago";


            Button rewardButton = newPanel.transform.GetChild(2).GetComponent<Button>();
            if(rewardButton != null)
            {
                //Remove old Listeners
                rewardButton.onClick.RemoveAllListeners();
                //Add new Listener
                rewardButton.onClick.AddListener(() =>
                {
                    float[] storedSensors = currentActionList[capturedIndex].SensorNeuralStateInputData;
                    companion.CreatePositiveMemoryFromData(CompanionNeuralNetworkType.NeuralStates, storedSensors, NNAdjustmentStrength);
                });
            }
            else
                Debug.LogError("No reward Button found");

            Button punishButton = newPanel.transform.GetChild(3).GetComponent<Button>();
            if (punishButton != null)
            {
                //Remove old Listeners
                punishButton.onClick.RemoveAllListeners();
                //Add new Listener
                punishButton.onClick.AddListener(() =>
                {
                    float[] storedSensors = currentActionList[capturedIndex].SensorNeuralStateInputData;
                    companion.CreateNegativeMemoryFromData(CompanionNeuralNetworkType.NeuralStates, storedSensors, NNAdjustmentStrength);
                });
            }
            else
                Debug.LogError("No punish Button found");
        }
    }
    /// <summary>
    /// Gets the State decisions from the companion and adds them to the state decision UI panel
    /// </summary>
    private void AssignStates()
    {
        List<StateData> currentStatesList = companion.GetPastStates();
        for (int i = 0; i < currentStatesList.Count; i++)
        {
            GameObject newPanel = Instantiate(statePrefab, contentBoxState.transform);
            statePanels.Insert(0, newPanel);
            int capturedIndex = i;
            newPanel.transform.SetAsFirstSibling();
            newPanel.transform.GetChild(0).GetComponent<TMP_Text>().text = currentStatesList[i].previousStateName;
            newPanel.transform.GetChild(1).GetComponent<TMP_Text>().text = currentStatesList[i].stateName;
            newPanel.transform.GetChild(2).GetComponent<TMP_Text>().text = Mathf.Round(Time.time - currentStatesList[i].timeOfDecision) + "s ago";

            Button rewardButton = newPanel.transform.GetChild(3).GetComponent<Button>();
            if (rewardButton != null)
            {
                //Remove old Listeners
                rewardButton.onClick.RemoveAllListeners();
                //Add new Listener
                rewardButton.onClick.AddListener(() =>
                {
                    float[] storedSensors = currentStatesList[capturedIndex].SensorCompanionInputData;
                    companion.CreatePositiveMemoryFromData(CompanionNeuralNetworkType.CompanionState, storedSensors, NNAdjustmentStrength);

                });
            }
            else
                Debug.LogError("No reward Button found");

            Button punishButton = newPanel.transform.GetChild(4).GetComponent<Button>();
            if (punishButton != null)
            {
                //Remove old Listeners
                punishButton.onClick.RemoveAllListeners();
                //Add new Listener
                punishButton.onClick.AddListener(() =>
                {
                    float[] storedSensors = currentStatesList[capturedIndex].SensorCompanionInputData;
                    companion.CreateNegativeMemoryFromData(CompanionNeuralNetworkType.CompanionState, storedSensors, NNAdjustmentStrength);

                });
            }
            else
                Debug.LogError("No punish Button found");
        }
    }
    /// <summary>
    /// Gets the Movement decisions from the companion and adds them to the movement decision UI panel
    /// </summary>
    private void AssignMovements()
    {
        List<MovementData> currentMovementsList = companion.GetPastMovements();
        for (int i = 0; i < currentMovementsList.Count; i++)
        {
            GameObject newPanel = Instantiate(movementPrefab, contentBoxMovement.transform);
            movementPanels.Insert(0, newPanel);
            int capturedIndex = i;
            newPanel.transform.SetAsFirstSibling();
            newPanel.transform.GetChild(0).GetComponent<TMP_Text>().text = currentMovementsList[i].previousMovementName;
            newPanel.transform.GetChild(1).GetComponent<TMP_Text>().text = currentMovementsList[i].movementName;
            newPanel.transform.GetChild(2).GetComponent<TMP_Text>().text = Mathf.Round(Time.time - currentMovementsList[i].timeOfDecision) + "s ago";

            Button rewardButton = newPanel.transform.GetChild(3).GetComponent<Button>();
            if (rewardButton != null)
            {
                //Remove old Listeners
                rewardButton.onClick.RemoveAllListeners();
                //Add new Listener
                rewardButton.onClick.AddListener(() =>
                {
                    float[] storedSensors = currentMovementsList[capturedIndex].SensorMovementInputData;
                    companion.CreatePositiveMemoryFromData(CompanionNeuralNetworkType.Movement, storedSensors, NNAdjustmentStrength);

                });
            }
            else
                Debug.LogError("No reward Button found");

            Button punishButton = newPanel.transform.GetChild(4).GetComponent<Button>();
            if (punishButton != null)
            {
                //Remove old Listeners
                punishButton.onClick.RemoveAllListeners();
                //Add new Listener
                punishButton.onClick.AddListener(() =>
                {
                    float[] storedSensors = currentMovementsList[capturedIndex].SensorMovementInputData;
                    companion.CreateNegativeMemoryFromData(CompanionNeuralNetworkType.Movement, storedSensors, NNAdjustmentStrength);

                });
            }
            else
                Debug.LogError("No punish Button found");
        }
    }

    public void PunishCompanionNN()
    {
        companion.CreateNegativeMemory(true, false, false, NNAdjustmentStrength);
    }
    public void OnSliderChange()
    {
        NNAdjustmentStrength = (int)strengthField.value;
        sliderOutput.text = "" + NNAdjustmentStrength;
    }

    public void TrainCompanion()
    {
        companion.TrainNeuralNetworks();
        Debug.Log("Training");
    }

    public void SaveNeuralNetwork()
    {
        NNC_Manager.Instance.SaveAllNeuralNetworks(inputfieldSaveName.text);
        Debug.Log("Saved in "+ inputfieldSaveName.text);
    }

    public void LoadNeuralNetwork()
    {
        NNC_Manager.Instance.LoadAllNeuralNetworks(inputfieldSaveName.text);
        Debug.Log("Loaded from " + inputfieldSaveName.text);
    }
}
