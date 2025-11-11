using System;
using UnityEngine;

public class NNC_Action_RangedAttack : NNC_CompanionAction
{
    [NNC_ExposeInTool("Attack Range")]
    [SerializeField] float attackRange;

    [NNC_ExposeInTool("Attack Time")]
    [SerializeField] float attackTime;

    [NNC_ExposeInTool("Attack Animation Name")]
    [SerializeField] string attackAnimationName;

    [NNC_ExposeInTool("Projectile Prefab")]
    [SerializeField] GameObject projectilePrefab;

    [NNC_ExposeInTool("Projectile Spawnposition")]
    [SerializeField] Vector3 projectileSpawn;
    private float attackRangesqr => attackRange * attackRange;

    [NNC_ExposeInTool("Check specific enemies")]
    public bool hasPriorityTarget = false;

    [NNC_ExposeInTool("Priority Enemy Type", ExposeFieldType.EnemyTypeDropdown)]
    public string priorityEnemyTypeName;

    private bool hasntAttackedyet = true;
    private GameObject targetEnemy;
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
                RangedAttack();
            }
        }
        else if (targetEnemy == null)
            SetTargetEnemy();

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
            NNC_IHostileEntity entity = NNC_Manager.Instance.GetClosestHostileObjectOfTypeWithinRange(parentState.Companion.transform.position, 20, GetPriorityEnemyType());
            if (entity == null)
                SetActionEnded();
            else
            {
                targetEnemy = ((MonoBehaviour)entity).gameObject;
                UpdateTargetPosition();
            }
        }
        else
        {
            NNC_IHostileEntity entity = NNC_Manager.Instance.GetClosestHostileObjectWithinRange(parentState.Companion.transform.position, 20);
            if (entity == null)
                SetActionEnded();
            else
            {
                targetEnemy = ((MonoBehaviour)entity).gameObject;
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
            targetPosition = targetEnemy.transform.position;
        else
            SetActionEnded();
    }
    /// <summary>
    /// Fires a ranged attack
    /// </summary>
    private void RangedAttack()
    {
        parentState.Companion.transform.LookAt(targetPosition);
        GameObject proj = Instantiate(projectilePrefab, GetProjectileSpawnPosition(), Quaternion.identity);
        if (proj.GetComponent<NNC_Projectile>() != null)
            proj.GetComponent<NNC_Projectile>().Initialise(targetPosition);
        else
            Debug.LogWarning("Projectile isnt a NNC_Projectile");

        hasntAttackedyet = false;
        parentState.Companion.animatorInfo.PlayAnimationFromAction(() => {
            //after the animation finishes playing this gets called
            SetActionEnded();
        }, attackAnimationName, attackTime);
    }
    /// <summary>
    /// returns the projectile spawnposition in world space
    /// </summary>
    /// <returns></returns>
    private Vector3 GetProjectileSpawnPosition()
    {
        Vector3 spawnPos = parentState.Companion.transform.position;
        spawnPos += parentState.Companion.transform.forward * projectileSpawn.z;
        spawnPos += parentState.Companion.transform.right * projectileSpawn.x;
        spawnPos += parentState.Companion.transform.up * projectileSpawn.y;

        return spawnPos;
    }
}


