using System;
using TMPro;
using UnityEngine;

public class NNC_Action_InteractWithObject : NNC_CompanionAction
{
    [NNC_ExposeInTool("Interact Range")]
    [SerializeField] float interactRange;

    [NNC_ExposeInTool("Interact Time")]
    [SerializeField] float interactTime;

    [NNC_ExposeInTool("Interact Animation Name")]
    [SerializeField] string interactAnimationName;
    private float interactRangesqr => interactRange * interactRange;

    [NNC_ExposeInTool("Check specific objects")]
    public bool hasPriorityTarget = false;

    [NNC_ExposeInTool("Priority Object Type", ExposeFieldType.InteractableObjectDropdown)]
    public string priorityObjectTypeName;

    private bool hasntInteractededyet = true;
    private NNC_IInteractableObject targetObject;
    public override bool OnActionStart()
    {
        targetObject = null;
        SetTargetObject();
        hasntInteractededyet = true;
        base.OnActionStart();
        return hasActionEnded;
    }
    public override void ActionUpdate()
    {
        if (OverrideMovement && targetObject != null)
        {
            if ((targetPosition - parentState.Companion.transform.position).sqrMagnitude >= interactRangesqr)
            {
                //moveTo object
                UpdateTargetPosition();
                MoveTo(targetPosition);
            }
            else if (hasntInteractededyet)
            {
                StopMovement();
                Interact();
            }
        }
        else if (targetObject == null)
            SetActionEnded();
    }


    public override void OnActionEnd()
    {
        base.OnActionEnd();
    }
    /// <summary>
    /// converts the priorityObjectTypeName string into its corresponding type
    /// </summary>
    /// <returns></returns>
    public Type GetPriorityEnemyType()
    {
        if (string.IsNullOrEmpty(priorityObjectTypeName))
            return null;
        return Type.GetType(priorityObjectTypeName);
    }
    /// <summary>
    /// Sets the closest enemy as the targetObjects, checks for priority
    /// </summary>
    public void SetTargetObject()
    {
        if (hasPriorityTarget)
        {
            targetObject = NNC_Manager.Instance.GetClosestInteractableObjectOfTypeWithinRange(parentState.Companion.transform.position, 20, GetPriorityEnemyType());
            if (targetObject == null)
                SetActionEnded();
            else
            {
                UpdateTargetPosition();
            }
        }
        else
        {
            targetObject = NNC_Manager.Instance.GetClosestInteractableObjectWithinRange(parentState.Companion.transform.position, 20);
            if (targetObject == null)
                SetActionEnded();
            else
            {
                UpdateTargetPosition();
            }
        }
    }
    /// <summary>
    /// Updates TargetPosition based on targetObjects position
    /// </summary>
    protected override void UpdateTargetPosition()
    {
        if (targetObject != null)
            targetPosition = targetObject.Position;
    }
    /// <summary>
    /// The companion does a the Object interaction
    /// </summary>
    private void Interact()
    {
        parentState.Companion.transform.LookAt(targetPosition);
        hasntInteractededyet = false;
        targetObject.CompanionInteract();
        parentState.Companion.animatorInfo.PlayAnimationFromAction(() =>
        {
            //after the animation finishes playing this gets called
            SetActionEnded();
        }, interactAnimationName, interactTime);
    }
}