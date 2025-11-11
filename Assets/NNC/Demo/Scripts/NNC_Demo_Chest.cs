using UnityEngine;

[RegisteredWithNNCManager]
public class NNC_Demo_Chest : MonoBehaviour, NNC_IInteractableObject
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

    [SerializeField] Animator animator;

    private void Update()
    {
        if (doesRefill && isEmpty)
            RefillCheck();
    }
    private void Start()
    {
        NNC_Manager.Instance.AddToInteractableObjectsList(this);
    }

    private void RefillCheck()
    {
        if (timeUntilRefill <= refillCounter)
        {
            refillCounter = 0;
            isEmpty = false;
            NNC_Manager.Instance.AddToInteractableObjectsList(this);
            animator.SetTrigger("Close");
        }
        else
            refillCounter += Time.deltaTime;

    }
    public void CompanionInteract()
    {
        Debug.Log("Interacting");
        isEmpty = true;
        NNC_Manager.Instance.RemoveFromInteractableObjectsList(this);
        float lootRng = Random.Range(0, 101);
        animator.SetTrigger("Open");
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
