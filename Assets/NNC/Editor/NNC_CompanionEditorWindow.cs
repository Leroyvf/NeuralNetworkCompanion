using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using Unity.VisualScripting;
using System;
using System.Reflection;
using System.Linq;
using System.IO;
using System.Collections;
using UnityEditor.SceneManagement;


public class NNC_CompanionEditorWindow : EditorWindow
{
    private enum Tab { Capabilities, NeuralNetwork, Behaviour, }
    private Tab currentTab;
    private enum SubTab { Sensors, States, Movement, Actions, }
    private SubTab currentSubTab;

    private List<NNC_CompanionSensor> sensors = new List<NNC_CompanionSensor>();
    private int selectedSensorTypeIndex = 0;
    private Type[] sensorTypes;

    private List<NNC_CompanionState> states = new List<NNC_CompanionState>();
    private int selectedStateTypeIndex = 0;
    private Type[] stateTypes;

    private List<NNC_MovementState> movements = new List<NNC_MovementState>();
    private int selectedMovementTypeIndex = 0;
    private Type[] movementTypes;

    private List<NNC_CompanionAction> actions = new List<NNC_CompanionAction>();
    private int selectedActionTypeIndex = 0;
    private Type[] actionTypes;

    private List<NNC_NeuralNetworkConfig> nnConfigs = new List<NNC_NeuralNetworkConfig>();
    private Type[] configTypes;

    private List<NNC_TrainingData> trainingMemories = new List<NNC_TrainingData>();
    Dictionary<string, List<NNC_TrainingData>> GroupMemoriesByScene(List<NNC_TrainingData> allMemories)
    {
        return allMemories
            .Where(m => !string.IsNullOrEmpty(m.SceneName))
            .GroupBy(m => m.SceneName)
            .ToDictionary(g => g.Key, g => g.ToList());
    }

    private Vector2 scrollPos;

    [MenuItem("Tools/NNC Companion")]
    public static void ShowWindow()
    {
        GetWindow<NNC_CompanionEditorWindow>("NNC Companion");
    }

    private void OnEnable()
    {
        sensorTypes = GetAllSubclasses<NNC_CompanionSensor>();
        stateTypes = GetAllSubclasses<NNC_CompanionState>();
        movementTypes = GetAllSubclasses <NNC_MovementState>();
        actionTypes = GetAllSubclasses<NNC_CompanionAction>();
        configTypes = GetAllSubclasses<NNC_NeuralNetworkConfig>();
        LoadAssets();
        sceneGuids = AssetDatabase.FindAssets("t:Scene", new[] { memorySceneFolder });
    }

    private void OnGUI()
    {
        GUILayout.Space(10);
        currentTab = (Tab)GUILayout.Toolbar((int)currentTab, new string[] { "Capabilities", "NeuralNetwork", "Behaviour" });
        
        
        scrollPos = EditorGUILayout.BeginScrollView(scrollPos);

        switch (currentTab)
        {
            case Tab.Capabilities:
                currentSubTab = (SubTab)GUILayout.Toolbar((int)currentSubTab, new string[] { "Sensors", "States", "Movement", "Actions" });
                switch (currentSubTab)
                {
                    case SubTab.Sensors:
                        DrawSensorsTab();
                        break;
                    case SubTab.States:
                        DrawStatesTab();
                        break;
                    case SubTab.Movement:
                        DrawMovementTab();
                        break;
                    case SubTab.Actions:
                        DrawActionsTab();
                        break;
                }
                break;
            case Tab.NeuralNetwork:
                DrawNeuralNetworkTab();
                break;
            case Tab.Behaviour:
                DrawBehaviourTab();
                break;
        }

        EditorGUILayout.EndScrollView();
    }

