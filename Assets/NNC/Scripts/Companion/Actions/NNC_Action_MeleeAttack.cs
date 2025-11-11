using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Neural Network Companion/Actions/Melee Attack")]
public class NNC_Action_MeleeAttack : NNC_CompanionAction
{
    [NNC_ExposeInTool("Attack Range")]
    [SerializeField] float attackRange;

    [NNC_ExposeInTool("Attack Damage")]
    [SerializeField] float attackDamage;

    [NNC_ExposeInTool("Attack Time")]
    [SerializeField] float attackTime;

    [NNC_ExposeInTool("Attack Animation Name")]
    [SerializeField] string attackAnimationName;
    private float attackRangesqr => attackRange * attackRange;

    [NNC_ExposeInTool("Check specific enemies")]
    public bool hasPriorityTarget = false;

    [NNC_ExposeInTool("Priority Enemy Type", ExposeFieldType.EnemyTypeDropdown)]
    public string priorityEnemyTypeName;

    private bool hasntAttackedyet = true;
    private NNC_IHostileEntity targetEnemy;
    public override bool OnActionStart()
    {
        targetEnemy = null;
        SetTargetEnemy();
        hasntAttackedyet = true;
        base.OnActionStart();
        return hasActionEnded;
    }
    public override void ActionUpdate()
    {
        if (OverrideMovement && targetEnemy != null)
        {
            if ((targetPosition - parentState.Companion.transform.position).sqrMagnitude >= attackRangesqr)
            {
                //moveTo enemy
                UpdateTargetPosition();
                MoveTo(targetPosition);
            }
            else if (hasntAttackedyet)
            {
                StopMovement();
                MeleeAttack();
            }
        } 
        else if (targetEnemy == null)
            SetActionEnded();
    }


    public override void OnActionEnd()
    {
        base.OnActionEnd();
    }
    /// <summary>
    /// converts the priorityEnemyTypeName string into its corresponding type
    /// </summary>
    /// <returns></returns>
    public Type GetPriorityEnemyType()
    {
        if (string.IsNullOrEmpty(priorityEnemyTypeName))
            return null;
        return Type.GetType(priorityEnemyTypeName);
    }
    /// <summary>
    /// Sets the closest enemy as the TargetEnemy, checks for priority
    /// </summary>
    public void SetTargetEnemy()
    {
        if (hasPriorityTarget)
        {
            targetEnemy = NNC_Manager.Instance.GetClosestHostileObjectOfTypeWithinRange(parentState.Companion.transform.position, 20, GetPriorityEnemyType());
            if (targetEnemy == null)
                SetActionEnded();
            else
            {
                UpdateTargetPosition();
            }
        }
        else
        {
            targetEnemy = NNC_Manager.Instance.GetClosestHostileObjectWithinRange(parentState.Companion.transform.position, 20);
            if (targetEnemy == null)
                SetActionEnded();
            else
            {
                UpdateTargetPosition();
            }
        }
    }
    /// <summary>
    /// Updates TargetPosition based on targetEnemys position
    /// </summary>
    protected override void UpdateTargetPosition()
    {
        if (targetEnemy != null)
            targetPosition = targetEnemy.Position;
    }
    /// <summary>
    /// THe companion does a melee attack
    /// </summary>
    private void MeleeAttack()
    {
        parentState.Companion.transform.LookAt(targetPosition);
        hasntAttackedyet = false;
        targetEnemy.TakeDamage(attackDamage);
        parentState.Companion.animatorInfo.PlayAnimationFromAction(() => {
            //after the animation finishes playing this gets called
            SetActionEnded();
        }, attackAnimationName, attackTime);
    }
}
