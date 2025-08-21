/*
<copyright file="BGEditorUtility.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEditor.Compilation;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Origine.BGDatabase.Editor
{
    public static partial class BGEditorUtility
    {
        private const float Tolerance = 0.00001f;
        private static int unityVersion;

        public static int UnityVersion
        {
            get
            {
                if (unityVersion != 0) return unityVersion;
                unityVersion = 2023;
                try
                {
                    var version = Application.unityVersion;
                    var dotIndex = version.IndexOf('.');
                    if (dotIndex > 0) version = version.Substring(0, dotIndex);
                    unityVersion = int.Parse(version);
                }
                catch (Exception e)
                {
                    //ignore
                }

                return unityVersion;
            }
        }

        private static int minRowHeight;

        public static int MinRowHeight
        {
            get
            {
                if (minRowHeight != 0) return minRowHeight;
                minRowHeight = UnityVersion >= 2023 ? 24 : 22;
                return minRowHeight;
            }
        }

        public const int TableHeaderHeight = 18;

        public static readonly GUILayoutOption[] OptionsMinRect = GetOptions(MinRowHeight, MinRowHeight);

        public const int ToolbarHeight = 22;
        public static readonly GUILayoutOption[] OptionsToolBarButton = GetOptions(ToolbarHeight, ToolbarHeight);

        public static bool EventIsRepaint => Event.current.type == EventType.Repaint;

        public static bool EventIsLayout => Event.current.type == EventType.Layout;

        private static GUILayoutOption minHeightOption;

        public static GUILayoutOption MinRowHeightOption
        {
            get
            {
                if (minHeightOption != null) return minHeightOption;
                return minHeightOption = GUILayout.Height(MinRowHeight);
            }
        }


        //================================================================================================
        //                                              Layout
        //================================================================================================
        [Obsolete("Use BGUsingEditor class instead")]
        public static void SwapDisabled(Action action, bool condition)
        {
            var oldEnabled = GUI.enabled;
            if (condition) GUI.enabled = false;
            action();
            GUI.enabled = oldEnabled;
        }

        public static void Vertical(Action callback, params GUILayoutOption[] options)
        {
            EditorGUILayout.BeginVertical(options);
            callback();
            EditorGUILayout.EndVertical();
        }

        public static void Vertical(GUIStyle style, Action callback)
        {
            EditorGUILayout.BeginVertical(style);
            callback();
            EditorGUILayout.EndVertical();
        }

        public static void Vertical(GUIStyle style, Action callback, params GUILayoutOption[] options)
        {
            EditorGUILayout.BeginVertical(style, options);
            callback();
            EditorGUILayout.EndVertical();
        }

        public static void Horizontal(Action callback, params GUILayoutOption[] options)
        {
            EditorGUILayout.BeginHorizontal(options);
            callback();
            EditorGUILayout.EndHorizontal();
        }

        public static void Horizontal(GUIStyle style, Action callback)
        {
            EditorGUILayout.BeginHorizontal(style);
            callback();
            EditorGUILayout.EndHorizontal();
        }

        public static void Horizontal(GUIStyle style, Action callback, params GUILayoutOption[] options)
        {
            EditorGUILayout.BeginHorizontal(style, options);
            callback();
            EditorGUILayout.EndHorizontal();
        }

        [Obsolete("Use BGUsingEditor class instead")]
        public static void WithLabelWidth(int width, Action callback)
        {
            var oldValue = EditorGUIUtility.labelWidth;
            EditorGUIUtility.labelWidth = width;
            callback();
            EditorGUIUtility.labelWidth = oldValue;
        }

        [Obsolete("Use BGUsingEditor class instead")]
        public static void WithFieldWidth(int width, Action callback)
        {
            var oldValue = EditorGUIUtility.fieldWidth;
            EditorGUIUtility.fieldWidth = width;
            callback();
            EditorGUIUtility.fieldWidth = oldValue;
        }

        [Obsolete("Use BGUsingEditor class instead")]
        public static void WithWidth(int labelWidth, int fieldWidth, Action callback)
        {
            var oldValueLabel = EditorGUIUtility.labelWidth;
            var oldValue = EditorGUIUtility.fieldWidth;
            EditorGUIUtility.labelWidth = labelWidth;
            EditorGUIUtility.fieldWidth = fieldWidth;
            callback();
            EditorGUIUtility.labelWidth = oldValueLabel;
            EditorGUIUtility.fieldWidth = oldValue;
        }

        public static void TabPanel(string name, Action action)
        {
            /*
            Vertical(BGStyle.Pane, () =>
            {
                GUILayout.Label(name, BGStyle.TableName);
                Vertical(BGStyle.TableBack, action);
            });
        */
            Vertical(() =>
            {
                Horizontal(() =>
                {
                    GUILayout.Label(name, BGStyle.TableName);
                    GUILayout.FlexibleSpace();
                });
                Vertical(BGStyle.TableBack, action);
                GUILayout.Space(4);
            });
        }


        /*
        public static void Logo(Action action)
        {
            Horizontal(() =>
            {
                GUILayout.Space(2);
//                Vertical(BGStyle.Get(BGStyle.Name.Pane), () => EditorGUILayout.LabelField(GUIContent.none, BGStyle.Get(BGStyle.Name.Logo)), GUILayout.Width(48));
                EditorGUILayout.LabelField(GUIContent.none, BGStyle.Logo, GetOptions(42, 42));

//                GUILayout.Space(1);

//                Vertical(new GUIStyle(BGStyle.Get(BGStyle.Name.Pane)){stretchWidth = true}, action);
                Vertical(BGStyle.Pane, action);
                GUILayout.Space(2);
            });
        }
        */

        [Obsolete("Use BGUsingEditor class instead")]
        public static void Box(Action action)
        {
            EditorGUILayout.BeginVertical("Box");
            action();
            EditorGUILayout.EndVertical();
        }

        [Obsolete("Use BGUsingEditor class instead")]
        public static void SwapHandlesColor(Color color, Action action)
        {
            var oldColor = Handles.color;
            Handles.color = color;
            action();
            Handles.color = oldColor;
        }

        [Obsolete("Use BGUsingEditor class instead")]
        public static void SwapColor(Color color, Action action)
        {
            var oldColor = GUI.color;
            GUI.color = color;
            action();
            GUI.color = oldColor;
        }

        //This does not work!
        private static void SwapBackColor(Color color, Action action)
        {
            var oldColor = GUI.backgroundColor;
            GUI.backgroundColor = color;
            action();
            GUI.backgroundColor = oldColor;
        }

        public static void Confirm(string text, Action action)
        {
            if (!EditorUtility.DisplayDialog("Confirmation", text, "Ok", "Cancel")) ExitGui();
            action();
            ExitGui();
        }

        public static void UniformStyle(Action action)
        {
            var labelStyle = EditorStyles.label;
            var savedLabelStyle = BGStyle.Editor_label;

            //save old
            var oldNormalColor = labelStyle.normal.textColor;
            var oldFocusedColor = labelStyle.normal.textColor;
            var oldCursorColor = GUI.skin.settings.cursorColor;

            //replace
            switch (BGStyle.GuiSkin)
            {
                case BGGuiSkin.Light:
                    labelStyle.normal.textColor = Color.black;
                    labelStyle.focused.textColor = Color.black;
                    GUI.skin.settings.cursorColor = Color.black;
                    break;
                case BGGuiSkin.Dark:
                    labelStyle.normal.textColor = Color.white;
                    labelStyle.focused.textColor = Color.white;
                    GUI.skin.settings.cursorColor = Color.white;
                    break;
                default:
                    throw new ArgumentOutOfRangeException("BGStyle.GuiSkin");
            }

            try
            {
                Vertical(BGStyle.Background, action);
            }
            finally
            {
                //restore old
                labelStyle.normal.textColor = oldNormalColor;
                labelStyle.focused.textColor = oldFocusedColor;
                GUI.skin.settings.cursorColor = oldCursorColor;
            }
        }


        public static float CalcRestHeightAtPoint(EditorWindow window, float startY = -1)
        {
            if (startY < 0) startY = GUILayoutUtility.GetLastRect().max.y;
            var windowPos = window.position;
            return windowPos.height - startY - 6;
        }

        public static GUILayoutOption[] GetOptions(float width, float height) => new[] { GUILayout.Width(width), GUILayout.Height(height) };

        //================================================================================================
        //                                              Messages
        //================================================================================================
        [Obsolete("Use ExitIf instead")]
        public static bool ShowError(bool condition, string message, params object[] parameters)
        {
            if (!condition) return false;
            EditorUtility.DisplayDialog("Error", BGUtil.Format(message, parameters), "ok");
            return true;
        }

        [Obsolete("Use Exit instead")]
        public static void ShowError(string message, params object[] parameters) =>
            EditorUtility.DisplayDialog("Error", BGUtil.Format(message, parameters), "ok");

        public static bool Confirm(string text) => EditorUtility.DisplayDialog("Confirmation", text, "Ok", "Cancel");

        // [Obsolete("Use ExitOk/If instead")]
        public static bool ShowInfo(string text, bool condition = true)
        {
            if (!condition) return false;

            EditorUtility.DisplayDialog("Information", text, "Ok");
            return true;
        }

        //================================================================================================
        //                                              Exceptions
        //================================================================================================

        public static bool CatchException(Action action, Action exceptionAction = null, Func<Exception, string> errorMessage = null, bool printException = true)
        {
            try
            {
                action();
                return false;
            }
            catch (ExitGUIException)
            {
                throw;
            }
            catch (Exception e)
            {
                if (printException) Debug.LogException(e);
                var eMessage = errorMessage == null
                    ? e is TargetInvocationException && e.InnerException != null
                        ? e.InnerException.Message
                        : e.Message
                    : errorMessage(e);
                EditorUtility.DisplayDialog("ERROR", eMessage, "ok");
                exceptionAction?.Invoke();
                return true;
            }
        }

        public static void Throw(bool condition, string message, params object[] parameters)
        {
            if (!condition) return;
            throw new BGException(message, parameters);
        }

        //================================================================================================
        //                                              Window
        //================================================================================================

        public static void Center(EditorWindow window)
        {
            var main = GetEditorMainWindowPos();
            var pos = window.position;
            var w = (main.width - pos.width) * 0.5f;
            var h = (main.height - pos.height) * 0.5f;
            pos.x = main.x + w;
            pos.y = main.y + h;
            window.position = pos;
        }

        public static Rect GetEditorMainWindowPos()
        {
            var containerWinType = GetAllDerivedTypes(typeof(ScriptableObject)).FirstOrDefault(t => t.Name == "ContainerWindow");
            if (containerWinType == null)
                throw new MissingMemberException("Can't find internal type ContainerWindow. Maybe something has changed inside Unity");
            var showModeField = containerWinType.GetField("m_ShowMode", BindingFlags.NonPublic | BindingFlags.Instance);
            var positionProperty = containerWinType.GetProperty("position", BindingFlags.Public | BindingFlags.Instance);
            if (showModeField == null || positionProperty == null)
                throw new MissingFieldException("Can't find internal fields 'm_ShowMode' or 'position'. Maybe something has changed inside Unity");
            var windows = Resources.FindObjectsOfTypeAll(containerWinType);

            foreach (var win in windows)
            {
                var showmode = (int)showModeField.GetValue(win);
                if (showmode != 4) continue;
                var pos = (Rect)positionProperty.GetValue(win, null);
                return pos;
            }

            throw new NotSupportedException("Can't find internal main window. Maybe something has changed inside Unity");
        }

        //================================================================================================
        //                                              Reflection
        //================================================================================================
        private static IEnumerable<Type> GetAllDerivedTypes(Type aType)
        {
            var result = new List<Type>();
            var assemblies = AppDomain.CurrentDomain.GetAssemblies();
            foreach (var assembly in assemblies)
            {
                var types = assembly.GetTypes();
                result.AddRange(types.Where(type => type.IsSubclassOf(aType)));
            }

            return result.ToArray();
        }

        public static void ForEachWithAttribute<T>(List<Type> types, Action<Type, T> action) where T : Attribute
        {
            foreach (var type in types)
            {
                if (!BGUtil.HasAttribute<T>(type, false)) continue;
                action(type, GetAttribute<T>(type));
            }
        }

        public static List<Type> GetImplementations(Type interfaceType)
        {
            var result = new List<Type>();
            var assemblies = AppDomain.CurrentDomain.GetAssemblies();
            foreach (var assembly in assemblies)
                result.AddRange(assembly.GetTypes().Where(type => interfaceType.IsAssignableFrom(type) && type.IsClass && !type.IsAbstract));
            return result;
        }


        public static T GetAttribute<T>(Type type) where T : Attribute
        {
            return (T)Attribute.GetCustomAttribute(type, typeof(T));
        }

        public static T Create<T>(string typeName, params object[] parameters)
        {
            var type = BGUtil.GetType(typeName);
            if (type == null) throw new BGException("Can not find type ($)", typeName);
            return (T)Activator.CreateInstance(type, parameters);
        }

        //================================================================================================
        //                                              Assets
        //================================================================================================

        public static T LoadAssetByName<T>(string name) where T : Object
        {
            var path = FindAssetPathByName(name);
            if (path == null) return null;
            return AssetDatabase.LoadAssetAtPath<T>(path);
        }

        public static string FindAssetPathByName(string name)
        {
            var excelFileGuids = AssetDatabase.FindAssets(name);

            if (excelFileGuids == null || excelFileGuids.Length == 0) return null;

            return AssetDatabase.GUIDToAssetPath(excelFileGuids[0]);
        }

        //================================================================================================
        //                                              Controls
        //================================================================================================

        public static bool Button(string message, int width = 0)
        {
            return width == 0 ? GUILayout.Button(message, BGStyle.Button) : GUILayout.Button(message, BGStyle.Button, GUILayout.Width(width));
        }

        public static bool Button(GUIContent message, int width = 0)
        {
            return width == 0 ? GUILayout.Button(message, BGStyle.Button) : GUILayout.Button(message, BGStyle.Button, GUILayout.Width(width));
        }

        public static void MessageField(string message, params string[] args)
        {
            EditorGUILayout.BeginVertical(BGStyle.Attention);
            EditorGUILayout.SelectableLabel(BGUtil.Format(message, args), BGStyle.LabelMultiline);
            EditorGUILayout.EndVertical();
        }


        public static void IntField(int value, Action<int> callback, params GUILayoutOption[] options)
        {
            var newValue = EditorGUILayout.IntField(value, BGStyle.Editor_textField, options);
            if (value == newValue) return;
            callback(newValue);
        }

        public static void IntField(string message, int value, Action<int> callback, params GUILayoutOption[] options)
        {
            var newValue = EditorGUILayout.IntField(message, value, BGStyle.Editor_textField, options);
            if (value == newValue) return;
            callback(newValue);
        }

        public static void IntField(GUIContent message, int value, Action<int> callback, params GUILayoutOption[] options)
        {
            var newValue = EditorGUILayout.IntField(message, value, BGStyle.Editor_textField, options);
            if (value == newValue) return;
            callback(newValue);
        }

        public static void IntFieldDelayed(int value, GUIStyle style, Action<int> callback, params GUILayoutOption[] options)
        {
            var newValue = EditorGUILayout.DelayedIntField(value, style, options);
            if (value == newValue) return;
            callback(newValue);
        }

        public static void IntFieldDelayed(string message, int value, GUIStyle style, Action<int> callback, params GUILayoutOption[] options)
        {
            var newValue = EditorGUILayout.DelayedIntField(message, value, style, options);
            if (value == newValue) return;
            callback(newValue);
        }

        public static void LongField(int value, Action<long> callback)
        {
            var newValue = EditorGUILayout.DelayedTextField("" + value, BGStyle.Editor_textField);
            if (!string.Equals(newValue, "" + value))
                try
                {
                    var newValueInt = long.Parse(newValue);
                    callback(newValueInt);
                }
                catch (Exception e)
                {
                    if (e is ExitGUIException) throw;
                    //ignore
                }
        }

        public static void Vector3Field(string name, string tooltip, Vector3 value, Action<Vector3> action)
        {
            var newValue = EditorGUILayout.Vector3Field(new GUIContent(name) { tooltip = tooltip }, value);
            if (AnyChange(newValue, value)) action(newValue);
        }

        public static bool ButtonWithIcon(int width, int height, Texture2D icon, string tooltip)
        {
            return GUI.Button(
                GUILayoutUtility.GetRect(width, width, height, height,
                    new GUIStyle { fixedWidth = width, fixedHeight = height, stretchWidth = false, stretchHeight = false }),
                new GUIContent(icon, tooltip), GUIStyle.none);
        }

        public static void Toggle(string label, bool value, Action<bool> setter, params GUILayoutOption[] options)
        {
            var newValue = GUILayout.Toggle(value, label, BGStyle.Editor_toggle, options);
            if (newValue != value) setter(newValue);
        }

        public static void EditorToggle(GUIContent label, bool value, Action<bool> setter, params GUILayoutOption[] options)
        {
            var newValue = EditorGUILayout.Toggle(label, value, BGStyle.Editor_Toggle, options);
            if (newValue != value) setter(newValue);
        }

        public static void EditorToggle(string label, bool value, Action<bool> setter, params GUILayoutOption[] options)
        {
            var newValue = EditorGUILayout.Toggle(label, value, BGStyle.Editor_Toggle, options);
            if (newValue != value) setter(newValue);
        }


        public static void Toggle(GUIContent label, bool value, Action<bool> setter, params GUILayoutOption[] options)
        {
            var newValue = GUILayout.Toggle(value, label, BGStyle.Editor_toggle);
            if (newValue != value) setter(newValue);
        }

        public static void Popup(string name, int index, string[] options, Action<int> action)
        {
            var oldIndex = index;
            index = EditorGUILayout.Popup(name, index, options, BGStyle.Editor_MiniPopup);
            if (oldIndex != index) action(index);
        }

        public static void DelayedTextField(string message, string value, Action<string> setter)
        {
            var newValue = EditorGUILayout.DelayedTextField(message, value, BGStyle.Editor_textField);
            if (!string.Equals(value, newValue)) setter(newValue);
        }

        public static void DelayedTextField(GUIContent content, string value, Action<string> setter)
        {
            var newValue = EditorGUILayout.DelayedTextField(content, value, BGStyle.Editor_textField);
            if (!string.Equals(value, newValue)) setter(newValue);
        }

        public static void TextField(GUIContent content, string value, Action<string> setter, params GUILayoutOption[] options)
        {
            var newValue = EditorGUILayout.TextField(content, value, BGStyle.Editor_textField, options);
            if (!string.Equals(value, newValue)) setter(newValue);
        }

        public static void TextField(string message, string value, Action<string> setter)
        {
            var newValue = EditorGUILayout.TextField(message, value, BGStyle.Editor_textField);
            if (!string.Equals(value, newValue)) setter(newValue);
        }

        public static void FloatField(string message, float value, Action<float> setter)
        {
            var newValue = EditorGUILayout.FloatField(message, value, BGStyle.Editor_textField);
            if (AnyChange(value, newValue)) setter(newValue);
        }

        public static void DelayedFloatField(string message, float value, Action<float> setter)
        {
            var newValue = EditorGUILayout.DelayedFloatField(message, value, BGStyle.Editor_textField);
            if (AnyChange(value, newValue)) setter(newValue);
        }

        public static void DelayedFloatField(GUIContent content, float value, Action<float> setter)
        {
            var newValue = EditorGUILayout.DelayedFloatField(content, value, BGStyle.Editor_textField);
            if (AnyChange(value, newValue)) setter(newValue);
        }

        /*
        public static void ButtonGroup(string label, GUIContent[] guiContents, int active, bool[] disabled, Action<int> action)
        {
            BGEditorUtility.Horizontal(() =>
            {
                if (label != null) Label(label, (int) EditorGUIUtility.labelWidth);

                for (var i = 0; i < guiContents.Length; i++)
                {
                    var content = guiContents[i];
                    var buttonStyle = i == 0 ? EditorStyles.miniButtonLeft : i == guiContents.Length - 1 ? EditorStyles.miniButtonRight : EditorStyles.miniButtonMid;
                    if (i == active)
                    {
                        buttonStyle = new GUIStyle(buttonStyle);
                        buttonStyle.normal.background = buttonStyle.active.background;
                        GUILayout.Button(content, buttonStyle);
                    }
                    else
                    {
                        using (BGUsingEditor.DisableGUI(disabled != null && disabled.Length > i && disabled[i]))
                        {
                            if (GUILayout.Button(content, buttonStyle))
                            {
                                action(i);
                            }
                        }
                    }
                }
            });
        }
        */

        public static void Label(string label, int width) => Label(label, GUILayout.Width(width));

        public static void Label(string label) => Label(label, null);

        public static void Label(string label, params GUILayoutOption[] @params) => GUILayout.Label(label, BGStyle.Editor_label, @params);

        public static void LabelWithStyle(string label, GUIStyle style, params GUILayoutOption[] @params) =>
            GUILayout.Label(label, style ?? BGStyle.Editor_label, @params);

        public static void Label(GUIContent label, int width) => Label(label, GUILayout.Width(width));

        public static void Label(GUIContent label) => Label(label, null);

        public static void Label(GUIContent label, params GUILayoutOption[] @params) => GUILayout.Label(label, BGStyle.Editor_label, @params);

        public static void EnumPopup<T>(GUIContent guiContent, T value, Action<T> setter) //where T:Enum
        {
            var newValue = (T)(object)EditorGUILayout.EnumPopup(guiContent, (Enum)(object)value, BGStyle.Editor_MiniPopup);
            if (Equals(newValue, value)) return;
            setter(newValue);
        }

        //================================================================================================
        //                                              Managers
        //================================================================================================

        public static void LoadManagers<T, TA>(List<Type> types, Dictionary<Type, T> type2Manager) where TA : BGAttributeWithManager
        {
            types.ForEach(type =>
            {
                var descriptor = GetAttribute<TA>(type);
                if (Log(descriptor == null, "There is no descriptor attribute for type $. Skipping..", type.FullName)) return;
                if (Log(string.IsNullOrEmpty(descriptor.ManagerType), "Descriptor does not have info about manager for type $. Skipping..",
                        type.FullName)) return;

                T manager;
                try
                {
                    manager = BGUtil.Create<T>(descriptor.ManagerType, false);
                }
                catch (Exception e)
                {
                    Debug.Log("Can not create a manager " + descriptor.ManagerType);
                    Debug.LogException(e);
                    return;
                }

                if (Log(manager == null, "Can not create manager of type $ for type $. Skipping..", descriptor.ManagerType, type.FullName)) return;

                type2Manager.Add(type, manager);
            });
        }

        //================================================================================================
        //                                              File IO
        //================================================================================================
        public static string GetRelativePath(string path)
        {
//            if (path.StartsWith(Application.dataPath))
            if (!PathUnderProject(path)) return path;


            var fullPath = Path.GetFullPath(path);
            var dataPathFull = Path.GetFullPath(Application.dataPath);

            var relativePath = fullPath.Substring(dataPathFull.Length);
            if (Path.IsPathRooted(relativePath)) relativePath = relativePath.Substring(1);
            path = Path.Combine("Assets", relativePath);
            return path;
        }

        public static bool PathUnderProject(string path)
        {
            var fullPath = Path.GetFullPath(path);
            var dataPathFull = Path.GetFullPath(Application.dataPath);
            return fullPath.StartsWith(dataPathFull, StringComparison.Ordinal);
        }

        public static string CombinePath(string path, string newName, string extension)
        {
            var result = Path.Combine(GetAbsolutePath(path), newName + extension);
            return result;
        }

        public static string GetAbsolutePath(string path)
        {
            if (path.StartsWith("Assets", StringComparison.Ordinal)) path = path.Substring(6, path.Length - 6);
            if (Path.IsPathRooted(path)) path = path.Substring(1);
            return Path.Combine(Application.dataPath, path);
        }

        public static void OpenFolder(string message, string initPath, Action<string> setValue, bool exitGui = true)
        {
            var path = EditorUtility.OpenFolderPanel(message, initPath ?? Application.dataPath, null);

            if (string.IsNullOrEmpty(path)) ExitGui();

            ExitIf(!Directory.Exists(path), $"Folder {path} does not exist");

            setValue(path);
            if (exitGui) ExitGui();
        }

        public static void OpenFolderInProject(string message, string initPath, Action<string> setValue)
        {
            var path = EditorUtility.OpenFolderPanel(message, initPath ?? Application.dataPath, null);

            if (string.IsNullOrEmpty(path)) ExitGui();

            ExitIf(!path.StartsWith(Application.dataPath), "File's folder should be inside of project folder");
            ExitIf(!Directory.Exists(path), $"Folder {path} does not exist");

            path = GetRelativePath(path);

            setValue(path);
            ExitGui();
        }

        public static void OpenFile(string title, string initPath, string extensions, Action<string> setValue)
        {
            var path = EditorUtility.OpenFilePanel(title, initPath ?? Application.dataPath, extensions);
            if (string.IsNullOrEmpty(path)) ExitGui();
            setValue(path);
            ExitGui();
        }

        public static void OpenFileInProject(string title, string initPath, string extensions, Action<string> setValue)
        {
            OpenFile(title, initPath, extensions, path =>
            {
                ExitIf(!path.StartsWith(Application.dataPath), "File should be inside of project folder");
                setValue(path);
            });
        }

        public static void SaveFile(string title, string initPath, string name, string extension, Action<string> setValue)
        {
            var path = EditorUtility.SaveFilePanel(title, initPath ?? Application.dataPath, name, extension);
            if (string.IsNullOrEmpty(path)) ExitGui();
            setValue(path);
            ExitGui();
        }

        public static void SaveFileInProject(string title, string name, string extension, string message, Action<string> setValue)
        {
            var path = EditorUtility.SaveFilePanelInProject(title, name, extension, message);
            if (string.IsNullOrEmpty(path)) ExitGui();
            setValue(path);
            ExitGui();
        }

        //================================================================================================
        //                                              Drag
        //================================================================================================
        public static void DragStart(Rect rect, Object obj)
        {
            var currentEvent = Event.current;
            if (Event.current.type != EventType.MouseDrag || !rect.Contains(currentEvent.mousePosition)) return;

            DragAndDrop.PrepareStartDrag();
            DragAndDrop.objectReferences = new[] { obj };
            DragAndDrop.StartDrag("Copy");
            Event.current.Use();
        }

        public static void DragArea<T>(Rect rect, Action<T> dragPerformed)
        {
            var currentEvent = Event.current;
            switch (currentEvent.type)
            {
                case EventType.DragUpdated:
                case EventType.DragPerform:
                {
                    if (!rect.Contains(currentEvent.mousePosition)) return;

                    var objectReferences = DragAndDrop.objectReferences;

                    if (objectReferences == null || objectReferences.Length == 0) return;

                    DragAndDrop.visualMode = DragAndDropVisualMode.Copy;

                    if (currentEvent.type == EventType.DragPerform)
                    {
                        DragAndDrop.AcceptDrag();

                        var target = objectReferences.OfType<T>().FirstOrDefault();

                        if (target != null) dragPerformed(target);
                    }

                    break;
                }
            }
        }

        public static void DragAreaMulti<T>(Rect rect, Action<List<T>> dragPerformed)
        {
            var currentEvent = Event.current;
            switch (currentEvent.type)
            {
                case EventType.DragUpdated:
                case EventType.DragPerform:
                {
                    if (!rect.Contains(currentEvent.mousePosition)) return;

                    var objectReferences = DragAndDrop.objectReferences;

                    if (objectReferences == null || objectReferences.Length == 0) return;

                    DragAndDrop.visualMode = DragAndDropVisualMode.Copy;

                    if (currentEvent.type == EventType.DragPerform)
                    {
                        DragAndDrop.AcceptDrag();

                        var target = objectReferences.OfType<T>().ToList();

                        if (target.Count > 0) dragPerformed(target);
                    }

                    break;
                }
            }
        }

        //================================================================================================
        //                                              Misc
        //================================================================================================
        public static bool AnyChange(Vector3 vector1, Vector3 vector2) => vector1 != vector2;

        public static bool AnyChange(float value1, float value2) => Math.Abs(value1 - value2) > Tolerance;

        public static bool Log(bool condition, string message, params object[] parameters)
        {
            if (!condition) return false;

            Debug.Log(BGUtil.Format(message, parameters));
            return true;
        }

        public static bool Foldout(bool foldout, string content)
        {
            var position = GUILayoutUtility.GetRect(40f, 40f, 16f, 16f, EditorStyles.foldout);
            return EditorGUI.Foldout(position, foldout, content, true, EditorStyles.foldout);
        }

        public static void EndIndent(int steps = 2) => EditorGUI.indentLevel -= steps;

        public static void StartIndent(int steps = 2) => EditorGUI.indentLevel += steps;

        public static void ChangeCheck(Action action, Action onChange)
        {
            EditorGUI.BeginChangeCheck();
            action();
            if (EditorGUI.EndChangeCheck()) onChange();
        }

