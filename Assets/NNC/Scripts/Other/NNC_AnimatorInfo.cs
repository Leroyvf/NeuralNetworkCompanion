using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class NNC_AnimatorInfo : MonoBehaviour
{
    private Animator animator;
    private NavMeshAgent agent;
    private NNC_Companion companion;

    private void Start()
    {
        animator = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
        companion = GetComponent<NNC_Companion>();
    }
    private void Update()
    {
        float speed = agent.velocity.magnitude;
        animator.SetFloat("CurrentSpeed", speed);
    }
    /// <summary>
    /// Updates the float parameter in the animator
    /// </summary>
    /// <param name="animationParameter">name of the parameter</param>
    /// <param name="value">float value</param>
    public void UpdateAnimatorFloat(string animationParameter, float value)
    {
        animator.SetFloat(animationParameter, value);
    }
    /// <summary>
    /// Activates a trigger parameter in the animator. 
    /// Does a callback after animationDuration has passed
    /// </summary>
    /// <param name="onAnimatedEnd"></param>
    /// <param name="animationParameter">the parameter name in the animator</param>
    /// <param name="animationDuration"></param>
    public void PlayAnimationFromAction(Action onAnimatedEnd, string animationParameter, float animationDuration)
    {
        animator.SetTrigger(animationParameter);

        StartCoroutine(WaitThenCall(animationDuration, onAnimatedEnd));
    }

    private IEnumerator WaitThenCall(float time, Action callback)
    {
        yield return new WaitForSeconds(time);
        callback?.Invoke();
    }
}
