using System;
using System.Collections.Generic;
using System.IO;
using Unity.VisualScripting;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;

[RequireComponent(typeof(NNC_NNDataInitializer))]
public class NNC_Manager : MonoBehaviour
{
    public static NNC_Manager Instance { get; private set; }
    [SerializeField] Transform playerTransform;
    public Transform GetPlayerTransform => playerTransform;


    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
            Destroy(gameObject);

        SetSavePaths();
    }
  

    #region Companion

    private List<NNC_Companion> companionList= new();
    /// <summary>
    /// adds the companion to the companionlist
    /// </summary>
    /// <param name="toBeAdded"></param>
    public void AddToCompanionList(NNC_Companion toBeAdded)
    {
        if (!companionList.Contains(toBeAdded))
            companionList.Add(toBeAdded);
    }
    /// <summary>
    /// removes the companion from the companionlist
    /// </summary>
    /// <param name="toBeRemoved"></param>
    public void RemoveFromCompanionList(NNC_Companion toBeRemoved)
    {
        if (companionList.Contains(toBeRemoved))
            companionList.Remove(toBeRemoved);
    }
    /// <summary>
    /// returns the amount of companions
    /// </summary>
    /// <param name="index"></param>
    /// <returns></returns>
    public NNC_Companion GetCompanionFromList(int index)
    {
        if (index >= companionList.Count)
            return null;
        return companionList[index];
    }

    
    /// <summary>
    /// This method updated the trainingData with the current sensordata from the companion
    /// </summary>
    /// <param name="trainingData"></param>
    /// <returns></returns>
    public NNC_TrainingData UpdateCompanionTrainingData(NNC_TrainingData trainingData)
    {
        
        Debug.Log("Updating " + trainingData.name);
        
        //Update Companion neural Network data
        trainingData.companionNN.Inputs = companionList[0].GetNeuralNetworkInputs(CompanionNeuralNetworkType.CompanionState);
        trainingData.companionNN.Outputs = companionList[0].GetNeuralNetworkOutputs(CompanionNeuralNetworkType.CompanionState);
        trainingData.companionNN.CorrespondingNeuralNetworkName = companionList[0].GetCorrespondingNNName(CompanionNeuralNetworkType.CompanionState);
        for (int i = 0; i < trainingData.companionNN.Outputs.Length; i++)
        {
            trainingData.companionNN.Outputs[i] = 0f;
        }
#if UNITY_EDITOR
        EditorUtility.SetDirty(trainingData.companionNN);
#endif
        //Update Movement neural Network data
        trainingData.movementNN.Inputs = companionList[0].GetNeuralNetworkInputs(CompanionNeuralNetworkType.Movement);
        trainingData.movementNN.Outputs = companionList[0].GetNeuralNetworkOutputs(CompanionNeuralNetworkType.Movement);
        trainingData.movementNN.CorrespondingNeuralNetworkName = companionList[0].GetCorrespondingNNName(CompanionNeuralNetworkType.Movement);
        for (int i = 0; i < trainingData.movementNN.Outputs.Length; i++)
        {
            trainingData.movementNN.Outputs[i] = 0f;
        }
#if UNITY_EDITOR
        EditorUtility.SetDirty(trainingData.movementNN);
#endif
        int companionNeuralStatesCount = companionList[0].GetNeuralNetworkStatesCount();
        
        // Shrink neuralStates list if it's too long
        if (trainingData.neuralStates.Count > companionNeuralStatesCount)
        {
            trainingData.neuralStates.RemoveRange(companionNeuralStatesCount, trainingData.neuralStates.Count - companionNeuralStatesCount);
        }
        // Expand neuralStates listif it's too short
        else if (trainingData.neuralStates.Count < companionNeuralStatesCount)
        {
            int itemsToAdd = companionNeuralStatesCount - trainingData.neuralStates.Count;
            for (int i = 0; i < itemsToAdd; i++)
            {
#if UNITY_EDITOR
                NNC_MemorySO neuralStateNN = ScriptableObject.CreateInstance<NNC_MemorySO>();
                string memorySavePath = $"Assets/NNC/ScriptableObjects/Memories";
                if (!Directory.Exists(memorySavePath))
                    Directory.CreateDirectory(memorySavePath);

                string neuralStateNNAssetPath = AssetDatabase.GenerateUniqueAssetPath($"{memorySavePath}/{trainingData.SceneName}_Memory_NeuralState.asset");
                AssetDatabase.CreateAsset(neuralStateNN, neuralStateNNAssetPath);
                trainingData.neuralStates.Add(neuralStateNN);               
                EditorUtility.SetDirty(neuralStateNN);
#endif
            }
        }
        
        //Update each neuralState neural network data
        for (int i = 0; i < trainingData.neuralStates.Count; i++)
        {
            trainingData.neuralStates[i].Inputs = companionList[0].GetNeuralNetworkInputs(CompanionNeuralNetworkType.NeuralStates, i);
            trainingData.neuralStates[i].Outputs = companionList[0].GetNeuralNetworkOutputs(CompanionNeuralNetworkType.NeuralStates, i);
            trainingData.neuralStates[i].CorrespondingNeuralNetworkName = companionList[0].GetCorrespondingNNName(CompanionNeuralNetworkType.NeuralStates, i);
            for (int j = 0; j < trainingData.neuralStates[i].Outputs.Length; j++)
            {
                trainingData.neuralStates[i].Outputs[j] = 0f;
            }
#if UNITY_EDITOR
            EditorUtility.SetDirty(trainingData.neuralStates[i]);
#endif
        }
        return trainingData;
    }
    #endregion

    #region Entities

    #region FriendlyEntities

    private List<NNC_IFriendlyEntity> friendlyEntityList = new();
    /// <summary>
    /// Adds a NNC_IFriendlyEntity to its list
    /// </summary>
    /// <param name="toBeAdded"></param>
    public void AddToFriendlyList(NNC_IFriendlyEntity toBeAdded)
    {
        if(!friendlyEntityList.Contains(toBeAdded))
            friendlyEntityList.Add(toBeAdded);
    }
    /// <summary>
    /// Removes a NNC_IFriendlyEntity to its list
    /// </summary>
    /// <param name="toBeAdded"></param>
    public void RemoveFromFriendlyList(NNC_IFriendlyEntity toBeRemoved)
    {
        if(friendlyEntityList.Contains(toBeRemoved))
            friendlyEntityList.Remove(toBeRemoved);
    }
    /// <summary>
    /// returns the distance to the closest NNC_IFriendlyEntity within range
    /// </summary>
    /// <param name="position">start position</param>
    /// <param name="range">detection range</param>
    /// <returns>float</returns>
    public float GetDistanceToClosestFriendlyObjectWithinRange(Vector3 position, float range)
    {
        float minDistance = range * range;
        NNC_IFriendlyEntity closestFriendly = null;
        float distance = 0;

        for (int i = 0; i < friendlyEntityList.Count; i++)
        {
            distance = (position - hostileEntityList[i].Position).sqrMagnitude;
            if (distance < minDistance)
            {
                closestFriendly = friendlyEntityList[i];
                minDistance = distance;
            }
        }
        return minDistance;
    }
    /// <summary>
    /// returns the distance to the closest NNC_IFriendlyEntity within range
    /// </summary>
    /// <param name="position">start position</param>
    /// <param name="range">detection range</param>
    /// <param name="targetType">what type of FriendlyEntity should be counted</param>
    /// <returns>float</returns>
    public float GetDistanceToClosestFriendlyObjectOfTypeWithinRange(Vector3 position, float range, Type targetType)
    {
        float minDistance = range * range;
        NNC_IFriendlyEntity closestFriendly = null;

        foreach (var entity in friendlyEntityList)
        {
            if (entity == null || !targetType.IsAssignableFrom(entity.GetType()))
                continue;

            float distance = (position - entity.Position).sqrMagnitude;
            if (distance < minDistance)
            {
                closestFriendly = entity;
                minDistance = distance;
            }
        }

        return minDistance;
    }
    /// <summary>
    /// returns the closest NNC_IFriendlyEntity within range
    /// </summary>
    /// <param name="position">start position</param>
    /// <param name="range">detection range</param>
    /// <returns>NNC_IFriendlyEntity</returns>
    public NNC_IFriendlyEntity GetClosestFriendlyObjectWithinRange(Vector3 position, float range)
    {
        float minDistance = range * range;
        NNC_IFriendlyEntity closestFriendly = null;
        float distance = 0;

        for (int i = 0; i < friendlyEntityList.Count; i++)
        {
            distance = (position - hostileEntityList[i].Position).sqrMagnitude;
            if (distance < minDistance)
            {
                closestFriendly = friendlyEntityList[i];
                minDistance = distance;
            }
        }
        return closestFriendly;
    }
    /// <summary>
    /// returns the closest NNC_IFriendlyEntity within range
    /// </summary>
    /// <param name="position">start position</param>
    /// <param name="range">detection range</param>
    /// <param name="targetType">what type of FriendlyEntity should be counted</param>
    /// <returns>NNC_IFriendlyEntity</returns>
    public NNC_IFriendlyEntity GetClosestFriendlyObjectOfTypeWithinRange(Vector3 position, float range, Type targetType)
    {
        float minDistance = range * range;
        NNC_IFriendlyEntity closestFriendly = null;

        foreach (var entity in friendlyEntityList)
        {
            if (entity == null || !targetType.IsAssignableFrom(entity.GetType()))
                continue;

            float distance = (position - entity.Position).sqrMagnitude;
            if (distance < minDistance)
            {
                closestFriendly = entity;
                minDistance = distance;
            }
        }
        return closestFriendly;
    }
    /// <summary>
    /// returns amount of NNC_IFriendlyEntity within range
    /// </summary>
    /// <param name="position">start position</param>
    /// <param name="range">detection range</param>
    /// <returns>int</returns>
    public int GetAmountOfFriendliesWithinRange(Vector3 position, float range)
    {
        float minDistance = range * range;
        float distance = 0;
        int amount = 0;

        for (int i = 0; i < friendlyEntityList.Count; i++)
        {
            distance = (position - hostileEntityList[i].Position).sqrMagnitude;
            if (distance < minDistance)
            {
                amount++;
            }
        }
        return amount;
    }
    /// <summary>
    /// returns amount of NNC_IFriendlyEntity within range
    /// </summary>
    /// <param name="position">start position</param>
    /// <param name="range">detection range</param>
    /// <param name="targetType">what type of FriendlyEntity should be counted</param>
    /// <returns>int</returns>
    public int GetAmountOfFriendliesOfTypeWithinRange(Vector3 position, float range, Type targetType)
    {
        float minDistance = range * range;
        int amount = 0;

        foreach (var entity in friendlyEntityList)
        {
            if (entity == null || !targetType.IsAssignableFrom(entity.GetType()))
                continue;

            float distance = (position - entity.Position).sqrMagnitude;
            if (distance < minDistance)
            {
                amount++;
            }
        }
        return amount;
    }
    #endregion

    #region NeutralEntities

    private List<NNC_INeutralEntity> neutralEntityList = new();
    /// <summary>
    /// Adds a NNC_INeutralEntity to its list
    /// </summary>
    /// <param name="toBeAdded"></param>
    public void AddToNeutralList(NNC_INeutralEntity toBeAdded)
    {
        if(!neutralEntityList.Contains(toBeAdded))
            neutralEntityList.Add(toBeAdded);
    }
    /// <summary>
    /// Removes a NNC_INeutralEntity to its list
    /// </summary>
    /// <param name="toBeAdded"></param>
    public void RemoveFromNeutralList(NNC_INeutralEntity toBeRemoved)
    {
        if(neutralEntityList.Contains(toBeRemoved))
            neutralEntityList.Remove(toBeRemoved);
    }
    /// <summary>
    /// returns the distance to the closest NNC_INeutralEntity within range
    /// </summary>
    /// <param name="position">start position</param>
    /// <param name="range">detection range</param>
    /// <returns>float</returns>
    public float GetDistanceToClosestNeutralObjectWithinRange(Vector3 position, float range)
    {
        float minDistance = range * range;
        NNC_INeutralEntity closestNeutral = null;
        float distance = 0;

        for (int i = 0; i < neutralEntityList.Count; i++)
        {
            distance = (position - hostileEntityList[i].Position).sqrMagnitude;
            if (distance < minDistance)
            {
                closestNeutral = neutralEntityList[i];
                minDistance = distance;
            }
        }
        return minDistance;
    }
    /// <summary>
    /// returns the distance to the closest NNC_INeutralEntity within range
    /// </summary>
    /// <param name="position">start position</param>
    /// <param name="range">detection range</param>
    /// <param name="targetType">what type of NeutralEntity should be counted</param>
    /// <returns>float</returns>
    public float GetDistanceToClosestNeutralObjectOfTypeWithinRange(Vector3 position, float range, Type targetType)
    {
        float minDistance = range * range;
        NNC_INeutralEntity closestNeutral = null;

        foreach (var entity in neutralEntityList)
        {
            if (entity == null || !targetType.IsAssignableFrom(entity.GetType()))
                continue;

            float distance = (position - entity.Position).sqrMagnitude;
            if (distance < minDistance)
            {
                closestNeutral = entity;
                minDistance = distance;
            }
        }

        return minDistance;
    }
    /// <summary>
    /// returns the closest NNC_INeutralEntity within range
    /// </summary>
    /// <param name="position">start position</param>
    /// <param name="range">detection range</param>
    /// <returns>NNC_INeutralEntity</returns>
    public NNC_INeutralEntity GetClosestNeutralObjectWithinRange(Vector3 position, float range)
    {
        float minDistance = range * range;
        NNC_INeutralEntity closestNeutral = null;
        float distance = 0;

        for (int i = 0; i < neutralEntityList.Count; i++)
        {
            distance = (position - hostileEntityList[i].Position).sqrMagnitude;
            if (distance < minDistance)
            {
                closestNeutral = neutralEntityList[i];
                minDistance = distance;
            }
        }
        return closestNeutral;
    }
    /// <summary>
    /// returns the closest NNC_INeutralEntity within range
    /// </summary>
    /// <param name="position">start position</param>
    /// <param name="range">detection range</param>
    /// <param name="targetType">what type of NeutralEntity should be counted</param>
    /// <returns>NNC_INeutralEntity</returns>
    public NNC_INeutralEntity GetClosestNeutralObjectOfTypeWithinRange(Vector3 position, float range, Type targetType)
    {
        float minDistance = range * range;
        NNC_INeutralEntity closestNeutral = null;

        foreach (var entity in neutralEntityList)
        {
            if (entity == null || !targetType.IsAssignableFrom(entity.GetType()))
                continue;

            float distance = (position - entity.Position).sqrMagnitude;
            if (distance < minDistance)
            {
                closestNeutral = entity;
                minDistance = distance;
            }
        }
        return closestNeutral;
    }
    /// <summary>
    /// returns amount of NNC_IFriendlyEntity within range
    /// </summary>
    /// <param name="position">start position</param>
    /// <param name="range">detection range</param>
    /// <returns>int</returns>
    public int GetAmountOfNeutralsWithinRange(Vector3 position, float range)
    {
        float minDistance = range * range;
        float distance = 0;
        int amount = 0;

        for (int i = 0; i < neutralEntityList.Count; i++)
        {
            distance = (position - hostileEntityList[i].Position).sqrMagnitude;
            if (distance < minDistance)
            {
                amount++;
            }
        }
        return amount;
    }
    /// <summary>
    /// returns amount of NNC_IFriendlyEntity within range
    /// </summary>
    /// <param name="position">start position</param>
    /// <param name="range">detection range</param>
    /// <param name="targetType">what type of NeutralEntity should be counted</param>
    /// <returns>int</returns>
    public int GetAmountOfNeutralsOfTypeWithinRange(Vector3 position, float range, Type targetType)
    {
        float minDistance = range * range;
        int amount = 0;

        foreach (var entity in neutralEntityList)
        {
            if (entity == null || !targetType.IsAssignableFrom(entity.GetType()))
                continue;

            float distance = (position - entity.Position).sqrMagnitude;
            if (distance < minDistance)
            {
                amount++;
            }
        }
        return amount;
    }
    #endregion

    #region HostileEntities

    private List<NNC_IHostileEntity> hostileEntityList = new();
    /// <summary>
    /// Adds a NNC_IHostileEntity to its list
    /// </summary>
    /// <param name="toBeAdded"></param>
    public void AddToHostileList(NNC_IHostileEntity toBeAdded)
    {
        if(!hostileEntityList.Contains(toBeAdded))
            hostileEntityList.Add(toBeAdded);
    }
    /// <summary>
    /// Removes a NNC_IHostileEntity to its list
    /// </summary>
    /// <param name="toBeAdded"></param>
    public void RemoveFromHostileList(NNC_IHostileEntity toBeRemoved)
    {
        if(hostileEntityList.Contains(toBeRemoved))
            hostileEntityList.Remove(toBeRemoved);
    }
    /// <summary>
    /// returns the distance to the closest NNC_IInteractableObject within range
    /// </summary>
    /// <param name="position">start position</param>
    /// <param name="range">detection range</param>
    /// <returns>float</returns>
    public float GetDistanceToClosestHostileObjectWithinRange(Vector3 position, float range)
    {
        float minDistance = range * range;
        NNC_IHostileEntity closestEnemy = null;
        float distance = 0;

        for (int i = 0; i < hostileEntityList.Count; i++)
        {
            distance = (position - hostileEntityList[i].Position).sqrMagnitude;
            if (distance < minDistance)
            {
                closestEnemy = hostileEntityList[i];
                minDistance = distance;
            }
        }
        return minDistance;
    }
    /// <summary>
    /// returns the distance to the closest NNC_IHostileEntity within range
    /// </summary>
    /// <param name="position">start position</param>
    /// <param name="range">detection range</param>
    /// <param name="targetType">what type of HostileEntity should be counted</param>
    /// <returns>float</returns>
    public float GetDistanceToClosestHostileObjectOfTypeWithinRange(Vector3 position, float range, Type targetType)
    {
        float minDistance = range * range;
        NNC_IHostileEntity closestEnemy = null;

        foreach (var entity in hostileEntityList)
        {
            if (entity == null || !targetType.IsAssignableFrom(entity.GetType()))
                continue;

            float distance = (position - entity.Position).sqrMagnitude;
            if (distance < minDistance)
            {
                closestEnemy = entity;
                minDistance = distance;
            }
        }

        return minDistance;
    }
    /// <summary>
    /// returns the closest NNC_IHostileEntity within range
    /// </summary>
    /// <param name="position">start position</param>
    /// <param name="range">detection range</param>
    /// <returns>NNC_IHostileEntity</returns>
    public NNC_IHostileEntity GetClosestHostileObjectWithinRange(Vector3 position, float range)
    {
        float minDistance = range * range;
        NNC_IHostileEntity closestEnemy = null;
        float distance = 0;

        for (int i = 0; i < hostileEntityList.Count; i++)
        {
            distance = (position - hostileEntityList[i].Position).sqrMagnitude;
            if (distance < minDistance)
            {
                closestEnemy = hostileEntityList[i];
                minDistance = distance;
            }
        }
        return closestEnemy;
    }
    /// <summary>
    /// returns the closest NNC_IHostileEntity within range
    /// </summary>
    /// <param name="position">start position</param>
    /// <param name="range">detection range</param>
    /// <param name="targetType">what type of HostileEntity should be counted</param>
    /// <returns>NNC_IHostileEntity</returns>
    public NNC_IHostileEntity GetClosestHostileObjectOfTypeWithinRange(Vector3 position, float range, Type targetType)
    {
        float minDistance = range * range;
        NNC_IHostileEntity closestEnemy = null;

        foreach (var entity in hostileEntityList)
        {
            if (entity == null || !targetType.IsAssignableFrom(entity.GetType()))
                continue;

            float distance = (position - entity.Position).sqrMagnitude;
            if (distance < minDistance)
            {
                closestEnemy = entity;
                minDistance = distance;
            }
        }
        return closestEnemy;
    }
    /// <summary>
    /// returns amount of NNC_IHostileEntity within range
    /// </summary>
    /// <param name="position">start position</param>
    /// <param name="range">detection range</param>
    /// <returns>int</returns>
    public int GetAmountOfHostilesWithinRange(Vector3 position, float range)
    {
        float minDistance = range * range;
        float distance = 0;
        int amount = 0; 

        for (int i = 0; i < hostileEntityList.Count; i++)
        {
            distance = (position - hostileEntityList[i].Position).sqrMagnitude;
            if (distance < minDistance)
            {
                amount++;
            }
        }
        return amount;
    }
    /// <summary>
    /// returns amount of NNC_IHostileEntity within range
    /// </summary>
    /// <param name="position">start position</param>
    /// <param name="range">detection range</param>
    /// <param name="targetType">what type of HostileEntity should be counted</param>
    /// <returns>int</returns>
    public int GetAmountOfHostilesOfTypeWithinRange(Vector3 position, float range, Type targetType)
    {
        float minDistance = range * range;
        int amount = 0;

        foreach (var entity in hostileEntityList)
        {
            if (entity == null || !targetType.IsAssignableFrom(entity.GetType()))
                continue;

            float distance = (position - entity.Position).sqrMagnitude;
            if (distance < minDistance)
            {
                amount++;
            }
        }
        return amount;
    }

    #endregion
    #endregion

    #region InteractableObjects

    private List<NNC_IInteractableObject> interactableObjectsList = new();
    /// <summary>
    /// Adds a NNC_IInteractableObject to its list
    /// </summary>
    /// <param name="toBeAdded"></param>
    public void AddToInteractableObjectsList(NNC_IInteractableObject toBeAdded)
    {
        if (!interactableObjectsList.Contains(toBeAdded))
            interactableObjectsList.Add(toBeAdded);
    }
    /// <summary>
    /// Removes a NNC_IInteractableObject to its list
    /// </summary>
    /// <param name="toBeAdded"></param>
    public void RemoveFromInteractableObjectsList(NNC_IInteractableObject toBeRemoved)
    {
        if (interactableObjectsList.Contains(toBeRemoved))
            interactableObjectsList.Remove(toBeRemoved);
    }
    /// <summary>
    /// returns the closest NNC_IInteractableObject within range
    /// </summary>
    /// <param name="position">start position</param>
    /// <param name="range">detection range</param>
    /// <returns>NNC_IInteractableObject</returns>
    public NNC_IInteractableObject GetClosestInteractableObjectWithinRange(Vector3 position, float range)
    {
        float minDistance = range * range;
        NNC_IInteractableObject closestObject = null;
        float distance = 0;

        for (int i = 0; i < interactableObjectsList.Count; i++)
        {
            distance = (position - interactableObjectsList[i].Position).sqrMagnitude;
            if (distance < minDistance)
            {
                closestObject = interactableObjectsList[i];
                minDistance = distance;
            }
        }
        return closestObject;
    }
    /// <summary>
    /// returns the closest NNC_IInteractableObject within range
    /// </summary>
    /// <param name="position">start position</param>
    /// <param name="range">detection range</param>
    /// <param name="targetType">what type of InteractableObject should be counted</param>
    /// <returns>NNC_IInteractableObject</returns>
    public NNC_IInteractableObject GetClosestInteractableObjectOfTypeWithinRange(Vector3 position, float range, Type targetType)
    {
        float minDistance = range * range;
        NNC_IInteractableObject closestObject = null;

        foreach (var entity in interactableObjectsList)
        {
            if (entity == null || !targetType.IsAssignableFrom(entity.GetType()))
                continue;

            float distance = (position - entity.Position).sqrMagnitude;
            if (distance < minDistance)
            {
                closestObject = entity;
                minDistance = distance;
            }
        }
        return closestObject;
    }
    /// <summary>
    /// returns the distance to the closest NNC_IInteractableObject within range
    /// </summary>
    /// <param name="position">start position</param>
    /// <param name="range">detection range</param>
    /// <returns>float</returns>
    public float GetDistanceToClosestInteractableObjectWithinRange(Vector3 position, float range)
    {
        float minDistance = range * range;
        NNC_IInteractableObject closestObject = null;
        float distance = 0;

        for (int i = 0; i < interactableObjectsList.Count; i++)
        {
            distance = (position - interactableObjectsList[i].Position).sqrMagnitude;
            if (distance < minDistance)
            {
                closestObject = interactableObjectsList[i];
                minDistance = distance;
            }
        }
        return minDistance;
    }
    /// <summary>
    /// returns the distance to the closest NNC_IInteractableObject within range
    /// </summary>
    /// <param name="position">start position</param>
    /// <param name="range">detection range</param>
    /// <param name="targetType">what type of InteractableObject should be counted</param>
    /// <returns>float</returns>
    public float GetDistanceToClosestInteractableObjectOfTypeWithinRange(Vector3 position, float range, Type targetType)
    {
        float minDistance = range * range;
        NNC_IInteractableObject closestObject = null;

        foreach (var entity in interactableObjectsList)
        {
            if (entity == null || !targetType.IsAssignableFrom(entity.GetType()))
                continue;

            float distance = (position - entity.Position).sqrMagnitude;
            if (distance < minDistance)
            {
                closestObject = entity;
                minDistance = distance;
            }
        }
        return minDistance;
    }
    /// <summary>
    /// returns amount of NNC_IInteractableObjects within range
    /// </summary>
    /// <param name="position">start position</param>
    /// <param name="range">detection range</param>
    /// <returns>int</returns>
    public int GetAmountOfInteractableObjectsWithinRange(Vector3 position, float range)
    {
        float minDistance = range * range;
        float distance = 0;
        int amount = 0;

        for (int i = 0; i < interactableObjectsList.Count; i++)
        {
            distance = (position - interactableObjectsList[i].Position).sqrMagnitude;
            if (distance < minDistance)
            {
                amount++;
            }
        }
        return amount;
    }
    /// <summary>
    /// returns amount of NNC_IInteractableObjects within range
    /// </summary>
    /// <param name="position">start position</param>
    /// <param name="range">detection range</param>
    /// <param name="targetType">what type of InteractableObject should be counted</param>
    /// <returns>int</returns>
    public int GetAmountOfInteractableObjectsOfTypeWithinRange(Vector3 position, float range, Type targetType)
    {
        float minDistance = range * range;
        int amount = 0;

        foreach (var entity in interactableObjectsList)
        {
            if (entity == null || !targetType.IsAssignableFrom(entity.GetType()))
                continue;

            float distance = (position - entity.Position).sqrMagnitude;
            if (distance < minDistance)
            {
                amount++;
            }
        }
        return amount;
    }
    #endregion

    #region SaveSystem
    string basePath;
    string folder;
    
    /// <summary>
    /// Gets the persisitant Path and makes sure the folders exist
    /// </summary>
    public void SetSavePaths()
    {
        basePath = Application.persistentDataPath;
        folder = Path.Combine(basePath, "NeuralNets");
        Directory.CreateDirectory(folder);        
    }
    /// <summary>
    /// returns the path of where the neural networks are saved
    /// </summary>
    /// <returns></returns>
    public string GetFolderPath()
    {
        return folder;
    }

    /// <summary>
    /// Saves all the neural networks as jsons
    /// </summary>
    /// <param name="saveName">the name of the save/folder where its saved</param>
    public void SaveAllNeuralNetworks(string saveName)
    {
        string pathType = Path.Combine(folder, saveName);
        Directory.CreateDirectory(pathType);

        foreach (NNC_Companion companion in companionList)
        {
            string path = Path.Combine(pathType, companion.CompanionName);
            Directory.CreateDirectory(path);

            companion.SaveAllNeuralNetworks(path);
        }
    }
    /// <summary>
    /// Loads all neural networks from the json files
    /// </summary>
    /// <param name="saveName">the name of the save/folder where its saved</param>
    public void LoadAllNeuralNetworks(string saveName)
    {
        foreach (NNC_Companion companion in companionList)
        {
            string path = Path.Combine(folder, saveName, companion.CompanionName);
            companion.LoadAllNeuralNetworks(path);
        }
    }


    #endregion

    
}