    private Type[] GetAllSubclasses<T>()
    {
        return Assembly.GetAssembly(typeof(T))
            .GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && t.IsSubclassOf(typeof(T)))
            .ToArray();
    }
    private static List<Type> cachedHostileTypes;

    private List<Type> GetAllHostileEntityTypes()
    {
        if (cachedHostileTypes == null)
        {
            cachedHostileTypes = TypeCache.GetTypesDerivedFrom<NNC_IHostileEntity>()
                .Where(t => !t.IsAbstract && t.IsClass)
                .ToList();
        }

        return cachedHostileTypes;
    }
    private static List<Type> cachedNeutralTypes;

    private List<Type> GetAllNeutralEntityTypes()
    {
        if (cachedNeutralTypes == null)
        {
            cachedNeutralTypes = TypeCache.GetTypesDerivedFrom<NNC_INeutralEntity>()
                .Where(t => !t.IsAbstract && t.IsClass)
                .ToList();
        }

        return cachedNeutralTypes;
    }
    private static List<Type> cachedFriendlyTypes;

    private List<Type> GetAllFriendlyEntityTypes()
    {
        if (cachedFriendlyTypes == null)
        {
            cachedFriendlyTypes = TypeCache.GetTypesDerivedFrom<NNC_IFriendlyEntity>()
                .Where(t => !t.IsAbstract && t.IsClass)
                .ToList();
        }

        return cachedFriendlyTypes;
    }
    private static List<Type> cachedInteractableObjectTypes;

    private List<Type> GetAllInteractableObjectTypes()
    {
        if (cachedInteractableObjectTypes == null)
        {
            cachedInteractableObjectTypes = TypeCache.GetTypesDerivedFrom<NNC_IInteractableObject>()
                .Where(t => !t.IsAbstract && t.IsClass)
                .ToList();
        }

        return cachedInteractableObjectTypes;
    }
    

    #region Tabs


    private void DrawSensorsTab()
    {
        if (sensorTypes == null)
            sensorTypes = GetAllSubclasses<NNC_CompanionSensor>();

        GUILayout.Label("Sensors", EditorStyles.boldLabel);

        // Show current sensors
        for (int i = 0; i < sensors.Count; i++)
        {
            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.LabelField("Type", sensors[i].GetType().Name);

            DrawExposedFields(sensors[i]);


            bool shouldDelete = false;

            if (GUILayout.Button("Delete Sensor"))
            {
                shouldDelete = true;
            }
            EditorGUILayout.EndVertical();

            if (shouldDelete)
            {
                string path = AssetDatabase.GetAssetPath(sensors[i]);
                AssetDatabase.DeleteAsset(path);
                sensors.RemoveAt(i);
                GUIUtility.ExitGUI(); // stops further GUI execution to avoid repaint issues
            }
            DrawSeparator(2);
        }
        EditorGUILayout.Space(10);

        // Create new sensor
        if (sensorTypes.Length > 0)
        {
            string[] options = sensorTypes.Select(t => t.Name).ToArray();
            selectedSensorTypeIndex = EditorGUILayout.Popup("Sensor Type", selectedSensorTypeIndex, options);

            if (GUILayout.Button("Add Sensor"))
            {
                Type chosenType = sensorTypes[selectedSensorTypeIndex];
                CreateNewAsset(chosenType, sensors, "Sensors");
            }
        }
        else
        {
            EditorGUILayout.HelpBox("No subclasses of CompanionSensor found.", MessageType.Warning);
        }
    }

    

    private void DrawStatesTab()
    {
        if (stateTypes == null)
            stateTypes = GetAllSubclasses<NNC_CompanionState>();

        GUILayout.Label("States", EditorStyles.boldLabel);


        // Show current states
        for (int i = 0; i < states.Count; i++)
        {
            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.LabelField("Type", states[i].GetType().Name);

            DrawExposedFields(states[i]);
            EditorGUILayout.Space(10);

            bool shouldDelete = false;

            if (GUILayout.Button("Delete State"))
            {
                shouldDelete = true;
            }
            EditorGUILayout.EndVertical();

            if (shouldDelete)
            {
                string path = AssetDatabase.GetAssetPath(states[i]);
                AssetDatabase.DeleteAsset(path);
                states.RemoveAt(i);
                GUIUtility.ExitGUI(); // stops further GUI execution to avoid repaint issues
            }
            DrawSeparator(2);
        }

        EditorGUILayout.Space(10);

        // Create new state
        if (stateTypes.Length > 0)
        {
            string[] options = stateTypes.Select(t => t.Name).ToArray();
            selectedStateTypeIndex = EditorGUILayout.Popup("State Type", selectedStateTypeIndex, options);

            if (GUILayout.Button("Add State"))
            {
                Type chosenType = stateTypes[selectedStateTypeIndex];
                CreateNewAsset(chosenType, states, "States");
            }
        }
        else
        {
            EditorGUILayout.HelpBox("No subclasses of CompanionState found.", MessageType.Warning);
        }
    }

    private void DrawMovementTab()
    {
        if (movementTypes == null)
            movementTypes = GetAllSubclasses<NNC_MovementState>();

        GUILayout.Label("Movement", EditorStyles.boldLabel);

        // Show current movements
        for (int i = 0; i < movements.Count; i++)
        {
            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.LabelField("Type", movements[i].GetType().Name);

            DrawExposedFields(movements[i]);

            bool shouldDelete = false;

            if (GUILayout.Button("Delete Movement"))
            {
                shouldDelete = true;
            }
            EditorGUILayout.EndVertical();

            if (shouldDelete)
            {
                string path = AssetDatabase.GetAssetPath(movements[i]);
                AssetDatabase.DeleteAsset(path);
                movements.RemoveAt(i);
                GUIUtility.ExitGUI(); // stops further GUI execution to avoid repaint issues
            }
            DrawSeparator(2);
        }

        EditorGUILayout.Space(10);

        // Create new movement
        if (movementTypes.Length > 0)
        {
            string[] options = movementTypes.Select(t => t.Name).ToArray();
            selectedMovementTypeIndex = EditorGUILayout.Popup("Movement Type", selectedMovementTypeIndex, options);

            if (GUILayout.Button("Add Movement"))
            {
                Type chosenType = movementTypes[selectedMovementTypeIndex];
                CreateNewAsset(chosenType, movements, "Movements");
            }
        }
        else
        {
            EditorGUILayout.HelpBox("No subclasses of MovementState found.", MessageType.Warning);
        }
    }
    private void DrawActionsTab()
    {
        if (actionTypes == null)
            actionTypes = GetAllSubclasses<NNC_CompanionAction>();

        GUILayout.Label("Actions", EditorStyles.boldLabel);

        // Show current action
        for (int i = 0; i < actions.Count; i++)
        {
            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.LabelField("Type", actions[i].GetType().Name);

            DrawExposedFields(actions[i]);

            bool shouldDelete = false;

            if (GUILayout.Button("Delete Action"))
            {
                shouldDelete = true;
            }
            EditorGUILayout.EndVertical();

            if (shouldDelete)
            {
                string path = AssetDatabase.GetAssetPath(actions[i]);
                AssetDatabase.DeleteAsset(path);
                actions.RemoveAt(i);
                GUIUtility.ExitGUI(); // stops further GUI execution to avoid repaint issues
            }
            
            DrawSeparator(2);
            
        }

        EditorGUILayout.Space(10);

        // Create new action
        if (actionTypes.Length > 0)
        {
            string[] options = actionTypes.Select(t => t.Name).ToArray();
            selectedActionTypeIndex = EditorGUILayout.Popup("Action Type", selectedActionTypeIndex, options);

            if (GUILayout.Button("Add Action"))
            {
                Type chosenType = actionTypes[selectedActionTypeIndex];
                CreateNewAsset(chosenType, actions, "Actions");
            }
        }
        else
        {
            EditorGUILayout.HelpBox("No subclasses of CompanionAction found.", MessageType.Warning);
        }
    }
    private void DrawNeuralNetworkTab()
    {
        if (configTypes == null)
            configTypes = GetAllSubclasses<NNC_NeuralNetworkConfig>();

        GUILayout.Label("Neural Network Configs", EditorStyles.boldLabel);


        // Show current states
        for (int i = 0; i < nnConfigs.Count; i++)
        {
            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.LabelField("Type", nnConfigs[i].GetType().Name);

            DrawExposedFields(nnConfigs[i]);
            EditorGUILayout.Space(10);

            bool shouldDelete = false;

            if (GUILayout.Button("Delete Config"))
            {
                shouldDelete = true;
            }
            EditorGUILayout.EndVertical();

            if (shouldDelete)
            {
                string path = AssetDatabase.GetAssetPath(nnConfigs[i]);
                AssetDatabase.DeleteAsset(path);
                nnConfigs.RemoveAt(i);
                GUIUtility.ExitGUI(); // stops further GUI execution to avoid repaint issues
            }
            DrawSeparator(2);
        }

        EditorGUILayout.Space(10);

        // Create new state 
        if (GUILayout.Button("Add Config"))
        {
            Type chosenTyp = typeof(NNC_NeuralNetworkConfig);
            CreateNewAsset(chosenTyp, nnConfigs, "NNConfig");
        }
  
    }
    private string memorySceneFolder = "Assets/NNC/TrainingScenes/";
    private string[] sceneGuids;
    private Dictionary<string, bool> foldouts = new(); // Foldout states
    private Dictionary<NNC_TrainingData, bool> trainingDataFoldouts = new();
    private Dictionary<NNC_MemorySO, bool> memoryFoldouts = new();
    private void DrawBehaviourTab()
    {
        foreach (string guid in sceneGuids)
        {
            string scenePath = AssetDatabase.GUIDToAssetPath(guid);
            string sceneName = Path.GetFileNameWithoutExtension(scenePath);

            

            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.LabelField("Training Scene:", sceneName, EditorStyles.boldLabel);

            SceneAsset scene = AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath);
            Texture2D preview = AssetPreview.GetAssetPreview(scene);
            if (preview != null)
            {
                GUILayout.Label(preview);
            }

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Open Scene"))
            {
                if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                {                   
                    EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
                }
            }

            if (GUILayout.Button("Create Training Data"))
            {
                if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                {
                    string currentScenePath = EditorSceneManager.GetActiveScene().path;
                    NNC_TrainingData createdMemory = CreateTrainingDataFromScene(sceneName); 
                    trainingMemories.Add(createdMemory);


                    MemoryOperationContext.OperationType = MemoryOperationType.Update;
                    MemoryOperationContext.OriginalSceneName = currentScenePath;
                    MemoryOperationContext.TargetSceneName = scenePath;
                    MemoryOperationContext.TargetMemory = createdMemory;

                    SessionState.SetInt("NNC_OperationType", (int)MemoryOperationType.Update);
                    SessionState.SetString("NNC_TargetSceneName", currentScenePath);
                    SessionState.SetString("NNC_OriginalSceneName", scenePath);
                    SessionState.SetString("NNC_TargetMemoryGUID", AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(createdMemory)));
                    SessionState.SetBool("ToolSceneSwap", true);

                    EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
                    EditorApplication.isPlaying = true;
                }
            }
            EditorGUILayout.EndHorizontal();

            var grouped = GroupMemoriesByScene(trainingMemories);

            if (grouped.TryGetValue(sceneName, out var sceneTrainingData))
            {
                if (!foldouts.ContainsKey(sceneName))
                    foldouts[sceneName] = true;


                EditorGUI.indentLevel++;
                foreach (var trainingData in sceneTrainingData)
                {
                    if (!trainingDataFoldouts.ContainsKey(trainingData))
                        trainingDataFoldouts[trainingData] = false;

                    trainingDataFoldouts[trainingData] = EditorGUILayout.Foldout(trainingDataFoldouts[trainingData], trainingData.name, true);

                    if (trainingDataFoldouts[trainingData])
                    {
                        EditorGUILayout.BeginVertical("box");

                        SerializedObject serializedMemory = new SerializedObject(trainingData);
                        serializedMemory.Update();

                        SerializedProperty property = serializedMemory.GetIterator();
                        property.NextVisible(true); // Skip script reference

                        while (property.NextVisible(false))
                        {
                            // Check if the property is a ScriptableObject reference
                            if (property.propertyType == SerializedPropertyType.ObjectReference && property.objectReferenceValue is NNC_MemorySO nestedSO)
                            {
                                string key = property.propertyPath;

                                // Initialize foldout state if it doesn't exist
                                if (!foldouts.ContainsKey(key))
                                    foldouts[key] = false;

                                foldouts[key] = EditorGUILayout.Foldout(foldouts[key], ObjectNames.NicifyVariableName(nestedSO.CorrespondingNeuralNetworkName), true);

                                if (foldouts[key])
                                {
                                    EditorGUILayout.BeginVertical("box");

                                    SerializedObject nestedSerialized = new SerializedObject(nestedSO);
                                    nestedSerialized.Update();

                                    SerializedProperty nestedProp = nestedSerialized.GetIterator();
                                    nestedProp.NextVisible(true); // Skip script reference

                                    while (nestedProp.NextVisible(false))
                                    {
                                        EditorGUILayout.PropertyField(nestedProp, true);
                                    }

                                    nestedSerialized.ApplyModifiedProperties();
                                    EditorGUILayout.EndVertical();
                                }
                            }
                            else if (property.isArray && property.propertyType == SerializedPropertyType.Generic)
                            {
                                for (int i = 0; i < property.arraySize; i++)
                                {
                                    SerializedProperty element = property.GetArrayElementAtIndex(i);
                                    NNC_MemorySO so = element.objectReferenceValue as NNC_MemorySO;

                                    if (so != null)
                                    {
                                        string key = property.propertyPath;

                                        // Initialize foldout state if it doesn't exist
                                        if (!memoryFoldouts.ContainsKey(so))
                                            memoryFoldouts[so] = false;

                                        memoryFoldouts[so] = EditorGUILayout.Foldout(memoryFoldouts[so], ObjectNames.NicifyVariableName(so.CorrespondingNeuralNetworkName), true);

                                        if (memoryFoldouts[so])
                                        {
                                            EditorGUILayout.BeginVertical("box");

                                            SerializedObject nestedSerialized = new SerializedObject(so);
                                            nestedSerialized.Update();

                                            SerializedProperty nestedProp = nestedSerialized.GetIterator();
                                            nestedProp.NextVisible(true); // Skip script reference

                                            while (nestedProp.NextVisible(false))
                                            {
                                                EditorGUILayout.PropertyField(nestedProp, true);
                                            }

                                            nestedSerialized.ApplyModifiedProperties();
                                            EditorGUILayout.EndVertical();
                                        }
                                    }

                                }
                            }
                            else
                            {
                                EditorGUILayout.PropertyField(property, true);
                            }
                        }


                        serializedMemory.ApplyModifiedProperties();

                        
                        GUILayout.Space(5);

                        //Get updated NN inputs from the scene
                        if (GUILayout.Button("Update From Scene"))
                        {
                            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                            {
                                string originalScene = EditorSceneManager.GetActiveScene().path;
                                string memorySceneName = trainingData.SceneName; // ? your memory SO must store its scene name

                                string matchingScenePath = AssetDatabase.FindAssets(memorySceneName)
                                    .Select(AssetDatabase.GUIDToAssetPath)
                                    .FirstOrDefault(p => Path.GetFileNameWithoutExtension(p) == memorySceneName && p.EndsWith(".unity"));

                                if (!string.IsNullOrEmpty(matchingScenePath))
                                {
                                    MemoryOperationContext.OperationType = MemoryOperationType.Update;
                                    MemoryOperationContext.OriginalSceneName = originalScene;
                                    MemoryOperationContext.TargetSceneName = matchingScenePath;
                                    MemoryOperationContext.TargetMemory = trainingData;

                                    SessionState.SetInt("NNC_OperationType", (int)MemoryOperationType.Update);
                                    SessionState.SetString("NNC_TargetSceneName", matchingScenePath);
                                    SessionState.SetString("NNC_OriginalSceneName", originalScene);
                                    SessionState.SetString("NNC_TargetMemoryGUID", AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(trainingData)));
                                    SessionState.SetBool("ToolSceneSwap", true);

                                    EditorSceneManager.OpenScene(matchingScenePath, OpenSceneMode.Single);
                                    EditorApplication.isPlaying = true;
                                }
                                else
                                {
                                    Debug.LogError($"Scene '{memorySceneName}' not found.");
                                }
                            }
                        }

                        EditorGUILayout.EndVertical();
                        GUILayout.Space(5);
                    }
                }
                EditorGUI.indentLevel--;

            }

            EditorGUILayout.EndVertical();
            GUILayout.Space(10);
        }
    }

    Dictionary<string, Type> cachedTypeLookup = new();

    Type GetTypeCached(string name)
    {
        if (!cachedTypeLookup.TryGetValue(name, out var type))
        {
            type = Type.GetType(name);
            cachedTypeLookup[name] = type;
        }
        return type;
    }

    private void DrawExposedFields<T>(T fieldObject) where T : UnityEngine.Object
    {
        if (fieldObject == null)
        {
            return;
        }
        var fields = fieldObject.GetType().GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
        NNOutputType thisOutputType = NNOutputType.NoneChosen;
        CompanionOrPlayer thisSensorType = CompanionOrPlayer.Companion;
        var exposableFields = fields
            .Select(f => new
            {
                Field = f,
                Attr = f.GetCustomAttribute<NNC_ExposeInToolAttribute>()
            })
            .Where(x => x.Attr != null)
            .OrderBy(x => x.Attr.Order)
            .ToList();

        foreach (var f in exposableFields)
        {
            var field = f.Field;
            var exposeAttr = f.Attr;



            string label = exposeAttr.Label ?? ObjectNames.NicifyVariableName(field.Name);
            object value = field.GetValue(fieldObject);

            EditorGUI.BeginChangeCheck();

            switch (exposeAttr.FieldType)
            {
                case ExposeFieldType.EnemyTypeDropdown:
                    var hostileTypes = GetAllHostileEntityTypes();

                    if (hostileTypes.Count == 0)
                    {
                        EditorGUILayout.HelpBox("No hostile entity types found.", MessageType.Warning);
                        break;
                    }

                    string[] typeNames = hostileTypes.Select(t => t.Name).ToArray();

                    string currentTypeName = value as string;
                    int selectedIndex = 0;

                    if (!string.IsNullOrEmpty(currentTypeName))
                    {
                        var currentType = GetTypeCached(currentTypeName);
                        selectedIndex = hostileTypes.IndexOf(currentType);
                        if (selectedIndex < 0) selectedIndex = 0;                        
                    }
                    else
                    {
                        value = hostileTypes[selectedIndex].AssemblyQualifiedName;
                        field.SetValue(fieldObject, value);
                        EditorUtility.SetDirty(fieldObject);
                    }

                    int newselectedIndex = EditorGUILayout.Popup(label, selectedIndex, typeNames);
                    value = hostileTypes[newselectedIndex].AssemblyQualifiedName;
                    break;

                case ExposeFieldType.NeutralTypeDropdown:
                    var neutralTypes = GetAllNeutralEntityTypes();
                    if (neutralTypes.Count == 0)
                    {
                        EditorGUILayout.HelpBox("No neutal entity types found.", MessageType.Warning);
                        break;
                    }
                    string[] neutralTypeNames = neutralTypes.Select(t => t.Name).ToArray();

                    string neutralCurrentTypeName = value as string;
                    int neutralSelectedIndex = 0;

                    if (!string.IsNullOrEmpty(neutralCurrentTypeName))
                    {
                        var currentType = GetTypeCached(neutralCurrentTypeName);
                        neutralSelectedIndex = neutralTypes.IndexOf(currentType);
                        if (neutralSelectedIndex < 0) neutralSelectedIndex = 0;                        
                    }
                    else
                    {
                        value = neutralTypes[neutralSelectedIndex].AssemblyQualifiedName;
                        field.SetValue(fieldObject, value);
                        EditorUtility.SetDirty(fieldObject);
                    }
                    int newNeutralSelectedIndex = EditorGUILayout.Popup(label, neutralSelectedIndex, neutralTypeNames);
                    value = neutralTypes[newNeutralSelectedIndex].AssemblyQualifiedName;
                    break;

                case ExposeFieldType.FriendlyTypeDropdown:
                    var friendlyTypes = GetAllFriendlyEntityTypes();
                    if (friendlyTypes.Count == 0)
                    {
                        EditorGUILayout.HelpBox("No friendly entity types found.", MessageType.Warning);
                        break;
                    }
                    string[] friendlyTypeNames = friendlyTypes.Select(t => t.Name).ToArray();

                    string friendlyCurrentTypeName = value as string;
                    int friendlySelectedIndex = 0;

                    if (!string.IsNullOrEmpty(friendlyCurrentTypeName))
                    {
                        var currentType = GetTypeCached(friendlyCurrentTypeName);
                        friendlySelectedIndex = friendlyTypes.IndexOf(currentType);
                        if (friendlySelectedIndex < 0) friendlySelectedIndex = 0;      
                    }
                    else
                    {
                        value = friendlyTypes[friendlySelectedIndex].AssemblyQualifiedName;
                        field.SetValue(fieldObject, value);
                        EditorUtility.SetDirty(fieldObject);
                    }

                    int newFriendlySelectedIndex = EditorGUILayout.Popup(label, friendlySelectedIndex, friendlyTypeNames);
                    value = friendlyTypes[newFriendlySelectedIndex].AssemblyQualifiedName;
                    break;

                case ExposeFieldType.InteractableObjectDropdown:
                    var objectTypes = GetAllInteractableObjectTypes();
                    if (objectTypes.Count == 0)
                    {
                        EditorGUILayout.HelpBox("No interactable object types found.", MessageType.Warning);
                        break;
                    }
                    string[] objectTypeNames = objectTypes.Select(t => t.Name).ToArray();

                    string currentObjectTypeName = value as string;
                    int selectedObjectIndex = 0;

                    if (!string.IsNullOrEmpty(currentObjectTypeName))
                    {
                        var currentType = GetTypeCached(currentObjectTypeName);
                        selectedObjectIndex = objectTypes.IndexOf(currentType);
                        if (selectedObjectIndex < 0) selectedObjectIndex = 0;
                    }
                    else
                    {
                        value = objectTypes[selectedObjectIndex].AssemblyQualifiedName;
                        field.SetValue(fieldObject, value);
                        EditorUtility.SetDirty(fieldObject);
                    }

                    int newObjectSelectedIndex = EditorGUILayout.Popup(label, selectedObjectIndex, objectTypeNames);
                    value = objectTypes[newObjectSelectedIndex].AssemblyQualifiedName;
                    break;

                case ExposeFieldType.NeuralStateSensors:
                    DrawScriptableObjectList("Sensors", value as List<NNC_CompanionSensor>, fieldObject);
                    break;
                case ExposeFieldType.NeuralStateActions:
                    DrawScriptableObjectList("Actions", value as List<NNC_CompanionAction>, fieldObject);
                    break;
                case ExposeFieldType.ScriptableObject:
                    if (value != null)
                        DrawExposedFields(value as NNC_MemorySO);
                    break;
                case ExposeFieldType.NNConfig:
                    EditorGUILayout.BeginHorizontal();
                    value = (NNC_NeuralNetworkConfig)EditorGUILayout.ObjectField(label, (NNC_NeuralNetworkConfig)value, typeof(NNC_NeuralNetworkConfig), false);

                    EditorGUILayout.EndHorizontal();
                    break;
                case ExposeFieldType.NNOutputtype:
                    if (value is NNOutputType selectedType)
                    value = (NNOutputType)EditorGUILayout.EnumPopup("NN Output type", selectedType);
                    thisOutputType = (NNOutputType)value;
                    break;
                case ExposeFieldType.CompanionOrPlayer:
                    if (value is CompanionOrPlayer sensorType)
                        value = (CompanionOrPlayer)EditorGUILayout.EnumPopup(label, sensorType);
                    thisSensorType = (CompanionOrPlayer)value;
                    break;
                case ExposeFieldType.OutputSO:
                    switch (thisOutputType)
                    {
                        case NNOutputType.State:
                            if (value is List<NNC_CompanionState>)
                                DrawScriptableObjectList("States", value as List<NNC_CompanionState>, fieldObject);
                            break;
                        case NNOutputType.Action:
                            if (value is List<NNC_CompanionAction>)
                                DrawScriptableObjectList("Actions", value as List<NNC_CompanionAction>, fieldObject);
                            break;
                        case NNOutputType.Movement:
                            if (value is List<NNC_MovementState>)
                                DrawScriptableObjectList("Movements", value as List<NNC_MovementState>, fieldObject);
                            break;
                    }
                    
                    break;
                case ExposeFieldType.Auto:
                default:
                    if (field.FieldType == typeof(int))
                        value = EditorGUILayout.IntField(label, (int)value);
                    else if (field.FieldType == typeof(float))
                        value = EditorGUILayout.FloatField(label, (float)value);
                    else if (field.FieldType == typeof(string) && field.Name != "Name")     //Name done later
                        value = EditorGUILayout.TextField(label, (string)value);
                    else if (field.FieldType == typeof(bool))
                        value = EditorGUILayout.Toggle(label, (bool)value);
                    else if (field.FieldType == typeof(Vector3))
                        value = EditorGUILayout.Vector3Field(label, (Vector3)value);
                    else if (field.FieldType == typeof(GameObject))
                        value = EditorGUILayout.ObjectField(label, (GameObject)value, typeof(GameObject), false);
                    else if (field.FieldType == typeof(List<Vector3>))
                    {
                        DrawVector3List(label, value as List<Vector3>);
                    }
                    else if (field.FieldType == typeof(List<int>))
                    {
                        DrawIntList(label, value as List<int>);
                    }
                    break;
            }

            if (EditorGUI.EndChangeCheck())
            {
                field.SetValue(fieldObject, value);
                EditorUtility.SetDirty(fieldObject);
            }

            //rename ScriptableObject if Name was changed
            string fieldControlName = $"NameField_1";

            if (field.Name == "Name" && value is string newName)
            {
                EditorGUI.BeginChangeCheck();
                GUI.SetNextControlName(fieldControlName);
                newName = EditorGUILayout.TextField("Name", newName);

                if (EditorGUI.EndChangeCheck())
                {
                    field.SetValue(fieldObject, newName);
                    EditorUtility.SetDirty(fieldObject);
                }


                if (Event.current.type == EventType.Repaint)
                {
                    if (GUI.GetNameOfFocusedControl() != fieldControlName && !string.IsNullOrWhiteSpace(newName))
                    {

                        string path = AssetDatabase.GetAssetPath(fieldObject);
                        string currentAssetName = Path.GetFileName(path);

                        string safeName = SanitizeAssetName(newName);
                        string desiredName = fieldObject.GetType().Name + "_" + newName;

                        if (newName != currentAssetName)
                        {
                            AssetDatabase.RenameAsset(path, desiredName);
                            AssetDatabase.SaveAssets();

                        }
                    }
                }
            }
            

        }
    }

    Type GetAllowedOutputType(NNOutputType type)
    {
        return type switch
        {
            NNOutputType.Action => typeof(NNC_CompanionAction),
            NNOutputType.State => typeof(NNC_CompanionState),
            NNOutputType.Movement => typeof(NNC_MovementState),
            _ => typeof(ScriptableObject)
        };
    }

    private static void DrawVector3List(string label, List<Vector3> list)
    {
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField(label, EditorStyles.boldLabel);

        if (GUILayout.Button("+", GUILayout.Width(45)))
        {
            list.Add(Vector3.zero); 
            GUIUtility.ExitGUI();
        }
        EditorGUILayout.EndHorizontal();
        for (int i = 0; i < list.Count; i++)
        {
            EditorGUILayout.BeginHorizontal();

            list[i] = EditorGUILayout.Vector3Field("", list[i]);



            if (GUILayout.Button("-", GUILayout.Width(20)))
            {
                list.RemoveAt(i);
                i--; // Adjust index
                GUIUtility.ExitGUI();
                continue;
            }


            EditorGUILayout.EndHorizontal();
        }
        EditorGUILayout.Space();

    }
    private static void DrawIntList(string label, List<int> list)
    {
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField(label, EditorStyles.boldLabel);

        if (GUILayout.Button("+", GUILayout.Width(45)))
        {
            list.Add(1);
            GUIUtility.ExitGUI();
        }
        EditorGUILayout.EndHorizontal();
        for (int i = 0; i < list.Count; i++)
        {
            EditorGUILayout.BeginHorizontal();

            list[i] = EditorGUILayout.IntField("NN Layer: "+ i, list[i]);



            if (GUILayout.Button("-", GUILayout.Width(20)))
            {
                list.RemoveAt(i);
                i--; // Adjust index
                GUIUtility.ExitGUI();
                continue;
            }


            EditorGUILayout.EndHorizontal();
        }
        EditorGUILayout.Space();

    }
    private static void DrawScriptableObjectList<T>(string label, List<T> list, UnityEngine.Object obj) where T : ScriptableObject
    {
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField(label, EditorStyles.boldLabel);
        if (list == null)
        {
            list = new List<T>();
        }
        if (GUILayout.Button("+", GUILayout.Width(45)))
        {
            list.Add(null); // create a default SO
            EditorUtility.SetDirty(obj);
            GUIUtility.ExitGUI();
        }
        EditorGUILayout.EndHorizontal();
        
        for (int i = 0; i < list.Count; i++)
        {
            EditorGUILayout.BeginHorizontal();

            list[i] = (T)EditorGUILayout.ObjectField(list[i], typeof(T), false);


            if (GUILayout.Button("-", GUILayout.Width(20)))
            {
                list.RemoveAt(i);
                i--; // Adjust index
                GUIUtility.ExitGUI();
                continue;
            }

            EditorGUILayout.EndHorizontal();
        }
        EditorGUILayout.Space();

    }

    private void DrawSeparator(float thickness = 1, float padding = 5)
    {
        GUILayout.Space(padding);
        Rect rect = EditorGUILayout.GetControlRect(false, thickness);
        rect.height = thickness;
        EditorGUI.DrawRect(rect, new Color(0.6f, 0.6f, 0.6f)); // Dark gray line
        GUILayout.Space(padding);
    }
    #endregion

    #region Assets
    private void LoadAssets()
    {
        sensors = new List<NNC_CompanionSensor>(LoadAllAssets<NNC_CompanionSensor>());
        states = new List<NNC_CompanionState>(LoadAllAssets<NNC_CompanionState>());
        movements = new List<NNC_MovementState>(LoadAllAssets<NNC_MovementState>());    
        actions = new List<NNC_CompanionAction>(LoadAllAssets<NNC_CompanionAction>());
        trainingMemories = new List<NNC_TrainingData>(LoadAllAssets<NNC_TrainingData>());
        nnConfigs = new List<NNC_NeuralNetworkConfig>(LoadAllAssets<NNC_NeuralNetworkConfig>());
    }
    
    private List<T> LoadAllAssets<T>() where T : ScriptableObject
    {
        string[] guids = AssetDatabase.FindAssets($"t:{typeof(T).Name}");
        List<T> assets = new List<T>();

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            T asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null) assets.Add(asset);
        }

        return assets;
    }

    private void CreateNewAsset<T>(Type concreteType, List<T> list, string subfolderName) where T : ScriptableObject
    {
        string folderPath = "Assets/NNC/ScriptableObjects";
        string targetFolder = Path.Combine(folderPath, subfolderName);

        // Create base and subfolders if they don't exist
        if (!AssetDatabase.IsValidFolder(folderPath))
            AssetDatabase.CreateFolder("Assets/NNC", "ScriptableObjects");

        if (!AssetDatabase.IsValidFolder(targetFolder))
            AssetDatabase.CreateFolder(folderPath, subfolderName);

        string uniquePath = AssetDatabase.GenerateUniqueAssetPath($"{targetFolder}/{concreteType.Name}.asset");

        var newAsset = ScriptableObject.CreateInstance(concreteType);
        AssetDatabase.CreateAsset(newAsset, uniquePath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        list.Add((T)newAsset);
    }

    private static string SanitizeAssetName(string name)
    {
        foreach (char c in Path.GetInvalidFileNameChars())
        {
            name = name.Replace(c.ToString(), "_");
        }
        return name.Trim();
    }

    
    
    public static NNC_TrainingData CreateTrainingDataFromScene(string sceneName)
    {
        

        var trainingData = ScriptableObject.CreateInstance<NNC_TrainingData>();
        NNC_MemorySO companionNN = ScriptableObject.CreateInstance<NNC_MemorySO>();
        NNC_MemorySO movementNN = ScriptableObject.CreateInstance<NNC_MemorySO>();

        trainingData.SceneName = sceneName;

        string savePath = $"Assets/NNC/ScriptableObjects/TrainingData";

        if (!Directory.Exists(savePath))
            Directory.CreateDirectory(savePath);

        string memorySavePath = $"Assets/NNC/ScriptableObjects/Memories";
        if (!Directory.Exists(memorySavePath))
            Directory.CreateDirectory(memorySavePath);

        string assetPath = AssetDatabase.GenerateUniqueAssetPath($"{savePath}/{SanitizeAssetName(sceneName)}_TrainingData.asset");
        AssetDatabase.CreateAsset(trainingData, assetPath);

        string compAssetPath = AssetDatabase.GenerateUniqueAssetPath($"{memorySavePath}/{SanitizeAssetName(sceneName)}_Memory_CompanionNN.asset");
        AssetDatabase.CreateAsset(companionNN, compAssetPath);

        string moveAssetPath = AssetDatabase.GenerateUniqueAssetPath($"{memorySavePath}/{SanitizeAssetName(sceneName)}_Memory_MovementNN.asset");
        AssetDatabase.CreateAsset(movementNN, moveAssetPath);

        trainingData.companionNN = companionNN;
        trainingData.movementNN = movementNN;

       

        EditorUtility.SetDirty(companionNN);
        EditorUtility.SetDirty(movementNN);
        EditorUtility.SetDirty(trainingData);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();        

        Debug.Log($"Memory created from {sceneName} and saved to {savePath}");

        return trainingData;
    }

    public static void UpdateTrainingDataFromScene(NNC_TrainingData trainingData)
    {
        
        // This assumes the neural network is available in the scene
        var Manager = GameObject.FindFirstObjectByType<NNC_Manager>();
        if (Manager == null)
        {
            Debug.LogWarning("NNC_Manager not found in the scene.");
            return;
        }

        if (trainingData.companionNN == null)
        {
            NNC_MemorySO companionNN = ScriptableObject.CreateInstance<NNC_MemorySO>();
            string memorySavePath = $"Assets/NNC/ScriptableObjects/Memories";
            if (!Directory.Exists(memorySavePath))
                Directory.CreateDirectory(memorySavePath);

            string compAssetPath = AssetDatabase.GenerateUniqueAssetPath($"{memorySavePath}/{SanitizeAssetName(trainingData.SceneName)}_Memory_CompanionNN.asset");
            AssetDatabase.CreateAsset(companionNN, compAssetPath);
            trainingData.companionNN = companionNN;
            EditorUtility.SetDirty(companionNN);
            
        }
        if (trainingData.movementNN == null)
        {
            NNC_MemorySO movementNN = ScriptableObject.CreateInstance<NNC_MemorySO>();
            string memorySavePath = $"Assets/NNC/ScriptableObjects/Memories";
            if (!Directory.Exists(memorySavePath))
                Directory.CreateDirectory(memorySavePath);

            string compAssetPath = AssetDatabase.GenerateUniqueAssetPath($"{memorySavePath}/{SanitizeAssetName(trainingData.SceneName)}_Memory_MovementNN.asset");
            AssetDatabase.CreateAsset(movementNN, compAssetPath);
            trainingData.movementNN = movementNN;
            EditorUtility.SetDirty(movementNN);
        }

        trainingData = Manager.UpdateCompanionTrainingData(trainingData);

        


        EditorUtility.SetDirty(trainingData);
        AssetDatabase.SaveAssets();
        Debug.Log($"TrainingData '{trainingData.name}' updated from scene.");


        
    }
    #endregion


}

