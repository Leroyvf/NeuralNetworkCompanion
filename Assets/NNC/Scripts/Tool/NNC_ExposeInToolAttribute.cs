using UnityEngine;

public enum ExposeFieldType
{
    Auto,           // Let the drawer decide based on type (int, float, etc.)
    EnemyTypeDropdown, // NNC_IHostileEntity
    NeutralTypeDropdown, //NNC_INeutralEntity
    FriendlyTypeDropdown, //NNC:IFriendlyEntity
    InteractableObjectDropdown,
    NeuralStateSensors,
    NeuralStateActions,
    ScriptableObject,
    NNOutputtype,
    OutputSO,
    NNConfig,
    CompanionOrPlayer,
}

public class NNC_ExposeInToolAttribute : PropertyAttribute
{
    public string Label;
    public ExposeFieldType FieldType;
    public int Order;

    public NNC_ExposeInToolAttribute(string label = null, ExposeFieldType fieldType = ExposeFieldType.Auto, int order = 0)
    {
        Label = label;
        FieldType = fieldType;
        Order = order;
    }
    
}