/*
        public static int Toolbar(int index, string[] strings, Action<int> action)
        {
            var newindex = GUILayout.Toolbar(index, new[] {"Data", "Configuration"});
            if (index != newindex) action(newindex);
            return newindex;
        }
*/

        public static T Assign<T>(ref T nullable, Func<T> valueProvider) where T : class => nullable ?? (nullable = valueProvider());

        public static void ScrollView(ref Vector2 scrollPosition, Action action)
        {
            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);
            action();
            EditorGUILayout.EndScrollView();
        }

        public static Texture2D Texture1X1(ref Texture2D texture, Func<Color> getter)
        {
            if (texture != null) return texture;
            texture = Texture1X1(getter());
            return texture;
        }

        public static Texture2D Texture1X1(Color color)
        {
            var texture = new Texture2D(1, 1, TextureFormat.ARGB32, false);
            texture.SetPixel(0, 0, color);
            texture.Apply(false);
            return texture;
        }

        public static void RunWithProgressBar(Action action, Action finished, Action success, Action<Exception, string> failure, BGWindowWithAttenuation window)
        {
            if (window != null) window.Attenuate = true;

            var step = -1;

            void ActionFunction()
            {
                step++;
                switch (step)
                {
                    case 0:
                        //let the window redraw
                        break;
                    case 1:
                        EditorUtility.DisplayProgressBar("Please wait", "", .1f);
                        break;
                    case 2:
                    {
                        Exception exception = null;

                        try
                        {
                            action();
                        }
                        catch (ExitGUIException)
                        {
                            //ignore
                        }
                        catch (Exception e)
                        {
                            exception = e;
                            Debug.LogException(e);
                        }
                        finally
                        {
                            if (window != null) window.Attenuate = false;
                            EditorUtility.ClearProgressBar();
                            EditorApplication.update -= ActionFunction;
                        }

                        try
                        {
                            finished?.Invoke();
                        }
                        catch (ExitGUIException)
                        {
                            //ignore
                        }

                        try
                        {
                            if (exception == null)
                            {
                                success?.Invoke();
                            }
                            else
                            {
                                failure?.Invoke(exception, GetMessage(exception));
                            }
                        }
                        catch (ExitGUIException)
                        {
                            //ignore
                        }

                        break;
                    }
                }
            }

            EditorApplication.update += ActionFunction;
        }

        public static string GenerateEntityName(BGMetaEntity meta, string baseName = null)
        {
            if (meta.EmptyName) return null;
            // var set = new HashSet<string>();
            // var count = meta.CountEntities;
            var basicName = string.IsNullOrEmpty(baseName) ? meta.Name : baseName;
            // if (count == 0) return basicName + 0;
            // meta.ForEachEntity(entity => set.Add(entity.Name));

            string result;
            var i = 0L;
            while (true)
            {
                result = basicName + i++;
                if (meta.GetEntity(result) == null) break;
            }

            // set.Clear();
            return result;
        }

        public static void CopyToClipboard(string value) => EditorGUIUtility.systemCopyBuffer = value;

        public static string GetClipboardValue() => EditorGUIUtility.systemCopyBuffer;

        public static void InvokeDelayed(int steps, Action action, Action<Exception, string> failure)
        {
            EditorApplication.CallbackFunction callback = null;
            var currentStep = 0;
            callback = () =>
            {
                currentStep++;
                if (steps > currentStep) return;

                try
                {
                    action();
                }
                catch (ExitGUIException)
                {
                    //ignore
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                    if (failure != null)
                        try
                        {
                            failure(e, GetMessage(e));
                        }
                        catch (ExitGUIException)
                        {
                            //ignore
                        }
                }
                finally
                {
                    EditorApplication.update -= callback;
                }
            };

            EditorApplication.update += callback;
        }

        public static string GetMessage(Exception exception)
        {
            var message = exception.Message;
            if (!(exception is TargetInvocationException) || exception.InnerException == null) return message;

            message = exception.InnerException.Message;
            if (exception.InnerException.InnerException != null) message = exception.InnerException.InnerException.Message;

            return message;
        }

        public static string GetEntityName(BGEntity entity)
        {
            var meta = entity.Meta;
            if (!IsMetaHasCustomNameField(meta))
            {
                var name = entity.Name;
                return !string.IsNullOrEmpty(name) ? name : "#" + entity.Index;
            }

            var entityName = entity.Get<string>(BGSettingsEditor.Model.GetNameFieldId(meta.Id));
            return !string.IsNullOrEmpty(entityName) ? entityName : "#" + entity.Index;
        }

        public static bool IsMetaHasCustomNameField(BGMetaEntity meta)
        {
            var fieldNameId = BGSettingsEditor.Model.GetNameFieldId(meta.Id);
            if (fieldNameId.IsEmpty) return false;
            var field = meta.GetField(fieldNameId, false);
            return field != null && field.ValueType == typeof(string);
        }

        public static void ExitGui()
        {
            ResetHotControl();
            GUIUtility.ExitGUI();
        }

        public static void ResetHotControl()
        {
            GUIUtility.hotControl = 0;
            GUIUtility.keyboardControl = 0;
        }

        public static void WindowLayout(string titleName, Action action)
        {
            UniformStyle(() =>
            {
                if (titleName != null)
                    Horizontal(BGStyle.WindowTitle, () =>
                    {
                        EditorGUILayout.LabelField(GUIContent.none, BGStyle.Logo, GetOptions(BGEditorUtility.MinRowHeight, BGEditorUtility.MinRowHeight));
                        GUILayout.Space(2);
                        var headerStyle = new GUIStyle
                        {
                            fontSize = 13,
                            fontStyle = FontStyle.Bold,
                            alignment = TextAnchor.MiddleLeft,
                            normal =
                            {
                                textColor = Color.white
                            }
                        };
                        EditorGUILayout.LabelField(titleName, headerStyle, GUILayout.Height(BGEditorUtility.MinRowHeight));
                    }, GUILayout.Height(BGEditorUtility.MinRowHeight));

                Vertical(BGStyle.Pane, action);
            });
        }

        //return the number of processed assets
        public static int ForEachAssetOfType(Type type, Action<Object> action)
        {
            var guids = AssetDatabase.FindAssets("t:" + type.FullName);
            if (guids == null || guids.Length == 0) return 0;

            var count = 0;
            foreach (var guid in guids)
            {
                var assetPath = AssetDatabase.GUIDToAssetPath(guid);
                if (string.IsNullOrEmpty(assetPath)) continue;

                var asset = AssetDatabase.LoadAssetAtPath(assetPath, type);
                if (asset == null) continue;
                count++;
                action(asset);
            }

            return count;
        }

        public static void Log(string log)
        {
            var logStyle = new GUIStyle
            {
                richText = true,
                clipping = TextClipping.Overflow,
                stretchHeight = true
            };
            if (BGStyle.GuiSkin == BGGuiSkin.Dark) logStyle.normal.textColor = new Color(.77f, .77f, .77f, 1);
            Vertical(BGStyle.Pane, () =>
            {
                var textSize = logStyle.CalcSize(new GUIContent(log));
                EditorGUILayout.SelectableLabel(log, logStyle, GUILayout.ExpandHeight(true), GUILayout.MinWidth(textSize.x), GUILayout.MinHeight(textSize.y));
                //                            EditorGUILayout.TextArea(Model.Log, logStyle, GUILayout.ExpandHeight(true));
            }, GUILayout.ExpandHeight(true));
        }

        public static void HelpBox(string message, MessageType info)
        {
            var helpStyle = EditorStyles.helpBox;
            var oldTextColor = helpStyle.normal.textColor;
            var oldBackground = helpStyle.normal.background;
            try
            {
                helpStyle.normal.textColor = BGStyle.Editor_HelpBox.normal.textColor;
                helpStyle.normal.background = BGStyle.Editor_HelpBox.normal.background;

                EditorGUILayout.HelpBox(message, info);
            }
            finally
            {
                helpStyle.normal.textColor = oldTextColor;
                helpStyle.normal.background = oldBackground;
            }
        }

        public static Texture GetTexture(ref Texture texture, Color color)
        {
            if (texture != null) return texture;
            texture = Texture1X1(color);
            return texture;
        }

        public class EditorFloatingEffect
        {
            private const float DefaultDuration = .3f;
            private const float AnimationOffset = -20;
            private static Texture2D redTexture;

            private static Texture2D RedTexture => Texture1X1(ref redTexture, () => new Color(0.35f, 0.73f, 0.82f));
            public event Action OnFinish;

            private readonly float duration;
            private EditorWindow window;

            private float effectStarted = -1;
            private Vector2 position;
            private string message;
            public bool Error;

            public string Message
            {
                set => message = value;
            }

            public bool Active => effectStarted >= 0;

            public float Elapsed => Time.realtimeSinceStartup - effectStarted;

            public EditorWindow Window
            {
                get => window;
                set => window = value;
            }


            public EditorFloatingEffect(EditorWindow window, string message, float duration = DefaultDuration)
            {
                this.window = window;
                this.message = message;
                this.duration = duration;
            }

            public void Start(Vector2 position)
            {
                this.position = position;
                effectStarted = Time.realtimeSinceStartup;
            }

            public bool Process()
            {
                if (effectStarted < 0) return false;
                if (duration + effectStarted < Time.realtimeSinceStartup)
                {
                    effectStarted = -1;
                    OnFinish?.Invoke();
                    return false;
                }

                Vector2 pos;
                if (Error) pos = new Vector2(position.x - AnimationOffset * Mathf.Sin(Elapsed * 10), position.y);
                else pos = new Vector2(position.x, Mathf.Lerp(position.y, position.y + AnimationOffset, Elapsed / duration));


                var style = BGStyle.Pane;
                if (Error)
                    style = new GUIStyle(style)
                    {
                        fontStyle = FontStyle.Bold,
                        normal =
                        {
                            textColor = Color.white,
                            background = RedTexture
                        }
                    };
                var size = style.CalcSize(new GUIContent(message));
                var rect = new Rect(pos, new Vector2(size.x, size.y));
                GUI.Box(rect, message, style);
                window.Repaint();
                return true;
            }
        }

        public static void ResetKeyboardControl()
        {
            GUIUtility.keyboardControl = 0;
            GUI.FocusControl("");
//            if(BGRepoWindow.Active)BGRepoWindow.Instance.Repaint();
        }

        public static bool RemoveButton(BGFieldViewContext fieldContext)
        {
            var buttonPressed = GUILayout.Button("", fieldContext.Last ? BGStyle.ButtonBackground : BGStyle.ButtonBackgroundLB, fieldContext.Options);
            if (EventIsRepaint)
            {
                var lastRect = GUILayoutUtility.GetLastRect();
                GUI.DrawTexture(new Rect(lastRect.x + 6, lastRect.y + 4, 10, 10), BGBinaryResources.BGRemoveIcon.Texture);
            }

            return buttonPressed;
        }

        public const int MinColumnWidth = 16;

        public static void ButtonWithPreview(BGFieldViewContext fieldContext, out Rect buttonRect, Action button, Action<Rect> showValue)
        {
            float previewRectSize;
            if (fieldContext.Height > fieldContext.Width - MinColumnWidth) previewRectSize = fieldContext.Width - MinColumnWidth;
            else previewRectSize = fieldContext.Height;

            //Button
            fieldContext.WithWidthHeight(fieldContext.Width - previewRectSize, fieldContext.Height, button);

            //Preview
            buttonRect = GUILayoutUtility.GetLastRect();
            var rect = GUILayoutUtility.GetRect(previewRectSize, previewRectSize, GetOptions(previewRectSize, previewRectSize));
            showValue(rect);
        }

        public static void ButtonWithPreviewAndChoser(BGFieldViewContext fieldContext, out Rect buttonRect, Action button, Action<Rect> showValue,
            Action additionalGui)
        {
            if (fieldContext.Width < MinColumnWidth + MinRowHeight + MinRowHeight)
                //no additional GUI
                ButtonWithPreview(fieldContext, out buttonRect, button, showValue);
            else
            {
                float previewRectSize;
                if (fieldContext.Height > fieldContext.Width - MinColumnWidth - MinRowHeight)
                    previewRectSize = fieldContext.Width - MinColumnWidth - MinRowHeight;
                else previewRectSize = fieldContext.Height;

                //Button
                fieldContext.WithWidthHeight(fieldContext.Width - previewRectSize - MinRowHeight, fieldContext.Height, button);

                //additional
                additionalGui();

                //Preview
                buttonRect = GUILayoutUtility.GetLastRect();
                var rect = GUILayoutUtility.GetRect(previewRectSize, previewRectSize, GetOptions(previewRectSize, previewRectSize));
                //padding=1
                // var newRect = new Rect(rect.x + 1, rect.y + 1, rect.width - 2, rect.height - 2);
                showValue(rect);
            }
        }

        public static Rect AddPadding(Rect rect, int padding = 1)
        {
            var paddingBoth = padding + padding;
            return new Rect(rect.x + padding, rect.y + padding, rect.width - paddingBoth, rect.height - paddingBoth);
        }

        public static SerializedProperty FindProperty(Object obj, params string[] path)
        {
            if (obj == null || path == null || path.Length == 0) return null;

            var so = new SerializedObject(obj);
            var resultProperty = so.FindProperty(path[0]);
            var index = 1;
            while (resultProperty != null && index < path.Length) resultProperty = resultProperty.FindPropertyRelative(path[index++]);
            return index != path.Length ? null : resultProperty;
        }

        public static void ExitIf(bool condition, string message, params object[] parameters)
        {
            if (!condition) return;
            Exit(message, parameters);
        }

        public static void Exit(string message, params object[] parameters)
        {
            EditorUtility.DisplayDialog("Error", BGUtil.Format(message, parameters), "ok");
            ExitGui();
        }

        public static void ExitOkIf(bool condition, string message, params object[] parameters)
        {
            if (!condition) return;
            ExitOk(message, parameters);
        }

        public static void ExitOk(string message, params object[] parameters)
        {
            EditorUtility.DisplayDialog("Information", BGUtil.Format(message, parameters), "ok");
            ExitGui();
        }

        public static bool ShowInfo(bool condition, string message, params object[] parameters)
        {
            if (!condition) return false;
            ShowInfo(message, parameters);
            return true;
        }

        public static void ShowInfo(string message, params object[] parameters)
        {
            EditorUtility.DisplayDialog("Information", BGUtil.Format(message, parameters), "ok");
        }

        public static FilterMode ProperFilterMode(int intFilterMode)
        {
            if (intFilterMode < 0 || intFilterMode > 2) return FilterMode.Bilinear;
            return (FilterMode)intFilterMode;
        }

        //do not remove this method, it's used by reflection!!
        public static void AssignDatabaseInstanceId(string assetPath)
        {
            var asset = AssetDatabase.LoadAssetAtPath<Object>(assetPath);
            if (asset != null) BGRepo.DefaultRepoAssetId = asset.GetInstanceID();
        }

        public static Rect Fit(Rect rect, Vector2 vector2)
        {
            if (vector2.x == 0 || vector2.y == 0) return rect;
            var widthOver = rect.width < vector2.x;
            var heightOver = rect.height < vector2.y;

            switch (widthOver)
            {
                //this is not correct but it does not matter (aspect ratio is ignored)
                case true when heightOver:
                    return rect;
                case true:
                {
                    var ratio = rect.width / vector2.x;
                    return new Rect(rect.x, rect.y + (rect.height - rect.height * ratio * .5f), rect.width, rect.height * ratio);
                }
            }

            if (heightOver)
            {
                var ratio = rect.height / vector2.y;
                return new Rect(rect.x + (rect.width - rect.width * ratio * .5f), rect.y, rect.width * ratio, rect.height);
            }

            var widthDelta = rect.width - vector2.x;
            var heightDelta = rect.height - vector2.y;


            return new Rect(rect.x + widthDelta * .5f, rect.y + heightDelta * .5f, rect.width - widthDelta, rect.height - heightDelta);
        }

        public static void WithLabel(string label, Action action)
        {
            Horizontal(() =>
            {
                GUILayout.Label(label, BGStyle.Editor_label, GUILayout.Width(EditorGUIUtility.labelWidth));
                action();
            });
        }

        public static void ShowWindowWithPosition(EditorWindow window, string key, float width, float height)
        {
            var size = new Vector2(width, height);
            var savePopupPosition = BGEditorPrefs.SavePopupPosition;
            var lastPos = savePopupPosition ? BGEditorPrefs.GetVector2(key, new Vector2(-1000001, -1000001)) : Vector2.zero;
            if (!savePopupPosition || lastPos.x < -1000000)
            {
                //default
                window.ShowAsDropDown(new Rect(GUIUtility.GUIToScreenPoint(Event.current.mousePosition), new Vector2(2, 2)), size);
            }
            else
            {
                //with saved position
                window.position = new Rect(lastPos, size);
                window.ShowAsDropDown(new Rect(lastPos.x, lastPos.y, 2, 2), size);
                window.position = new Rect(lastPos, size);
            }
        }

        public static void SaveWindowPosition(EditorWindow window, string key)
        {
            if (!BGEditorPrefs.SavePopupPosition) return;
            BGEditorPrefs.SetVector2(key, window.position.position);
        }

        public static string GetButtonText<T>(List<T> list) => GetButtonText<T>(list, t => t?.ToString() ?? "");

        public static string GetButtonText<T>(List<T> list, Func<T, string> getItemText)
        {
            if (BGUtil.IsEmpty(list)) return "No value";

            const int max = 10;
            var builder = new StringBuilder("[" + list.Count + "]: ");
            int i;
            for (i = 0; i < list.Count && i < max; i++)
            {
                if (i != 0) builder.Append(" | ");
                var value = list[i];
                var valueText = getItemText(value);
                if (string.IsNullOrEmpty(valueText)) valueText = "(no name)";
                builder.Append(valueText);
            }

            if (i >= max) builder.Append("...");

            return builder.ToString();
        }

        public static List<T> GetMenuItems<T, TK>() where T : BGMenuItemI<TK>
        {
            var result = new List<T>();
            var userMenuTypes = BGUtil.GetAllImplementations(typeof(T));
            if (BGUtil.IsEmpty(userMenuTypes)) return result;

            foreach (var userMenuType in userMenuTypes)
            {
                try
                {
                    var userMenu = (T)Activator.CreateInstance(userMenuType);
                    result.Add(userMenu);
                }
                catch (Exception e)
                {
                    Debug.Log($"Can not add user menu item using type {userMenuType.FullName} (see details below)");
                    Debug.LogException(e);
                    throw;
                }
            }

            return result;
        }

        public static void AddMenuItems<T, TK>(GenericMenu menu, bool addSeparator, TK target) where T : BGMenuItemI<TK> =>
            AddMenuItems(menu, addSeparator, GetMenuItems<T, TK>(), target);

        public static void AddMenuItems<T, TK>(GenericMenu menu, bool addSeparator, List<T> menuItems, TK target) where T : BGMenuItemI<TK>
        {
            if (BGUtil.IsEmpty(menuItems)) return;
            if (addSeparator) menu.AddSeparator("");
            foreach (var userMenu in menuItems)
            {
                if (!userMenu.IsSupported(target)) continue;
                if (userMenu.IsDisabled(target)) menu.AddDisabledItem(new GUIContent(userMenu.GetMenuName(target)));
                else menu.AddItem(new GUIContent(userMenu.GetMenuName(target)), userMenu.IsOn(target), () => userMenu.Run(target));
            }
        }

        private static readonly GUIContent FilterContent = new GUIContent("Filter", "Simple text-based filter");
        private static readonly GUIContent FilterClearContent = new GUIContent("", "Clear filter value");

        public static void SimpleFilter(ref string filterValue, int minValue = 0)
        {
            GUILayout.Label(FilterContent, BGStyle.Editor_label, GUILayout.Width(40));

            if (minValue == 0) filterValue = GUILayout.TextField(filterValue ?? "", BGStyle.Editor_textField);
            else filterValue = GUILayout.TextField(filterValue ?? "", BGStyle.Editor_textField, GUILayout.MinWidth(minValue));

            using (BGUsingEditor.DisableGUI(string.IsNullOrEmpty(filterValue)))
            {
                if (GUILayout.Button(FilterClearContent, !string.IsNullOrEmpty(filterValue) ? BGStyle.ButtonClearFilterActive : BGStyle.ButtonClearFilter, OptionsMinRect)) filterValue = null;
            }
        }

        public static void FireAnyChangeAndMarkDirtyKeysAndIndexes(BGRepo repo)
        {
            repo.ForEachMeta(meta =>
            {
                meta.ForEachKey(key => key.MarkDirty());
                meta.ForEachIndex(index => index.MarkDirty());
            });
            repo.Events.FireAnyChange();
        }

        public static bool StringsEqual(string value1, string value2)
        {
            if (string.Equals(value1, value2)) return true;
            if (value1 == null && value2 == "") return true;
            if (value1 == "" && value2 == null) return true;

            return false;
        }

        //resetting control does not work if it's not called during OnGui events
        public class ResetControl
        {
            private bool resetControlRequested;

            public void OnGui()
            {
                if (!resetControlRequested) return;
                resetControlRequested = false;
                ResetKeyboardControl();
                ResetHotControl();
            }

            public void RequestReset() => resetControlRequested = true;
        }

        public static GenericMenu GetRuntimeTypesMenu(Func<Type, bool> filter, Func<Type, bool> isSelected, Action<Type> onSelect)
        {
            var types = GetRuntimeTypes(filter);

            //sort
            var items = new List<Tuple<string, Type>>();
            foreach (var type in types)
            {
                var fullName = type.FullName;
                if (string.IsNullOrEmpty(fullName)) continue;
                var itemName = fullName;
                if (itemName.IndexOf('.') == -1) itemName = "(No namespace)/" + itemName;
                else itemName = itemName.Replace('.', '/');
                itemName = itemName.Replace("+", "[class]/");
                items.Add(new Tuple<string, Type>(itemName, type));
            }

            items.Sort((tuple, tuple1) => string.Compare(tuple.Item1, tuple1.Item1, StringComparison.Ordinal));

            //construct menu
            var menu = new GenericMenu();
            foreach (var item in items) menu.AddItem(new GUIContent(item.Item1), isSelected(item.Item2), () => onSelect(item.Item2));
            return menu;
        }

        public static List<Type> GetRuntimeTypes(Func<Type, bool> filter)
        {
            //get all runtime assemblies
            var assemblies = CompilationPipeline.GetAssemblies(AssembliesType.PlayerWithoutTestAssemblies);
            var assembliesSet = new HashSet<string>();
            foreach (var assembly in assemblies)
            {
                var assemblyName = assembly.name;
                if (assemblyName == null) continue;
                assembliesSet.Add(assemblyName);
            }

            //first option is not reliable
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                if (assembly.IsDynamic) continue;

                var assemblyName = assembly.GetName().Name;
                if (assemblyName.IndexOf("Editor", StringComparison.Ordinal) != -1) continue;
                if (!assemblyName.StartsWith("Unity.", StringComparison.Ordinal) && !assemblyName.StartsWith("UnityEngine.", StringComparison.Ordinal)) continue;
                assembliesSet.Add(assemblyName);
            }

            //get all types within runtime assemblies
            var types = BGUtil.GetTypes(type =>
            {
                var assemblyName = type.Assembly.FullName;
                var commaIndex = assemblyName.IndexOf(',');
                if (commaIndex > 0) assemblyName = assemblyName.Substring(0, commaIndex);
                return assembliesSet.Contains(assemblyName) && filter(type);
            }, false);
            return types;
        }

        public static Type GetGenericType(Type targetType, Type genericInterfaceType, int index = 0)
        {
            foreach (var interfaceType in targetType.GetInterfaces())
            {
                if (!interfaceType.IsGenericType || interfaceType.GetGenericTypeDefinition() != genericInterfaceType) continue;
                return interfaceType.GetGenericArguments()[index];
            }

            return null;
        }
        public static Type Find(List<Tuple<Type,Type>> type2Validator, Type key)
        {
            return (from tuple in type2Validator where tuple.Item1.IsAssignableFrom(key) select tuple.Item2).FirstOrDefault();
        }

    }
}