[InitializeOnLoad]
public class NNC_SceneReadierListener
{
    static NNC_SceneReadierListener()
    {
        NNC_SceneReadier.OnSceneReady += OnSceneReady;
    }

    private static void OnSceneReady()
    {
        if (!SessionState.GetBool("ToolSceneSwap", false))
            return;

        // Read from SessionState
        var operationType = (MemoryOperationType)SessionState.GetInt("NNC_OperationType", 0);
        string targetScene = SessionState.GetString("NNC_TargetSceneName", "");
        string originalScene = SessionState.GetString("NNC_OriginalSceneName", "");
        string TDGuid = SessionState.GetString("NNC_TargetMemoryGUID", "");


        switch (operationType)
        {
            case MemoryOperationType.Create:
                var newTD = NNC_CompanionEditorWindow.CreateTrainingDataFromScene(targetScene);
                
                break;
            case MemoryOperationType.Update:
                var TDPath = AssetDatabase.GUIDToAssetPath(TDGuid);
                var trainingData = AssetDatabase.LoadAssetAtPath<NNC_TrainingData>(TDPath);
                if (trainingData != null)
                    NNC_CompanionEditorWindow.UpdateTrainingDataFromScene(trainingData);
                else
                    Debug.LogError("Failed to load memory asset from GUID.");
                break;
        }

        // Save the scene to return to once back in Edit mode
        SessionState.SetString("NNC_SceneToLoadAfterPlay", originalScene);

        // Reset session state
        SessionState.SetInt("NNC_OperationType", 0);
        SessionState.SetString("NNC_TargetSceneName", "");
        SessionState.SetString("NNC_OriginalSceneName", "");
        SessionState.SetString("NNC_TargetMemoryGUID", "");
        MemoryOperationContext.OperationType = MemoryOperationType.None;

        
       EditorApplication.delayCall += () =>
       {
            EditorApplication.isPlaying = false;
            
       };
    }
}

[InitializeOnLoad]
public static class NNC_PlayModeWatcher
{
    static NNC_PlayModeWatcher()
    {
        EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
    }

    private static void OnPlayModeStateChanged(PlayModeStateChange state)
    {
        if (!SessionState.GetBool("ToolSceneSwap", false))
            return;
        
        if (state == PlayModeStateChange.EnteredEditMode)
        {
            string sceneToLoad = SessionState.GetString("NNC_SceneToLoadAfterPlay", "");
            if (!string.IsNullOrEmpty(sceneToLoad))
            {
                EditorSceneManager.OpenScene(sceneToLoad, OpenSceneMode.Single);
                SessionState.SetString("NNC_SceneToLoadAfterPlay", "");
            }
            SessionState.SetBool("ToolSceneSwap", false);
        }
    }
}


public enum MemoryOperationType { None, Create, Update }

public static class MemoryOperationContext
{
    public static MemoryOperationType OperationType = MemoryOperationType.None;
    public static string TargetSceneName;
    public static NNC_TrainingData TargetMemory;
    public static string OriginalSceneName;
}