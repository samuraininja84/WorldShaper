using System.Linq;
using System.Threading;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using WorldShaper.Threading.Tasks;
using Eflatun.SceneReference;

namespace WorldShaper.Editor
{
    [CustomPropertyDrawer(typeof(ConnectionReference))]
    public class ConnectionReferencePropertyDrawer : PropertyDrawer
    {
        private bool isAreaValid;
        private bool isConnectionValid;
        private CancellationTokenSource source = new();

        private readonly float invalidHeight = (EditorGUIUtility.singleLineHeight * 2) + EditorGUIUtility.standardVerticalSpacing;

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label) => isAreaValid ? EditorGUIUtility.singleLineHeight : invalidHeight;

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            // Begin change check
            EditorGUI.BeginChangeCheck();

            // Get value properties
            var areaProperty = property.FindPropertyRelative(nameof(ConnectionReference.Area));
            var connectionIdProperty = property.FindPropertyRelative(nameof(ConnectionReference.ID));
            var connectionNameProperty = property.FindPropertyRelative(nameof(ConnectionReference.Value));
            var connectionIndexProperty = property.FindPropertyRelative(nameof(ConnectionReference.Index));

            // Begin property
            EditorGUI.BeginProperty(position, label, property);

            // Save the original position for the label
            Rect labelPosition = position;

            // Adjust the position to account for the label width and height
            position = EditorGUI.PrefixLabel(labelPosition, GUIUtility.GetControlID(FocusType.Passive), label);

            // Store the button width for the search, load area, and load destination buttons
            float buttonWidth = 20;

            // Calculate the width for the connection selector based on the total position width and the button widths
            float width = position.width - (buttonWidth * 3);

            // Draw search, connection, and load button rects
            Rect searchButtonRect = new(position.x, position.y, buttonWidth, EditorGUIUtility.singleLineHeight);
            Rect connectionRect = new(position.x + buttonWidth, position.y, width, EditorGUIUtility.singleLineHeight);
            Rect loadAreaRect = new(position.x + buttonWidth + width, position.y, buttonWidth, EditorGUIUtility.singleLineHeight);
            Rect loadDestinationRect = new(position.x + buttonWidth + width + buttonWidth, position.y, buttonWidth, EditorGUIUtility.singleLineHeight);

            // Get the button style and icon for the search button
            GUIStyle buttonStyle = new(EditorStyles.miniButton)
            {
                padding = new RectOffset(2, 2, 1, 1),
                fixedHeight = EditorGUIUtility.singleLineHeight,
                fixedWidth = buttonWidth
            };

            // Create the search button content
            GUIContent searchContent = EditorGUIUtility.IconContent("Animation.FilterBySelection");
            searchContent.tooltip = "Get the first AreaHandle that contains this scene";

            // Draw the search button
            if (GUI.Button(searchButtonRect, searchContent, buttonStyle))
            {
                // Find the matching area handle and set it
                AreaHandle foundArea = FindMatchingAreaHandle();
                if (foundArea != null) areaProperty.objectReferenceValue = foundArea;
            }

            // Validate the GUID
            ValidateGUID(areaProperty, connectionIdProperty, connectionNameProperty);

            // Validate the connection name
            ValidateName(areaProperty, connectionNameProperty, connectionIdProperty);

            // Validate the connection index
            ValidateIndex(areaProperty, connectionIndexProperty, connectionIdProperty);

            // Draw the connection selector
            DrawSelector(connectionRect, areaProperty, connectionIdProperty, connectionNameProperty, connectionIndexProperty);

            // Get the area handle from the area property
            AreaHandle handle = areaProperty.objectReferenceValue as AreaHandle;

            // Check if handle is null, disable button if so
            if (handle == null) GUI.enabled = false;

            // Create the load area button content
            var loadAreaContent = new GUIContent(EditorGUIUtility.FindTexture(IconPathExtensions.ToImagePath("LoadArea")), "Load the area for this connection");

