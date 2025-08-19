/*
<copyright file="BGTableView.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;

using UnityEditor;

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGTableView<T> : BGView //where T : BGObjectI
    {
        public const int MinWidth = 40;
        private static readonly List<Rect> TempRects = new List<Rect>();


        //columns
        protected readonly List<Column> columns = new List<Column>();

        protected readonly List<BGFieldViewContext> contexts = new List<BGFieldViewContext>();

        //resizing
        protected readonly BGTableViewResizer<T> widthResizer = new BGTableViewResizer<T>();
        protected readonly BGTableViewHeightResizer<T> heightResizer = new BGTableViewHeightResizer<T>();

        //add callback
        public Action OnAdd;
        protected GUIStyle onAddStyle;
        protected GUIContent onAddContent = new GUIContent("", "Press to add");

        public string name;

        protected int CurrentRow = -1;

        //data provider
        public Func<List<T>> Provider;

        protected bool UseScrollView;
        private readonly BGScrollView scrollView = new BGScrollView();

        protected bool VerticalTab;

        protected virtual float RowHeight => BGEditorUtility.MinRowHeight;

        protected bool RowHeightAdjustmentSupported => SetRowHeight != null;

        protected Action<float> SetRowHeight;


        public BGTableView(string name, Func<List<T>> provider)
        {
            this.name = name;
            Provider = provider;
        }


        protected void Clear()
        {
            columns.Clear();
            contexts.Clear();
        }


        public void Add(Column column)
        {
            columns.Add(column);
            var context = new BGFieldViewContext(column.GetWidth(), RowHeight, 0, 1);
            if (column.SetWidth != null)
            {
                var setWidth = column.SetWidth;
                column.SetWidth = w =>
                {
                    context.Set(w, RowHeight);
                    setWidth(w);
                };
            }

            contexts.Add(context);
        }

        public void Delete(int column)
        {
            columns.RemoveAt(column);
            contexts.RemoveAt(column);
        }
        public void Delete(Column column) => Delete(columns.IndexOf(column));

        public Column GetColumn(int index) => columns[index];

        public Column FindColumn(Predicate<Column> filter)
        {
            for (var i = 0; i < ColumnCount; i++)
            {
                var column = GetColumn(i);
                if (filter == null || filter(column)) return column;
            }

            return null;
        }

        public int ColumnCount => columns.Count;

        public override void Gui()
        {
            if (UseScrollView) scrollView.Gui(ShowData, false, false);
            else ShowData();
        }

        private void ShowData()
        {
            //----------header
            if (name != null)
                BGEditorUtility.Horizontal(() =>
                {
                    GUILayout.Label(name, BGStyle.TableName);
                    OnHeaderDraw();
                    GUILayout.FlexibleSpace();
                });


            AdditionalHeader();

            //----------column headers
            BGEditorUtility.Horizontal(() =>
            {
                TempRects.Clear();

                //headers
                var headerClicked = -1;
                var addHandlerAdded = false;
                for (var i = 0; i < columns.Count; i++)
                {
                    var column = columns[i];
                    if (column.IsHidden != null && column.IsHidden())
                    {
                        TempRects.Add(new Rect());
                        continue;
                    }

                    var columnWidth = column.Width;

                    var context = contexts[i];
                    context.ColumnIndex = i;
                    context.ColumnsCount = columns.Count;
                    if (Math.Abs(context.Width - columnWidth) > 0.1) context.Set(columnWidth, context.Height);

                    if (!addHandlerAdded && OnAdd != null)
                    {
                        addHandlerAdded = true;
                        if (GUILayout.Button(onAddContent, onAddStyle ?? BGStyle.ButtonAdd))
                            BGEditorUtility.CatchException(() =>
                            {
                                OnAdd();
                                AfterAdd();
                            });
                        columnWidth = columnWidth - BGEditorUtility.MinRowHeight;
                    }

                    if (columnWidth > 0)
                    {
                        var content = new GUIContent(GetHeader(column.Name, column.Width), column.Tooltip?.Invoke());

                        GUILayout.Label(content, GetTableHeaderStyle(i), BGEditorUtility.GetOptions(columnWidth, BGEditorUtility.MinRowHeight));
                        var lastRect = GUILayoutUtility.GetLastRect();
                        OnHeaderDraw(i, lastRect);
                        column.OnHeaderDraw?.Invoke(lastRect);

                        if (Event.current.type == EventType.MouseDown && lastRect.Contains(Event.current.mousePosition)) headerClicked = i;
                    }

                    TempRects.Add(GUILayoutUtility.GetLastRect());
                }

                //resizer
                var resizerConsumedEvent = false;
                if (RowHeightAdjustmentSupported) heightResizer.Start(RowHeight);
                for (var i = 0; i < columns.Count; i++)
                {
                    var column = columns[i];
                    if (column.IsHidden != null && column.IsHidden()) continue;

                    //resize height
                    if (RowHeightAdjustmentSupported) resizerConsumedEvent = heightResizer.Process(AdjustRowHeight, TempRects[i]) || resizerConsumedEvent;

                    if (column.IsServiceColumn || column.SetWidth == null) continue;

                    //resize width
                    resizerConsumedEvent = widthResizer.Process(columns[i], TempRects[i]) || resizerConsumedEvent;
                }

                if (headerClicked >= 0 && !resizerConsumedEvent) OnHeaderClick(headerClicked);

                TempRects.Clear();
            });

            //data
            var data = Provider();
            if (data != null)
            {
                BeforeShowData();
                ShowTheData(data);
                AfterShowData();
            }

            for (var i = 0; i < columns.Count; i++)
            {
                var column = columns[i];
                if (column.OnComplete == null) continue;
                if (column.IsHidden != null && column.IsHidden()) continue;
                column.OnComplete();
            }
        }

        protected virtual void OnHeaderDraw()
        {
        }

        protected void AdjustRowHeight(float height)
        {
            foreach (var context in contexts) context.Set(context.Width, height);
            SetRowHeight(height);
        }

        protected virtual void ShowTheData(List<T> data)
        {
            //regular table 
            for (var row = 0; row < data.Count; row++)
            {
                CurrentRow = row;
                var entity = data[row];
                EntityStarted(entity);
                BGEditorUtility.Horizontal(() =>
                {
                    for (var col = 0; col < columns.Count; col++)
                    {
                        var column = columns[col];
                        if (column.IsHidden != null && column.IsHidden()) continue;
                        var fieldViewContext = contexts[col];

                        var columnIsDisabled = column.IsDisabled != null && column.IsDisabled(entity);
                        using (BGUsingEditor.DisableGUI(columnIsDisabled))
                        {
                            if (column.UseGuiMethod) column.OnGui(entity, fieldViewContext);
                            else column.Gui(entity, fieldViewContext);
                        }
                    }

                    GUILayout.FlexibleSpace();
                });
                EntityFinished(entity);
            }
        }


        protected virtual void BeforeShowData()
        {
        }

        protected virtual void AfterShowData()
        {
        }

        protected virtual void AfterAdd()
        {
        }

        protected virtual void OnHeaderClick(int index)
        {
        }

        protected virtual void OnHeaderDraw(int index, Rect rect)
        {
        }

        protected virtual GUIStyle GetTableHeaderStyle(int index)
        {
            return index == columns.Count - 1 ? BGStyle.CellHeader : BGStyle.CellHeaderLTB;
        }

        protected virtual void AdditionalHeader()
        {
        }

        protected virtual void EntityStarted(T entity)
        {
        }

        protected virtual void EntityFinished(T entity)
        {
        }

        protected static float CalcWidth(string text)
        {
            return GUI.skin.label.CalcSize(new GUIContent(text)).x;
        }

        protected string GetHeader(string columnName, float columnWidth)
        {
            if (CalcWidth(columnName) <= columnWidth) return columnName;
            var name = columnName;

            while (CalcWidth(name) > columnWidth)
            {
                name = name.Substring(0, name.Length - 1);
                if (name.Length == 0) break;
            }

            return name;
        }


        public class Column
        {
            public float Width
            {
                get => GetWidth?.Invoke() ?? 100;
                set => SetWidth?.Invoke(value);
            }

            public string Name;
            public Action<T, BGFieldViewContext> Gui;
            public Func<float> GetWidth;
            public Action<float> SetWidth;
            public Action<Rect> OnHeaderDraw;
            public bool IsServiceColumn;

            public Predicate<T> IsDisabled;
            public Func<bool> IsHidden;
            public Func<string> Tooltip;
            public Action OnComplete;
            public bool UseGuiMethod;
            private List<Action<T, BGFieldViewContext>> postActions;

            public Column(string name)
            {
                Name = name;
            }

            public void AddGui(Action<T, BGFieldViewContext> gui)
            {
                if (UseGuiMethod)
                {
                    postActions = postActions ?? new List<Action<T, BGFieldViewContext>>();
                    postActions.Add(gui);
                }
                else
                {
                    if (Gui == null) Gui = gui;
                    else
                    {
                        var oldGui = Gui;
                        Gui = (t, context) =>
                        {
                            oldGui(t, context);
                            gui(t, context);
                        };
                    }
                }
            }

            public virtual void OnGui(T row, BGFieldViewContext context)
            {
                if (postActions != null)
                    foreach (var postAction in postActions)
                        postAction(row, context);
            }
        }

        public class ColumnWithType<TField> : Column
        {
            private Func<T, TField> Getter;
            public Action<T, TField> Setter;
            public Func<TField, BGFieldViewContext, TField> Edit;

            public ColumnWithType(string name, Func<T, TField> getter, Action<T, TField> setter = null) : base(name)
            {
                Getter = getter;
                Setter = setter;

                Gui = (obj, context) =>
                {
                    using (BGUsingEditor.DisableGUI(Setter == null))
                    {
                        var val = Getter(obj);
                        var newVal = Edit(val, context);
                        if (Setter != null && !Equals(val, newVal)) Setter(obj, newVal);
                    }
                };
            }
        }

        protected class ColumnString : ColumnWithType<string>
        {
            public bool IsDelayed;

            public ColumnString(string name, Func<T, string> getter, Action<T, string> setter = null) : base(name, getter, setter)
            {
                Edit = (val, context) =>
                {
                    var style = context.ColumnIndex == context.ColumnsCount - 1 ? BGStyle.Cell : BGStyle.CellLB;
                    return IsDelayed
                        ? EditorGUILayout.DelayedTextField(val, style, context.Options)
                        : EditorGUILayout.TextField(val, style, context.Options);
                };
            }
        }

        protected class ColumnId : ColumnWithType<BGId>
        {
            //            private GUIContent copyContent;

            public ColumnId(string name, Func<T, BGId> getter) : base(name, getter)
            {
                Edit = (val, context) =>
                {
                    //                    BGEditorUtility.Assign(ref copyContent, () => new GUIContent("", "Copy Id to clipboard"));

                    var oldEnabled = GUI.enabled;
                    GUI.enabled = true;

                    if (GUILayout.Button(new GUIContent(val.ToString(), "Copy Id to clipboard"), BGStyle.CellButtonLB, context.Options)) BGEditorUtility.CopyToClipboard(val.ToString());

                    /*
                    var style = context.ColumnIndex == context.ColumnsCount - 1 ? BGStyle.Cell : BGStyle.CellLB;
                    GUILayout.Label(val.ToString(), style, context.Options);
                    var lastRect = GUILayoutUtility.GetLastRect();
                    if (GUI.Button(new Rect(lastRect) {x = lastRect.xMax - 21, width = 21, height = 19, y = lastRect.y + 1}, copyContent, BGStyle.Copy))
                        BGEditorUtility.CopyToClipboard(val.ToString());
*/

                    GUI.enabled = oldEnabled;

                    return val;
                };
            }
        }

        protected class ColumnBool : ColumnWithType<bool>
        {
            public ColumnBool(string name, Func<T, bool> getter, Action<T, bool> setter = null) : base(name, getter, setter)
            {
                Edit = (val, context) =>
                {
                    var style = context.ColumnIndex == context.ColumnsCount - 1 ? BGStyle.CellToggle : BGStyle.CellToggleLB;
                    return EditorGUI.Toggle(GUILayoutUtility.GetRect(Width, BGEditorUtility.MinRowHeight, style, GUILayout.Width(Width)), val, style);
                    //                    return EditorGUILayout.Toggle(value, guiStyle, GUILayout.Width(GetWidth()));
                };
            }
        }

        protected class ColumnInt : ColumnWithType<int>
        {
            public ColumnInt(string name, Func<T, int> getter, Action<T, int> setter = null) : base(name, getter, setter)
            {
                Name = name;
                Gui = (obj, context) =>
                {
                    var value = getter(obj);
                    var style = context.ColumnIndex == context.ColumnsCount - 1 ? BGStyle.Cell : BGStyle.CellLB;
                    if (setter != null)
                    {
                        var newValue = EditorGUILayout.IntField(value, style, context.Options);
                        if (value != newValue) setter(obj, newValue);
                    }
                    else GUILayout.Label("" + value, style, context.Options);
                };
            }
        }


        protected class ColumnWithButton : Column
        {
            public Action BeforeGui;
            public Action AfterGui;

            public ColumnWithButton(string name, Func<GUIStyle> styleProvider, Func<T, string> getter, Action<T> action) : base(name)
            {
                Gui = (obj, context) =>
                {
                    BeforeGui?.Invoke();
                    var value = getter(obj);

                    if (!GUILayout.Button(value ?? "", styleProvider(), context.Options)) return;
                    action(obj);
                    AfterGui?.Invoke();
                };
            }
        }

        public abstract class ColumnIdWithMenu : ColumnWithType<BGId>, BGIdColumnI
        {
            private readonly Dictionary<BGId, Rect> id2ButtonRect = new Dictionary<BGId, Rect>();
            protected readonly BGMetaEntity Meta;

            private GUIContent copyContent;
            protected bool RemoveHotControlRequest;
            private readonly BGEditorUtility.EditorFloatingEffect effect = new BGEditorUtility.EditorFloatingEffect(BGRepoWindow.Instance, "Id is copied!");

            public Func<bool> IsGuiEnabled;

            public ColumnIdWithMenu(BGMetaEntity meta) : base("Id", model => ((BGObjectI)model).Id)
            {
                GetWidth = () => 300f;
                Meta = meta;
                Edit = (val, context) =>
                {
                    BGEditorUtility.Assign(ref copyContent, () => new GUIContent("", "Press LeftMouse to open menu\n" +
                                                                                     "OR Press LeftControl to Copy Id to clipboard"));

                    if (RemoveHotControlRequest)
                    {
                        BGEditorUtility.ResetHotControl();
                        RemoveHotControlRequest = false;
                    }

                    var oldEnabled = GUI.enabled;
                    GUI.enabled = true;

                    //                    GUILayout.Label(val.ToString(), BGStyle.Cell, context.Options);
                    //                    var lastRect = GUILayoutUtility.GetLastRect();
                    var lastRect = GUILayoutUtility.GetRect(context.Width, context.Height, GUILayout.Width(context.Width), GUILayout.Height(context.Height));

                    var menuButtonRect = new Rect(lastRect) { x = lastRect.xMax - BGEditorUtility.MinRowHeight, width = BGEditorUtility.MinRowHeight, height = context.Height, y = lastRect.y };
                    var buttonRect = new Rect(lastRect) { width = context.Width - BGEditorUtility.MinRowHeight };
                    var buttonContent = new GUIContent(val.ToString(), Tooltip);
                    if (ShowButton(buttonRect, buttonContent, meta, val, context))
                    {
                        BGEditorUtility.CopyToClipboard(val.ToString());
                        effect.Start(new Vector2(Event.current.mousePosition.x, lastRect.y));
                    }

                    switch (Event.current.type)
                    {
                        case EventType.Repaint:
                            id2ButtonRect[val] = menuButtonRect;
                            break;
                    }

                    GUI.enabled = IsGuiEnabled == null || IsGuiEnabled();
                    if (GUI.Button(menuButtonRect, copyContent, BGStyle.Menu))
                    {
                        var menu = new GenericMenu();
                        var currentMousePosition = Event.current.mousePosition;
                        var mousePos = GUIUtility.GUIToScreenPoint(currentMousePosition);

                        //copy id
                        menu.AddItem(new GUIContent("Copy id to clipboard (shortcut=LeftControl)"), false, data =>
                        {
                            BGEditorUtility.CopyToClipboard(val.ToString());
                            effect.Start(currentMousePosition);
                        }, null);

                        menu.AddSeparator("");

                        AddMenuItems(val, mousePos, menu);

                        menu.ShowAsContext();
                    }
                    else if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.LeftControl)
                        if (id2ButtonRect[val].Contains(Event.current.mousePosition))
                        {
                            //copy id
                            BGEditorUtility.CopyToClipboard(val.ToString());
                            effect.Start(new Vector2(Event.current.mousePosition.x, lastRect.y));
                        }

                    GUI.enabled = oldEnabled;

                    return val;
                };
                OnComplete = () => effect.Process();
            }

            protected virtual string Tooltip => "Press to copy id value to clipboard";

            protected virtual bool ShowButton(Rect buttonRect, GUIContent buttonContent, BGMetaEntity metaEntity, BGId val, BGFieldViewContext fieldViewContext)
            {
                return GUI.Button(buttonRect, buttonContent, BGStyle.CellButtonLB);
            }


            protected abstract void AddMenuItems(BGId val, Vector2 mousePos, GenericMenu menu);
        }
    }

    internal interface BGIdColumnI
    {
    }
}