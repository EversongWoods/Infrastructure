/*
<copyright file="BGBindersTable.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGBindersTable<T> where T : BGDBA
    {
        protected readonly List<Column> columns = new List<Column>();

        protected static GUIStyle ErrorStyle => new GUIStyle(BGStyle.CellLB)
        {
            normal =
            {
                textColor = Color.red
            }
        };


        protected readonly BGDataBinderBatchGo batchBinder;
        private readonly string header;
        private readonly Func<List<T>> provider;

        private static Texture gameObjectIcon;
        private GUIStyle tableHeaderStyle;
        private GUIStyle dropAreaStyle;

        private readonly float targetWidthRatio;

        // get { return EditorGUIUtility.currentViewWidth - 19; }
        private float TotalWidth => EditorGUIUtility.currentViewWidth - BGEditorUtility.MinRowHeight - 2;

        protected BGBindersTable(string header, BGDataBinderBatchGo binder, Func<List<T>> provider, float targetRatio = .2f)
        {
            this.header = header;
            this.batchBinder = binder;
            this.provider = provider;
            targetWidthRatio = targetRatio;
            AddColumns();
        }

        private void AddColumns()
        {
            //Delete
            columns.Add(new Column(BGEditorUtility.MinRowHeight, "D", "Press button to remove item", (i, binder, options) =>
            {
                if (GUILayout.Button("", BGStyle.RemoveNullableLB, options))
                    BGEditorUtility.Confirm("Delete the binder?", () =>
                    {
                        Undo.RecordObject(batchBinder, "binder deleted");
                        Delete((T)binder);
                    });
            }));

            //Error
            columns.Add(new Column(BGEditorUtility.MinRowHeight, "E", "Is there any error in parameters", (i, binder, options) =>
            {
                var myBinder = provider()[i];
                var error = myBinder.Error;
                if (error == null) GUILayout.Label("", BGStyle.CellLB, options);
                else GUILayout.Label(new GUIContent(BGBinaryResources.BGNotValid.Texture, error), BGStyle.CellLB, options);
//                    if (Event.current.type == EventType.Repaint) GUI.DrawTexture(GUILayoutUtility.GetLastRect(),BGStyle.GetTexture(BGStyle.Name.NotValid));
            }));

            //GameObject
            columns.Add(new Column(.2f, "GO", "Target GameObject. Drag GameObject from scene to change it", (i, binder, options) =>
            {
                GameObjectField(batchBinder, binder,
                    options, () =>
                    {
                        Undo.RecordObject(batchBinder, "GO change");
                        ClearTargets((T)binder);
                    }
                );
            }));

            //Select GameObject
            columns.Add(new Column(BGEditorUtility.MinRowHeight, "S", "Select Target GameObject", (i, binder, options) =>
            {
                var value = binder.TargetGameObject;
                if (value == null) GUILayout.Label("", BGStyle.CellLB, options);
                else
                {
                    if (GUILayout.Button("S", BGStyle.CellButtonLB, options)) Selection.activeGameObject = value;
                }
            }));


            //Include private
            columns.Add(new Column(BGEditorUtility.MinRowHeight, "P", "Include private fields/properties", (i, binder, options) =>
            {
                var isPrivate = binder.IncludePrivate;
                if (isPrivate != GUILayout.Toggle(isPrivate, "", BGStyle.CellToggleLB, options))
                {
                    Undo.RecordObject(batchBinder, "isPrivate change");
                    binder.IncludePrivate = !isPrivate;
                }
            }));

            //target
            columns.Add(new Column(targetWidthRatio, "Target", "Target field/property", (i, binder, options) =>
            {
                var valueType = GetValueType((T)binder);
                var targetGo = binder.TargetGameObject;

                if (targetGo == null) GUILayout.Label("No GameObject", ErrorStyle, options);
                else if (valueType == null) GUILayout.Label("Choose field", ErrorStyle, options);
                else
                {
                    // targets
                    var member = binder.TargetAsMember;
                    var noValue = member == null;
                    if (GUILayout.Button(noValue ? new GUIContent("[None]") : new GUIContent(binder.TargetAsString, binder.TargetAsString),
                        noValue ? BGStyle.CellButtonInvalidLB : BGStyle.CellButtonLB, options))
                    {
                        var myTargets = TargetsFromItem(binder);
                        myTargets.ShowAsDropDownMenu(option =>
                        {
                            Undo.RecordObject(batchBinder, "target change");
                            if (option == null) ClearTargets((T)binder);
                            else
                            {
                                binder.TargetComponent = option.Component;
                                binder.TargetFieldName = option.Field;
                                binder.IsTargetProperty = option.IsProperty;
                                CopyPath(option, binder.Path);
                            }
                        });
                    }
                }
            }));

            AddColumnsInternal(.8f - targetWidthRatio);

            //Live update
            columns.Add(new Column(BGEditorUtility.MinRowHeight, "L", "Turn LiveUpdate on. Live update trace field value and inject it again in case of any change", (i, binder, options) =>
            {
                using (BGUsingEditor.DisableGUI(Application.isPlaying))
                {
                    var isLiveUpdate = binder.LiveUpdate;
                    if (isLiveUpdate != GUILayout.Toggle(isLiveUpdate, "", BGStyle.CellToggle, options))
                    {
                        Undo.RecordObject(batchBinder, "liveUpdate change");
                        binder.LiveUpdate = !isLiveUpdate;
                    }
                }
            }));
        }

        private void CopyPath(BGEditorDataBinderTargets.TargetOption option, List<BGDataBinderGoA.PathItem> path)
        {
            var optionPath = option.Path;
            path.Clear();
            if (optionPath != null) path.AddRange(optionPath);
        }

        public static void GameObjectField(BGDataBinderBatchGo batchBinder, BGDBA binder, GUILayoutOption[] options, Action changed)
        {
            var value = binder.TargetGameObject;

            BGEditorUtility.Assign(ref gameObjectIcon, () =>
            {
                var content = EditorGUIUtility.IconContent("GameObject Icon");
                return content?.image;
            });

            if (value != null)
            {
                if (GUILayout.Button(new GUIContent(value.name, gameObjectIcon), new GUIStyle(BGStyle.CellButtonLB)
                {
                    imagePosition = ImagePosition.ImageLeft
                }, options)) EditorGUIUtility.PingObject(value);
            }
            else GUILayout.Label("No GameObject", ErrorStyle, options);

            BGEditorUtility.DragArea<GameObject>(GUILayoutUtility.GetLastRect(), go =>
            {
                BGEditorUtility.ExitIf(BGUtil.IsPrefab(go), "Prefabs are not allowed");
                Undo.RecordObject(batchBinder, "GO change");
                binder.TargetGameObject = go;
                if (changed == null) return;
                try
                {
                    changed();
                }
                catch (ExitGUIException)
                {
                    //ignore
                }
            });
        }

        protected abstract Type GetValueType(T binder);

        private static BGEditorDataBinderTargets TargetsFromItem(BGDBA item)
        {
            Type targetType;
            switch (item)
            {
                case BGDBField dbField:
                    targetType = dbField.FieldType;
                    break;
                case BGDBGraph dbGraph:
                    targetType = dbGraph.TargetType;
                    break;
                case BGDBTemplate dbTemplate:
                    targetType = typeof(string);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(item));
            }


            var myTarget = new BGEditorDataBinderTargets();
            myTarget.Update(
                item.TargetGameObject,
                targetType,
                item.IncludePrivate,
                item.TargetComponent,
                item.TargetFieldName,
                item.Path);
            return myTarget;
        }

        public void Gui()
        {
            var totalWidth = TotalWidth;
            var availableWidth = totalWidth;

            BGEditorUtility.Horizontal(() =>
            {
                BGEditorUtility.Assign(ref tableHeaderStyle, () => new GUIStyle(BGStyle.TableName) { fixedWidth = 0, fixedHeight = 18 });
                GUILayout.Label(header, tableHeaderStyle, BGEditorUtility.GetOptions(160, 18));
                GUILayout.Space(4);
                AddItemDragNDrop();
            });


            //calc available width;
            foreach (var column in columns)
            {
                if (column.Width <= 0) continue;
                availableWidth -= column.Width;
            }

            var options = new List<GUILayoutOption[]>();
            BGEditorUtility.Horizontal(() =>
            {
                for (var i = 0; i < columns.Count; i++)
                {
                    var column = columns[i];
                    var guiOptions = BGEditorUtility.GetOptions(column.Width > 0 ? column.Width : column.WidthRatio * availableWidth, BGEditorUtility.MinRowHeight);
                    options.Add(guiOptions);
                    GUILayout.Label(column.Header, i == columns.Count - 1 ? BGStyle.CellHeader : BGStyle.CellHeaderLTB, guiOptions);
                }
            });

            var items = provider();
            var showingResults = batchBinder.ShowResults;
            for (var i = 0; i < items.Count; i++)
            {
                var item = items[i];
                BGEditorUtility.Horizontal(() =>
                {
                    for (var j = 0; j < columns.Count; j++)
                    {
                        var column = columns[j];
                        column.ItemGui(i, item, options[j]);
                    }
                });

                if (showingResults)
                {
                    var error = item.Error;
                    if (error != null) GUILayout.Label(error, ErrorStyle, BGEditorUtility.GetOptions(totalWidth, BGEditorUtility.MinRowHeight));
                    else ShowResult(item, totalWidth);
                }
            }
        }

        protected abstract void ShowResult(T item, float totalWidth);
        protected abstract void AddColumnsInternal(float availableSpace);

        public void AddItemDragNDrop()
        {
            BGEditorUtility.Assign(ref dropAreaStyle, () => new GUIStyle(BGStyle.TableName) { fixedWidth = 0, stretchWidth = true });

            //area
            var dropArea = GUILayoutUtility.GetRect(0, 16, GUILayout.ExpandWidth(true));
            GUI.Box(dropArea, "", dropAreaStyle);

            //caption
            var captionTexture = BGBinaryResources.BGDragHere.Texture;

            var captionArea = new Rect(dropArea);
            if (captionArea.width > captionTexture.width)
            {
                var delta = captionArea.width - captionTexture.width;
                captionArea.x += delta * .5f;
                captionArea.width = captionTexture.width;
            }

            GUI.DrawTexture(captionArea, captionTexture);

            BGEditorUtility.DragArea<GameObject>(dropArea, go =>
            {
                BGEditorUtility.ExitIf(BGUtil.IsPrefab(go), "Prefabs are not allowed");
                Undo.RecordObject(batchBinder, "binder added");
                var binder = Add();
                binder.TargetGameObject = go;
            });
        }

        protected abstract T Add();
        protected abstract void Delete(T binder);

        /*
        protected virtual void ClearItemValues(SerializedProperty item)
        {
            item.FindPropertyRelative(P_TargetComponent).objectReferenceValue = null;
            item.FindPropertyRelative(P_TargetFieldName).stringValue = null;
            item.FindPropertyRelative(P_IsTargetProperty).boolValue = false;
            item.FindPropertyRelative(P_IncludePrivate).boolValue = false;
            item.FindPropertyRelative(P_LiveUpdate).boolValue = false;
            item.FindPropertyRelative(P_Path).arraySize = 0;
        }
        */

        protected virtual void ClearAll(T item)
        {
            item.IncludePrivate = false;
            item.LiveUpdate = false;
            ClearTargets(item);
        }

        protected void ClearTargets(T item)
        {
            item.TargetComponent = null;
            item.TargetFieldName = null;
            item.IsTargetProperty = false;
            item.Path.Clear();
        }

        protected class Column
        {
            private readonly GUIContent header;
            private readonly float widthRatio;
            private readonly int width;
            public Action<int, BGDBA, GUILayoutOption[]> ItemGui;

            public GUIContent Header => header;

            public float WidthRatio => widthRatio;

            public int Width => width;

            private Column(string name, string tooltip, Action<int, BGDBA, GUILayoutOption[]> ItemGui)
            {
                header = new GUIContent(name, tooltip);
                this.ItemGui = ItemGui;
            }

            public Column(float widthRatio, string name, string tooltip, Action<int, BGDBA, GUILayoutOption[]> ItemGui) : this(name, tooltip, ItemGui)
            {
                this.widthRatio = widthRatio;
            }

            public Column(int width, string name, string tooltip, Action<int, BGDBA, GUILayoutOption[]> ItemGui) : this(name, tooltip, ItemGui)
            {
                this.width = width;
            }
        }
    }
}