            // Create the load destination button content
            var loadDestinationContent = new GUIContent(EditorGUIUtility.FindTexture(IconPathExtensions.ToImagePath("LoadDestination")), "Load the destination area for this connection");

            // Draw the load area button
            if (GUI.Button(loadAreaRect, loadAreaContent, buttonStyle)) TryLoadArea(handle, connectionNameProperty.stringValue);

            // Draw the load button
            if (GUI.Button(loadDestinationRect, loadDestinationContent, buttonStyle)) TryLoadDestination(handle, connectionNameProperty.stringValue);

            // Re-enable GUI if it was disabled
            GUI.enabled = true;

            // Check if the area handle is valid
            isAreaValid = handle != null && handle.IsValid;

            // Check if the connection is valid by checking if the area handle is valid and if the connection exists in the area handle
            isConnectionValid = isAreaValid && handle.GetConnection(connectionNameProperty.stringValue) != null;

            // If the area handle is null, display a help box warning
            if (!isAreaValid)
            {
                var yOffset = EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;
                Rect helpBoxRect = new(labelPosition.x, labelPosition.y + yOffset, labelPosition.width, EditorGUIUtility.singleLineHeight);
                EditorGUI.HelpBox(helpBoxRect, "Area Handle is null. Please assign an Area Handle.", MessageType.Warning);
            }
            else if (!isConnectionValid)
            {
                var yOffset = EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;
                Rect helpBoxRect = new(labelPosition.x, labelPosition.y + yOffset, labelPosition.width, EditorGUIUtility.singleLineHeight);
                EditorGUI.HelpBox(helpBoxRect, "Connection is invalid. Please assign a valid Connection.", MessageType.Warning);
            }

            // Check if changes were made
            if (EditorGUI.EndChangeCheck())
            {
                // Apply modified properties
                property.serializedObject.ApplyModifiedProperties();
            }

