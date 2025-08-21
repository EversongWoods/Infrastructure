/*
<copyright file="BGNewFieldManager.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    [Obfuscation(Exclude = true, ApplyToMembers = true)]
    public class BGNewFieldManager : EditorWindow
    {
        //=================================== Static fields
        private const int Width = 800;
        private const int Height = 620;

        private static BGNewFieldManager instance;
        private static string newFieldName;
        private static FieldDescription currentField;
        private static string fieldTypeFilter;

        private static BGFieldManagerA manager;
        private static BGFieldManagerA.AddHandler addHandler;

        private static string executionError;
        private static BGButtonEffect buttonEffect;
        private static bool closeRequest;
        private static BGScrollView.DefaultScrollView scrollView;

        //=================================== Non static fields
        [SerializeField] private string lastMetaId;
        private BGMetaObject lastMeta;
        private BGWindowOverlay overlay;
        
        //=================================== Properties
        public static BGFieldManagerA Manager => manager;

        public static BGFieldManagerA.AddHandler AddHandler => addHandler;

        public static FieldDescription CurrentField
        {
            get => currentField;
            set => SetCurrentField(value);
        }

        public static bool Active => instance != null;

        //=================================== Unity callbacks
        private void OnGUI()
        {
            if (overlay.BeforeGui()) return;
            
            try
            {
                BGEditorUtility.UniformStyle(() =>
                {
                    if (!CheckValid())
                    {
                        BGEditorUtility.HelpBox("Please reopen this window, because the context was lost", MessageType.Warning);
                        return;
                    }

                    if (closeRequest)
                    {
                        closeRequest = false;
                        Close();
                    }
                    else scrollView.Gui();
                });
            }
            catch (ExitGUIException)
            {
                Repaint();
                throw;
            }
        }

        private void OnEnable()
        {
            instance = this;
            if (overlay == null) overlay = new BGWindowOverlay(this);
        }

        private void OnDestroy()
        {
            instance = null;
            overlay = null;
            buttonEffect?.Dispose();
            buttonEffect = null;
        }

        //=================================== Overlay

        public static void EnteredEditMode()
        {
            if (!Active) return;
            instance.overlay.State = BGWindowOverlay.WindowState.None;
            instance.Repaint();
        }

        public static void EnteredPlayMode()
        {
            if (!Active) return;
            instance.overlay.State = BGWindowOverlay.WindowState.None;
            BGEditorUtility.InvokeDelayed(3, instance.Repaint, null);
            // instance.Repaint();
        }

        public static void ExitingEditMode()
        {
            if (!Active) return;
            instance.overlay.State = BGWindowOverlay.WindowState.EnteringPlayMode;
            instance.Repaint();
        }

        public static void ExitingPlayMode()
        {
            if (!Active) return;
            instance.overlay.State = BGWindowOverlay.WindowState.EnteringEditMode;
            instance.Repaint();
        }

        //=================================== Methods

        private bool CheckValid()
        {
            if (!BGRepo.Ok) return false;
            if (scrollView != null && lastMeta?.IsDeleted == false) return true;

            if (!BGId.TryParse(lastMetaId, out var metaId)) return false;
            BGMetaObject meta = BGRepo.I.GetMeta(metaId);
            if (meta == null) meta = BGRepo.I.GetView(metaId);
            if (meta == null) return false;

            Init(meta);
            return true;
        }

        public static void Open(BGMetaObject meta)
        {
            var window = GetWindow<BGNewFieldManager>(!BGEditorPrefs.NewFieldInRegularWindow, null, true);

            window.Init(meta);

            if (BGEditorPrefs.NewFieldInRegularWindow) window.Show();
            else
            {
                var screenPoint = GUIUtility.GUIToScreenPoint(Event.current.mousePosition);
                window.ShowAsDropDown(new Rect(screenPoint.x, screenPoint.y, 2, 2), new Vector2(Width, Height));
            }
        }

        private void Init(BGMetaObject metaToSelect)
        {
            titleContent = new GUIContent("Add a field");
            executionError = null;
            lastMeta = metaToSelect;
            lastMetaId = metaToSelect.Id.ToString();

            Func<Type, bool> filter = null;
            BGMetaEntity meta;
            switch (metaToSelect)
            {
                case BGMetaEntity m:
                {
                    if (BGLocalizationEditorUglyHacks.IsLocalization(m)) throw new Exception("Unsupported meta type " + m.GetType().FullName);
                    meta = m;
                    break;
                }
                case BGMetaView view:
                {
                    meta = view.DelegateMeta;
                    filter = BGMetaView.IsFieldTypeSupported;
                    break;
                }
                default:
                    throw new Exception("Unsupported meta type " + metaToSelect.GetType().FullName);
            }

            if (filter != null && currentField?.FieldType != null && !filter(currentField.FieldType)) currentField = null;

            var folders = GetFieldDescriptors(filter);
            var maxWidth = 10f;
            foreach (var folder in folders)
            {
                var folderWidth = BGStyle.TableBack.CalcSize(new GUIContent(folder.Name)).x;
                if (folderWidth > maxWidth) maxWidth = folderWidth;
            }

            var transferFocus = new BGTableFocusController.TransferFocus();
            var regular = BGEditorPrefs.NewFieldInRegularWindow;
            scrollView = new BGScrollView.DefaultScrollView(() =>
            {
                BGEditorUtility.Vertical(() =>
                {
                    BGEditorUtility.Horizontal(() =>
                    {
                        const int panelSeparator = 2;
                        BGEditorUtility.Vertical(() =>
                        {
                            BGEditorUtility.Horizontal(() =>
                            {
                                GUILayout.Label("Main parameters", BGStyle.TableName);
                                using (BGUsingEditor.DisableGUI(!regular))
                                {
                                    BGEditorUtility.Label("Meta: ");
                                    if (BGEditorUtility.Button(meta.Name))
                                    {
                                        var list = new MetaList(meta);
                                        const int height = 400;
                                        list.HeightProvider = () => height;
                                        BGPopup.Popup("Select meta", 300, height, popup =>
                                        {
                                            if (list.OnSelect == null)
                                            {
                                                list.OnSelect = m =>
                                                {
                                                    popup.Close();
                                                    Init(m);
                                                };
                                            }

                                            list.Gui();
                                        });
                                    }
                                }

                                GUILayout.FlexibleSpace();
                            });
                            BGEditorUtility.Vertical(BGStyle.TableBack, () =>
                            {
                                using (BGUsingEditor.LabelWidth(50))
                                {
                                    transferFocus.Start();
                                    var newFieldNameUpdated = EditorGUILayout.TextField("Name", newFieldName, BGStyle.Editor_textField);
                                    if (!string.Equals(newFieldNameUpdated, newFieldName))
                                    {
                                        newFieldName = newFieldNameUpdated;
                                        executionError = null;
                                    }

                                    transferFocus.End();

                                    BGEditorUtility.Horizontal(() =>
                                    {
                                        GUILayout.Label("Type", BGStyle.Editor_label, GUILayout.Width(50));
                                        var typeStyle = currentField == null ? new GUIStyle(BGStyle.Editor_label) { normal = { textColor = Color.red } } : BGStyle.Editor_label;
                                        var typeLabel = currentField == null ? "None [Select field type below ↓]" : currentField.Name;
                                        GUILayout.Label(typeLabel, typeStyle);
                                    });
                                    BGEditorUtility.Horizontal(() =>
                                    {
                                        var filterStyle = string.IsNullOrEmpty(fieldTypeFilter) ? BGStyle.Editor_label : new GUIStyle(BGStyle.Editor_label) { normal = { textColor = Color.red } };
                                        GUILayout.Label(new GUIContent("Field type filter", "This filter allows to filter out field types below by their names"),
                                            filterStyle, GUILayout.Width(100));
                                        var newFilter = EditorGUILayout.TextField(fieldTypeFilter, BGStyle.Editor_textField, GUILayout.ExpandWidth(true));
                                        if (!string.Equals(newFilter, fieldTypeFilter))
                                        {
                                            fieldTypeFilter = newFilter;
                                            GUIUtility.ExitGUI();
                                        }

                                        using (BGUsingEditor.DisableGUI(string.IsNullOrEmpty(fieldTypeFilter)))
                                        {
                                            if (BGEditorUtility.Button("Clear", 60))
                                            {
                                                ResetFilter();
                                                BGEditorUtility.ExitGui();
                                            }
                                        }

                                        GUILayout.FlexibleSpace();
                                    });
                                }
                            });
                        }, GUILayout.Width(Width * 2 / 5 - panelSeparator / 2));
                        GUILayout.Space(panelSeparator);
                        BGEditorUtility.Vertical(() =>
                        {
                            BGEditorUtility.Horizontal(() =>
                            {
                                GUILayout.FlexibleSpace();
                                if (BGEditorUtility.Button(new GUIContent("Switch to " + (regular ? "dropdown" : "regular"),
                                        "Switch window from regular to dropdown and vice versa"))) CloseAndSwitchTo(!regular, () => Open(meta));

                                GUILayout.Label("Additional parameters", BGStyle.TableName);
                            });
                            BGEditorUtility.Vertical(BGStyle.TableBack, () =>
                            {
                                if (manager != null && addHandler != null && addHandler.HasGUI && currentField != null)
                                {
                                    EditorGUI.BeginChangeCheck();
                                    addHandler.OnGui(meta, currentField.FieldType);
                                    if (EditorGUI.EndChangeCheck()) executionError = null;
                                }
                                else GUILayout.Label("", BGStyle.Editor_label);
                            });
                        }, GUILayout.Width(Width * 3 / 5 - panelSeparator / 2));
                    });
                    BGEditorUtility.Horizontal(() =>
                    {
                        string error;
                        if (executionError != null) error = executionError;
                        else
                        {
                            error = BGMetaObject.CheckName(newFieldName) ?? BGUtil.CheckNameForNewMetaObject(newFieldName);
                            if (error == null)
                            {
                                if (meta.HasField(newFieldName)) error = $"Field with name '{newFieldName}' already exists";
                                else if (currentField == null) error = "Field type is not selected";
                            }
                        }

                        if (error != null) GUILayout.Label(error, BGStyle.Attention);
                        else GUILayout.FlexibleSpace();
                        using (BGUsingEditor.DisableGUI(error != null || manager == null))
                        {
                            bool pressed = false, close = false;
                            if (GUILayout.Button("Add & Continue", BGStyle.Button, GUILayout.Width(100))) pressed = true;
                            buttonEffect?.Process(ref buttonEffect, 0, GUILayoutUtility.GetLastRect());
                            if (GUILayout.Button("Add & Close", BGStyle.Button, GUILayout.Width(80))) pressed = close = true;
                            if (pressed)
                                try
                                {
                                    if (addHandler != null) addHandler.AddField(meta, newFieldName, currentField.FieldType);
                                    else BGUtil.Create<BGField>(currentField.FieldType, false, meta, newFieldName);
                                    if (BGRepoWindow.Active) BGRepoWindow.Instance.TabbedView.PaneConfig.Rebuild(meta);
                                    if (close) closeRequest = true;
                                    else
                                    {
                                        buttonEffect?.Dispose();
                                        buttonEffect = new BGButtonEffect(instance, 0);
                                        BGRepoWindow.RepaintInstance();
                                    }
                                }
                                catch (Exception e)
                                {
                                    if (e is ExitGUIException) throw;
                                    executionError = BGEditorUtility.GetMessage(e);
                                    Debug.LogException(e);
                                }
                        }
                    });
                    GUILayout.Space(1);


                    for (var i = 0; i < folders.Count; i += 1)
                        ShowFolder(folders[i], maxWidth, currentField, field =>
                        {
                            executionError = null;
                            SetCurrentField(field);
                            Event.current.Use();
                            BGEditorUtility.ExitGui();
                        });

                    GUILayout.FlexibleSpace();
                });
            }, false, false);
        }

        private void CloseAndSwitchTo(bool regular, Action action)
        {
            BGEditorPrefs.NewFieldInRegularWindow = regular;
            Close();
            action();
        }

        public static void ResetFilter() => fieldTypeFilter = "";

        private static void SetCurrentField(FieldDescription field)
        {
            if (field == null)
            {
                manager = null;
                addHandler = null;
                currentField = null;
            }
            else
            {
                manager = BGFieldManagerA.GetManager(field.FieldType);
                addHandler = manager.GetAddHandler();
                currentField = field;
            }
        }

        public static List<FolderWithFieldsDescription> GetFieldDescriptors(Func<Type, bool> filter = null)
        {
            //get addable field types
            var name2Folder = new Dictionary<string, FolderWithFieldsDescription>();
            var checkUniqueNameset = new HashSet<string>();
            BGField.FieldTypes.ForEach(type =>
            {
                if (!BGUtil.HasAttribute<BGField.FieldDescriptor>(type, false)) return;
                var fieldDescriptor = BGEditorUtility.GetAttribute<BGField.FieldDescriptor>(type);
                if (string.IsNullOrEmpty(fieldDescriptor.Name)) return;
                if (!string.IsNullOrEmpty(fieldDescriptor.DeprecatedNote)) return;
                if (filter != null && !filter(type)) return;

                var displayName = fieldDescriptor.Name; //BGAttribute.GetName(type);
                if (!checkUniqueNameset.Add(displayName)) throw new BGException("Display name ($) for field ($) is not unique", displayName, type.FullName);

                var folderName = fieldDescriptor.Folder ?? "";
                if (!name2Folder.TryGetValue(folderName, out var folder))
                {
                    folder = new FolderWithFieldsDescription(folderName);
                    name2Folder.Add(folderName, folder);
                }

                folder.Fields.Add(new FieldDescription(displayName, type, fieldDescriptor.ManagerType));
            });
            var folders = name2Folder.Values.ToList();
            folders.Sort((f1, f2) => string.CompareOrdinal(f1.Name, f2.Name));
            return folders;
        }

        // private static void ShowSpacer() => GUILayout.Space(Width / 3);

        public static void ShowFolder(FolderWithFieldsDescription folder, float folderWidth, FieldDescription cField, Action<FieldDescription> onSelect)
        {
            var filterOn = !string.IsNullOrEmpty(fieldTypeFilter);
            if (filterOn)
                //no field, complying to filter
                if (folder.Fields.All(description => !ComplyToFilter(description)))
                    return;

            BGEditorUtility.Horizontal(() =>
            {
                var height = GUILayout.Height(BGEditorUtility.MinRowHeight);
                var folderNameStyle = BGStyle.TableBack;

                GUILayout.Label("", folderNameStyle, GUILayout.Width(folderWidth), height);
                var folderRect = GUILayoutUtility.GetLastRect();
                var widthCursor = folderWidth;
                var rows = 1;
                foreach (var field in folder.Fields)
                {
                    if (filterOn && !ComplyToFilter(field)) continue;

                    var width = BGStyle.CellButtonNoValueLB.CalcSize(new GUIContent(field.Name)).x;
                    var newCursor = widthCursor + width;
                    if (newCursor > Width)
                    {
                        rows++;
                        GUILayout.Label("", BGStyle.CellNoValue, GUILayout.Width(Width - widthCursor), height);
                        EditorGUILayout.EndHorizontal();
                        EditorGUILayout.BeginHorizontal();
                        // GUILayout.Label("", BGStyle.TableBack, GUILayout.Width(folderWidth));
                        GUILayout.Label("", folderNameStyle, GUILayout.Width(folderWidth), height);
                        widthCursor = folderWidth + width;
                    }
                    else widthCursor = newCursor;

                    var current = cField != null && string.Equals(field.Name, cField.Name);
                    var fieldStyle = BGStyle.CellLB;
                    if (current) fieldStyle = BGStyle.CellSelected;
                    GUILayout.Label(field.Name, fieldStyle, GUILayout.Width(width), height);

                    var lastRect = GUILayoutUtility.GetLastRect();
                    EditorGUIUtility.AddCursorRect(lastRect, MouseCursor.Link);
                    if (Event.current.type == EventType.MouseDown && lastRect.Contains(Event.current.mousePosition) && currentField != field)
                    {
                        onSelect(field);
                    }
                }

                if (widthCursor < Width) GUILayout.Label("", BGStyle.CellNoValue, GUILayout.Width(Width - widthCursor), height);

                folderRect.height = BGEditorUtility.MinRowHeight * rows;
                GUI.Label(folderRect, folder.Name, folderNameStyle);
            });
        }

        private static bool ComplyToFilter(FieldDescription description) => description.Name.IndexOf(fieldTypeFilter, StringComparison.OrdinalIgnoreCase) != -1;


        public class FolderWithFieldsDescription
        {
            public readonly string Name;
            public readonly List<FieldDescription> Fields = new List<FieldDescription>();

            public FolderWithFieldsDescription(string name) => Name = name;
        }

        public class FieldDescription
        {
            public readonly string Name;
            public readonly Type FieldType;

            public readonly string ManagerType;
            // public string DeprecationNote;

            public FieldDescription(string name, Type fieldType, string managerType)
            {
                Name = name;
                FieldType = fieldType;
                ManagerType = managerType;
            }
        }

        private class MetaList : BGListView<BGMetaObject>
        {
            private readonly List<BGMetaObject> result = new List<BGMetaObject>();
            private string filter;
            private readonly BGTableFocusController.TransferFocus focus = new BGTableFocusController.TransferFocus();

            public MetaList(BGMetaEntity selected) : base("Metas", null, selected)
            {
                Provider = () =>
                {
                    result.Clear();
                    BGRepo.I.ForEachMeta(meta => result.Add(meta), m =>
                    {
                        if (!string.IsNullOrEmpty(filter) && m.Name.IndexOf(filter) == -1) return false;
                        return !BGLocalizationEditorUglyHacks.IsLocalization(m);
                    });
                    BGRepo.I.ForEachView(view => result.Add(view), m => string.IsNullOrEmpty(filter) || m.Name.IndexOf(filter) != -1);
                    return result;
                };
            }

            public override void Gui()
            {
                using (BGUsingEditor.LabelWidth(60)) focus.Transfer(() => BGEditorUtility.TextField("Filter", filter, s => filter = s));
                base.Gui();
            }
        }
    }
}