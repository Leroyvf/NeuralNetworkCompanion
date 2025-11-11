using System.Collections.Generic;
using UnityEngine;

public class NNC_TrainingData : ScriptableObject
{
    public string SceneName;

    [NNC_ExposeInTool(fieldType:ExposeFieldType.ScriptableObject)]
    public NNC_MemorySO companionNN;
    [NNC_ExposeInTool(fieldType: ExposeFieldType.ScriptableObject)]
    public NNC_MemorySO movementNN;
    [NNC_ExposeInTool(fieldType: ExposeFieldType.ScriptableObject)]
    public List<NNC_MemorySO> neuralStates;

    
}