            // End property
            EditorGUI.EndProperty();
        }

        private async void TryLoadArea(AreaHandle handle, string connectionName)
        {
            //// Cancel any ongoing transition if a new area load is requested while transitioning
            //if (Transistor.IsTransitioning) CancelLoadTask();

            //// Load the area using the area handle and connection name
            //await LoadArea(handle, connectionName, source.Token);
            await LoadArea(handle, connectionName);
        }

        private async void TryLoadDestination(AreaHandle handle, string connectionName)
        {
            //// Cancel any ongoing transition if a new area load is requested while transitioning
            //if (Transistor.IsTransitioning) CancelLoadTask();

            //// Load the destination area using the area handle and connection name
            //await LoadDestination(handle, connectionName, source.Token);
            await LoadDestination(handle, connectionName);
        }

        private void CancelLoadTask()
        {
            // Cancel any ongoing transition if a new area load is requested while transitioning
            source?.Cancel();

            // Dispose of the source to free up resources
            source?.Dispose();

            // Create a new CancellationTokenSource for future tasks
            source = new CancellationTokenSource();
        }

        private static void ValidateGUID(SerializedProperty areaProperty, SerializedProperty idProperty, SerializedProperty nameProperty)
        {
            // Check if the guid is valid (not null and not empty)
            bool validGuid = ValidGUID(idProperty.boxedValue as SerializableGuid?, out SerializableGuid value);

            // If the connection name is not null or empty and the area is not null, try to get the connection ID from the area using the connection name
            if (!string.IsNullOrEmpty(nameProperty.stringValue) && areaProperty.objectReferenceValue != null)
            {
                // Try to get the connection ID from the area using the connection name
                AreaHandle area = areaProperty.objectReferenceValue as AreaHandle;
                Connection connection = area.GetConnection(nameProperty.stringValue);

                // If a connection is found with the specified name, set the connection ID from the area using the connection name
                if (connection != null && (!validGuid || value != connection.connectionId))
                {
                    // If a connection is found with the specified name, set the connection ID from the area using the connection name
                    if (connection != null) idProperty.boxedValue = connection.connectionId;

                    // Apply modified properties
                    idProperty.serializedObject.ApplyModifiedProperties();
                }
            }
        }

        private static void ValidateName(SerializedProperty areaProperty, SerializedProperty nameProperty, SerializedProperty idProperty)
        {
            // Check if the guid is valid (not null and not empty)
            bool validGuid = ValidGUID(idProperty.boxedValue as SerializableGuid?, out SerializableGuid value);

            // If the name property is null or empty, try to get the connection name using the connection ID
            if (string.IsNullOrEmpty(nameProperty.stringValue) && areaProperty.objectReferenceValue != null && validGuid)
            {
                // Get the area handle from the area property
                AreaHandle area = areaProperty.objectReferenceValue as AreaHandle;

                // Get the connection from the area using the connection ID
                Connection connection = area.GetConnection(value);

                // If a connection is found with the specified ID, set the connection name from the area using the connection ID
                if (connection != null) nameProperty.stringValue = connection.Name;

                // Apply modified properties
                nameProperty.serializedObject.ApplyModifiedProperties();
            }
        }

        private static void ValidateIndex(SerializedProperty areaProperty, SerializedProperty indexProperty, SerializedProperty idProperty)
        {
            // Check if the guid is valid (not null and not empty)
            bool validGuid = ValidGUID(idProperty.boxedValue as SerializableGuid?, out SerializableGuid value);

            // If the index property is -1, try to get the connection index using the connection ID
            if (areaProperty.objectReferenceValue != null && validGuid && indexProperty.intValue == -1)
            {
                // Get the area handle from the area property
                AreaHandle area = areaProperty.objectReferenceValue as AreaHandle;

                // Get the connection index from the area using the connection ID
                int index = area.GetConnectionIndex(value);

                // If a connection is found with the specified ID, set the connection index from the area using the connection ID
                if (index != -1) indexProperty.intValue = index;

                // Apply modified properties
                indexProperty.serializedObject.ApplyModifiedProperties();
            }
        }

        private static void DrawSelector(Rect position, SerializedProperty areaProperty, SerializedProperty idProperty, SerializedProperty nameProperty, SerializedProperty indexProperty)
        {
            // Get the label
            var label = new GUIContent();

            // Get the current connection reference value
            var area = areaProperty.objectReferenceValue as AreaHandle;

            // If the area is null or the area has no connections, set the label to None
            if (area == null || !area.HasConnections())
            {
                // Set the label to "None" if there are no connections in the area
                label.text = "None";
            }
            else
            {
                // Check if the guid is valid (not null and not empty)
                bool validGuid = ValidGUID(idProperty.boxedValue as SerializableGuid?, out SerializableGuid value);

                // Get the connection name at the current index to display in the label
                var connectionName = validGuid ? WorldMap.Instance.GetConnection(value).Name : nameProperty.stringValue;

                // If the connection name is null, try to get the connection name using the connection ID or name properties
                if (string.IsNullOrEmpty(connectionName)) connectionName = nameProperty.stringValue;
                {
                    // Try to get the connection name using the connection ID, index, or name properties in that order of priority
                    if (indexProperty.intValue != -1) connectionName = area.GetConnection(indexProperty.intValue).Name;
                    else if (nameProperty.stringValue != null) connectionName = nameProperty.stringValue;
                }

                // Set the label to the area name and the connection name at the current index
                label.text = FormatForLabel(area.Name, connectionName ?? "None");

                // Get the size for the label from the mini pull down style
                var size = EditorStyles.miniPullDown.CalcSize(label);

                // If the position width is less than the label size, set the tooltip to the full label text and shorten the label text to just the connection name for better display
                if (position.width < size.x)
                {
                    label.tooltip = label.text;
                    label.text = connectionName;
                }
            }

            // Draw the dropdown for the connection selection
            if (EditorGUI.DropdownButton(position, label, FocusType.Passive))
            {
                PopupWindow.Show
                (
                    position,
                    new DatabaseTreePopup<ConnectionDatabaseTreeView>(new(selection => 
                    {
                        // Get the area from the selection
                        area = WorldMap.Instance.GetArea(selection);

                        // Set the area property to the selected area
                        areaProperty.objectReferenceValue = area;

                        // Get the connection from the area using the selection and set the connection ID
                        idProperty.boxedValue = selection.connectionId;

                        // Get the connection name and index from the area using the selection
                        var (name, index) = area.GetConnectionInfo(selection.connectionId);

                        // Set the connection name from the area using the selection and set the connection name
                        nameProperty.stringValue = name;

                        // Get the connection index from the area using the selection and set the connection index
                        indexProperty.intValue = index;

                        // Apply modified properties
                        idProperty.serializedObject.ApplyModifiedProperties();
                    }))
                    {
                        Width = Mathf.Max(position.width, 300)
                    }
                );
            }
        }

        private static async WorldShaperTask LoadArea(AreaHandle handle, string connectionName, CancellationToken token = default)
        {
            // Get the handle name for logging purposes, replacing any underscores with spaces
            string handleName = handle.Name.Replace("_", " ");

            // If the handle is invalid, log an error to the console and return early
            if (!handle.IsValid)
            {
                // Log an error explainning why we can't load the scene
                Debug.LogError($"The {handleName} Area Handle is Invalid, please make sure that the scene is properly set up in the {handleName} Area Handle asset, returning early.");

                // Return early, since we can't load the invalid scene
                return;
            }

            // Get the connection using the selected endPoint name
            Connection connection = handle.GetConnection(connectionName);

            // Try to load the area using the connection, and catch any exceptions that may occur during the process
            try
            {
                // Check if play mode is active
                if (!Application.isPlaying)
                {
                    // Check if the requested scene is already loaded
                    bool isLoaded = UnityEngine.SceneManagement.SceneManager.GetSceneByPath(handle.activeScene.Path).isLoaded;

                    // If not, open the scene first using the Editor SceneManager
                    if (!isLoaded)
                    {
                        // Ask the user if they want to save the current scene if there are unsaved changes before opening the new scene
                        if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) EditorSceneManager.OpenScene(handle.activeScene.Path);
                    }

                    // Find the location with the connection name
                    ILocationPointer[] pointer = ILocationPointerExtensions.GetAllLocations().ToArray();
                    ILocationPointer target = pointer.FirstOrDefault(c => c.GetEndpoint() == connectionName);

                    // Move the camera to the target pointer if found
                    if (target != null)
                    {
                        // Set the camera position to the target location's position
                        SceneView.lastActiveSceneView.pivot = target.GetPosition();
                        SceneView.lastActiveSceneView.Repaint();
                    }
                    else
                    {
                        // Log a warning if no location is found with the specified connection name
                        Debug.LogWarning($"No connectable found with name '{connectionName}' in the loaded area.");
                    }
                }
                else
                {
                    // Load the area using the connection
                    await connection.LoadAreaAsTask(token);
                }
            }
            catch (System.Threading.Tasks.TaskCanceledException)
            {
                // Handle the cancellation of the area load operation gracefully
                Debug.LogWarning("Area load operation was canceled.");
            }
        }

        private static async WorldShaperTask LoadDestination(AreaHandle handle, string connectionName, CancellationToken token = default)
        {
            // Get the connection using the selected endPoint name
            Connection connection = handle.GetConnection(connectionName);

            // Log a error and return if no connection is found
            if (connection == null)
            {
                // Log an error if no connection is found with the specified name in the area handle
                Debug.LogError($"No connection found with name '{connectionName}' in area '{handle.name}'.");

                // Return if no connection is found
                return;
            }

            // Try to load the area using the connection, and catch any exceptions that may occur during the process
            try
            {
                // Check if play mode is active
                if (!Application.isPlaying)
                {
                    // Check if the requested scene is already loaded
                    bool isLoaded = UnityEngine.SceneManagement.SceneManager.GetSceneByPath(connection.Destination.Path).isLoaded;

                    // If not, open the scene first using the Editor SceneManager
                    if (!isLoaded)
                    {
                        // Ask the user if they want to save the current scene if there are unsaved changes before opening the new scene
                        if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) EditorSceneManager.OpenScene(connection.Destination.Path);
                    }

                    // Find the location with the connection name
                    ILocationPointer[] pointer = ILocationPointerExtensions.GetAllLocations().ToArray();
                    ILocationPointer target = pointer.FirstOrDefault(c => c.GetEndpoint() == connection.Endpoint);

                    // Move the camera to the target pointer if found
                    if (target != null)
                    {
                        // Set the camera position to the target pointer's position
                        SceneView.lastActiveSceneView.pivot = target.GetPosition();
                        SceneView.lastActiveSceneView.Repaint();
                    }
                    else
                    {
                        // Log a warning if no pointer is found with the specified connection name
                        Debug.LogWarning($"No connectable found with name '{connection.Endpoint}' in {connection.Destination.Name}.");
                    }
                }
                else
                {
                    // Load the destination using the connection
                    await connection.LoadDestinationAsTask(token);
                }
            }
            catch (System.Threading.Tasks.TaskCanceledException)
            {
                // Handle the cancellation of the destination load operation gracefully
                Debug.LogWarning("Destination load operation was canceled.");
            }
        }

        private static AreaHandle FindMatchingAreaHandle()
        {
            // Create a new area handle
            AreaHandle area = null;

            // Get the currently loaded scene in the editor
            string sceneName = EditorSceneManager.GetActiveScene().name;

            // Find the area handle that matches the current scene name from the filtered areas
            area = FilteredAreas().FirstOrDefault(handle => handle.activeScene != null && handle.activeScene.Name == sceneName);

            // If no area handle is found, log a warning
            if (area == null) Debug.LogWarning($"No AreaHandle found for the current scene: {sceneName}. Please ensure that handle matching area handle exists in the project.");

            // Return the area handle
            return area;
        }

        private static List<AreaHandle> FilteredAreas()
        {
            // Get all area handles
            List<AreaHandle> areas = WorldMap.Instance.registeredAreas;

            // Make sure to remove areas that have an invalid scene reference
            areas.RemoveAll(handle => InvalidScene(handle));

            // Return the filtered list of area handles
            return areas;
        }

        private static bool InvalidScene(AreaHandle handle)
        {
            // Check if the current scene is null or has an unsafe state
            bool invalidScene = handle.activeScene == null || handle.activeScene.State == SceneReferenceState.Unsafe;

            // If the scene is invalid, log a warning
            if (invalidScene) Debug.LogWarning($"AreaHandle: {handle.name} has an invalid scene. Removing from list.");

            // Return whether the scene is invalid
            return invalidScene;
        }

        private static bool ValidGUID(SerializableGuid? guid, out SerializableGuid validGuid)
        {
            // Check if the guid is valid (not null and not empty)
            bool isValid = guid.HasValue && guid.Value != SerializableGuid.Empty;

            // If the guid is not valid, set the valid guid to empty
            validGuid = isValid ? guid.Value : SerializableGuid.Empty;

            // Return whether the guid is valid
            return isValid;
        }

        private static string FormatForLabel(string area, string connection)
        {
            // If the name is null or empty, return "None"
            if (string.IsNullOrEmpty(area) || string.IsNullOrEmpty(connection) || connection == "None") return "None";

            // Replace underscores with spaces for better readability
            return $"{area}/{connection}".Replace("_", " ").Replace("-", " ").Trim();
        }
    }
}