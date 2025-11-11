using Unity.VisualScripting;
using UnityEngine;

[RegisteredWithNNCManager]
public class NNC_Demo_Basket : MonoBehaviour, NNC_IInteractableObject
{

    public Vector3 Position => transform.position;

    [SerializeField] bool doesRefill = true;
    private bool isEmpty = false;

    [SerializeField] float timeUntilRefill = 10;
    private float refillCounter = 0;

    [SerializeField, Tooltip("Chance of Loot in % numbers 0-100")] float successChance;
    [SerializeField] float displayTime = 3;
    [SerializeField] GameObject successDisplay;
    [SerializeField] GameObject failureDisplay;
    private void Start()
    {
        NNC_Manager.Instance.AddToInteractableObjectsList(this);
    }
    private void Update()
    {
        if (doesRefill && isEmpty)
            RefillCheck();
    }

    private void RefillCheck()
    {
        if (timeUntilRefill <= refillCounter)
        {
            refillCounter = 0;
            isEmpty = false;
            NNC_Manager.Instance.AddToInteractableObjectsList(this);
        }
        else
            refillCounter += Time.deltaTime;

    }
    public void CompanionInteract()
    {
        Debug.Log("Basket interacted");
        isEmpty = true;
        NNC_Manager.Instance.RemoveFromInteractableObjectsList(this);
        float lootRng = Random.Range(0, 100);
        if (lootRng < successChance)
            successDisplay.SetActive(true);
        else
            failureDisplay.SetActive(true);
        Invoke(nameof(DeactivateDisplays), displayTime);
    }

    private void DeactivateDisplays()
    {
        successDisplay.SetActive(false);
        failureDisplay.SetActive(false);
    }

}