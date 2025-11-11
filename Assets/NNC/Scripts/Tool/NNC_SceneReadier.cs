using UnityEngine;
using System;
using UnityEditor;

public class NNC_SceneReadier : MonoBehaviour
{
    public static event Action OnSceneReady;

    private void Start()
    {
        StartCoroutine(NotifyAfterFrame());
    }

    private System.Collections.IEnumerator NotifyAfterFrame()
    {
        yield return null; // Wait for one frame
        OnSceneReady?.Invoke();
        
    }
}

