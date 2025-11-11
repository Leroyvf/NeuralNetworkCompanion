using UnityEditor;
using UnityEngine;
using System.Linq;

[CustomEditor(typeof(MonoBehaviour), true)]
public class NNC_InterfaceInspectorReminder : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        MonoBehaviour mb = (MonoBehaviour)target;
        var type = mb.GetType();

        // Does this component implement an Interface?
        bool isIHostileEntity = typeof(NNC_IHostileEntity).IsAssignableFrom(type);
        bool isINeutralEntity = typeof(NNC_INeutralEntity).IsAssignableFrom(type);
        bool isIFriendlyEntity = typeof(NNC_IFriendlyEntity).IsAssignableFrom(type);
        bool isIInteractableObject = typeof(NNC_IInteractableObject).IsAssignableFrom(type);

        // Does it have the RegisteredWithNNCManager attribute?
        bool hasAttribute = type.GetCustomAttributes(typeof(RegisteredWithNNCManager), true).Any();

        if (isIHostileEntity && !hasAttribute)
        {
            EditorGUILayout.HelpBox(
                "This component implements NNC_IHostileEntity but doesn't have the [RegisteredWithNNCManager] attribute.\n\n" +
                "Did you remember to call NNC_Manager.AddToHostileList(this) when the object is instantiated and NNC_Manager.RemoveFromHostileList(this) when it is removed?",
                MessageType.Warning
            );
        } 
        else if (isINeutralEntity && !hasAttribute)
        {
            EditorGUILayout.HelpBox(
                "This component implements NNC_INeutralEntity but doesn't have the [RegisteredWithNNCManager] attribute.\n\n" +
                "Did you remember to call NNC_Manager.AddToNeutralList(this) when the object is instantiated and NNC_Manager.RemoveFromNeutralList(this) when it is removed?",
                MessageType.Warning
            );
        }
        else if (isIFriendlyEntity && !hasAttribute)
        {
            EditorGUILayout.HelpBox(
                "This component implements NNC_IFriendlyEntity but doesn't have the [RegisteredWithNNCManager] attribute.\n\n" +
                "Did you remember to call NNC_Manager.AddToFriendlyList(this) when the object is instantiated and NNC_Manager.RemoveFromFriendlyList(this) when it is removed?",
                MessageType.Warning
            );
        }
        else if (isIInteractableObject && !hasAttribute)
        {
            EditorGUILayout.HelpBox(
                "This component implements NNC_IInteractableObject but doesn't have the [RegisteredWithNNCManager] attribute.\n\n" +
                "Did you remember to call NNC_Manager.AddToInteractableObjectsList(this) when the object is instantiated and NNC_Manager.RemoveFromInteractableObjectsList(this) when it is removed?",
                MessageType.Warning
            );
        }
    }
}
