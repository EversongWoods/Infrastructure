/*
<copyright file="BGTableEntities.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public abstract partial class BGTableEntities : BGTableView<BGEntity>,
            BGRepoGuiState.Statable,
            BGEntityViewContext.ViewSource,
            // BGEntitySelection.EntitySelectionProvider,
            BGTableFocusController.FocusOwner
        // where T : BGMetaEntity
    {
        internal const string IdColumnName = "Id";
        internal const string ValidColumnName = "Ok";
        internal const string IndexColumnName = "#";
        internal const string DeleteColumnName = "D";
        internal const string SelectedColumnName = "S";

        internal const string ProtectEditColumnName = "E";
        private static readonly List<Rect> TempRects = new List<Rect>();

        private static List<BGEntityTool> tools;

        private static List<BGEntityTool> Tools
        {
            get
            {
                if (tools != null) return tools;
                tools = new List<BGEntityTool>();
                var toolTypes = BGUtil.GetAllSubTypes(typeof(BGEntityTool));
                foreach (var toolType in toolTypes)
                    try
                    {
                        var tool = Activator.CreateInstance(toolType) as BGEntityTool;
                        if (tool == null) continue;
                        tools.Add(tool);
                    }
                    catch
                    {
                        //ignore
                    }

                return tools;
            }
        }

        private static Texture2D whiteTexture;

        private static Texture2D WhiteTexture
        {
            get
            {
                if (whiteTexture != null) return whiteTexture;
                whiteTexture = Texture2D.whiteTexture;
                return whiteTexture;
            }
        }

        private static Texture2D blackTexture;

        private static Texture2D BlackTexture
        {
            get
            {
                if (blackTexture != null) return blackTexture;
                blackTexture = Texture2D.blackTexture;
                return blackTexture;
            }
        }


        protected readonly BGTableEntityRowHighlighter rowHighLighter = new BGTableEntityRowHighlighter();
        private BGTableShortCutsController shortCutsController;

        public readonly BGEntityViewContext Context;
        private List<BGEntity> allEntities = new List<BGEntity>();
        public BGMetaEntity Meta;
        private BGEntityFilter entityFilter;
        private BGEntityDeltaFilter entityDeltaFilter;
        private BGTableEntitiesSetting settingsGui;
        internal BGPager<BGEntity> pager;
        private BGEntitySelection entitySelection;
        private BGEntityTableSorter sorter;
        private BGEntityTextFilter textFilter;
        private BGCachedEntityProvider cachedProvider;
        private BGTableFocusController focusController = new BGTableFocusController();
        private BGVirtualTableViewPort viewPort;

        protected BGDataProtectionUI dataProtectionUi;


        private bool onlyNotValid;
        private bool filterEnabled;

        // private GUIContent batchAddContent;
        // private GUIContent batchDeleteContent;
        // private GUIContent batchWriteContent;

        protected bool BatchNotAllowed;
        protected bool SettingsNotAllowed;

        private readonly GUIContent toolsContent = new GUIContent("", "Utility tools");

        //these are used to monitor changes
        private bool onAnyChange;
        private bool onAnyChangeIgnore;
        private int entitiesCount;
        private bool sortFieldValueChanged;
        private BGId lastChangedFieldId;
        private BGId lastEditRequestEntityId;
        private BGId lastEditRequestFieldId;

        private bool resetRequested;

        private Rect? addButtonRect;

        private bool SortFieldChanged => !lastChangedFieldId.IsEmpty && lastChangedFieldId == sorter.SortFieldId;

        private bool DeltaFilterOnWithRemoveState => entityDeltaFilter.On && entityDeltaFilter.State == BGEntityDeltaFilter.DeltaFilterEnum.Removed;

        public BGEntitySelection EntitySelection => entitySelection;

        protected override float RowHeight => BGSettingsEditor.Model.GetRowHeight(Meta.Id);

        public BGTableFocusController FocusController => focusController;

        public BGEntityFilter EntityFilter => entityFilter;

        public BGEntityDeltaFilter EntityDeltaFilter => entityDeltaFilter;

        public BGEntityTextFilter TextFilter => textFilter;

        public bool FilterEnabled => filterEnabled;


        private readonly BGScrollView dataScrollView = new BGScrollView();

        protected BGTableEntities(BGMetaEntity meta, BGEntityViewContext context) : base(meta.Name, null)
        {
            Context = context;
            AssignToContext();
            Meta = meta;
            UseScrollView = false;
            Init();
        }

        protected void Init()
        {
            //data protection
            var modding = Meta.Repo.Addons.Get<BGAddonModding>();
            BGModdingRepoProtection repoProtection = null;
            if (modding != null && modding.EnableCellProtection) repoProtection = modding.RepoProtection;
            dataProtectionUi = new BGDataProtectionUI(Meta, repoProtection, () => deltaOn, () => resetRequested = true);

            //filter
            entityFilter = new BGEntityFilter(Meta);
            filterEnabled = BGSettingsEditor.Model.GetFilterEnabled(Meta.Id);
            if (filterEnabled) entityFilter.Execute(false);

            //delta
            entityDeltaFilter = new BGEntityDeltaFilter(Meta, MarkDataDirty);

            //settings
            settingsGui = new BGTableEntitiesSetting(Meta, Reset);

            //sorting
            sorter = new BGEntityTableSorter(Meta);
            sorter.SortFieldValueChanged += SortFieldValueChanged;

            //selection
            entitySelection = new BGEntitySelection(Meta);
            rowHighLighter.Selection = entitySelection;
            rowHighLighter.ViewSource = this;

            //tab key direction
            VerticalTab = BGEditorPrefs.VerticalTab;

            //scroll
            dataScrollView.OnChange += BGEditorUtility.ResetKeyboardControl;

            //view port
            viewPort = new BGVirtualTableViewPort(dataScrollView, BGEditorUtility.ResetKeyboardControl);

            //quick filter
            textFilter = new BGEntityTextFilter(Meta, textFilter?.Value);
            textFilter.FilterChanged += MarkDataDirty;

            //height resizer
            SetRowHeight = val => BGSettingsEditor.Model.SetRowHeight(Meta.Id, val);

            //copy paste
            shortCutsController = BGEditorPrefs.DisableCopyPasteMode ? null : new BGTableShortCutsController(dataProtectionUi);

            //pager
            pager = new BGPager<BGEntity>(() => Meta.CountEntities, pager)
            {
                SizeGetter = () => BGSettingsEditor.Model.EntityPagerSize,
                SizeSetter = size =>
                {
                    BGSettingsEditor.Model.EntityPagerSize = size;
                    BGSettingsEditor.FireChange();
                }
            };
            pager.StateChanged += MarkDataDirty;

            //provider
            cachedProvider = new BGCachedEntityProvider(() =>
            {
                var data = FilteredEntitiesWithoutPager;
                data = pager.Filter(data);
                return data;
            });
            Provider = cachedProvider.Provide;
            entitySelection.DataChanged += MarkDataDirty;
            entityFilter.DataChanged += () =>
            {
                MarkDataDirty();
                BGRepoWindow.Instance.Repaint();
            };
            sorter.SortChanged += MarkDataDirty;
            AddColumns();


            //we need this call because pager GUI is invoked before provider and it gives wrong total size for 1st frame, resulting in GUI jerking
            cachedProvider.Provide();

            AttachListeners();
        }

        private List<BGEntity> FilteredEntitiesWithoutPager
        {
            get
            {
                var data = filterEnabled ? entityFilter.Entities : Meta.EntitiesToList(allEntities);

                data = textFilter.Filter(data);

                Filter(data);

                entityDeltaFilter.Filter(data);

                if (onlyNotValid) data = data.FindAll(entity => !BGValidation.IsEntityValid(entity)).ToList();

                if (!filterEnabled) data = sorter.Sort(data);
                return data;
            }
        }

        //================================================================================================
        //                                              Main methods
        //================================================================================================

        public virtual void Filter(List<BGEntity> data)
        {
        }

        public override void Reset()
        {
            rowHighLighter?.Reset();
            VerticalTab = BGEditorPrefs.VerticalTab;
            // AddColumns();
            resetRequested = true;
            BGRepoWindow.Instance.Repaint();
        }

        public override void Dispose()
        {
            base.Dispose();
            DetachListeners();
            sorter.Dispose();
        }

        public override void Gui()
        {
            if (Meta != null && Meta.IsDeleted)
            {
                Meta = BGRepo.I[Meta.Id];
                if (Meta == null)
                {
                    BGEditorUtility.HelpBox("Please, refresh the view (can not find meta)", MessageType.Warning);
                    return;
                }

                Init();
            }

            if (resetRequested) AddColumns();

            //highlight row
            rowHighLighter.Started();

            //copy paste
            shortCutsController?.Started();

            if (onAnyChange)
            {
                if (!sortFieldValueChanged) MarkDataDirty();
                onAnyChange = false;
            }

            //since pager is shown BEFORE table- it may result in GUI jerking, unless this call is made
            Provider();

            try
            {
                entitiesCount = Meta.CountEntities;
                onAnyChangeIgnore = true;

                EditorGUI.BeginChangeCheck();
                MyGui();
                var changed = EditorGUI.EndChangeCheck();

//                var lastChangedFieldIsSortField = !lastChangedFieldId.IsEmpty && lastChangedFieldId == sorter.SortFieldId;
                if ((changed || SortFieldChanged) && sortFieldValueChanged)
                    //sort field was changed
                    cachedProvider.SortFieldValueChanged = true;
            }
            finally
            {
                entitiesCount = Meta.CountEntities;
                onAnyChangeIgnore = false;


                sortFieldValueChanged = false;
                lastChangedFieldId = BGId.Empty;

                if (BGEditorUtility.EventIsRepaint) focusController.RowId = BGId.Empty;
            }

            if (requestRepaint && BGEditorUtility.EventIsRepaint)
            {
                requestRepaint = false;
                GUIUtility.ExitGUI();
            }
        }

        private void MyGui()
        {
            //----------header
            if (name != null)
                BGEditorUtility.Horizontal(() =>
                {
                    BGEntityNavigation.Gui(this);
                    GUILayout.Label(name, BGStyle.TableName);
                    OnHeaderDraw();
                    GUILayout.FlexibleSpace();
                    BGEntityNavigation.ProcessEffect(BGEntityNavigation.EffectOrigin.Buttons);
                });

            var forceMouseDown = Event.current.type == EventType.MouseDown;

            AdditionalHeader();

            //available space
            var window = BGRepoWindow.Instance;
            //any better method??
            var viewPortWidth = window.position.size.x - BGSettingsEditor.Model.DatabaseLeftWidth - 14;
            var viewPortHeight = window.position.size.y - 115;
            if (filterEnabled) viewPortHeight -= 50;
            addButtonRect = null;

            BGEditorUtility.Vertical(() =>
            {
                //----------column headers
                GUILayout.BeginScrollView(new Vector2(tableScrollPos.x, 0), GUIStyle.none, GUIStyle.none, GUILayout.Height(22));
                BGEditorUtility.Horizontal(() =>
                {
                    TempRects.Clear();

                    //headers
                    var offset = 0f;
                    var headerClicked = -1;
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
                        //this data is for data cells!!!! do not change
                        if (Math.Abs(context.Width - columnWidth) > 0.1) context.Set(columnWidth, context.Height);

                        if (columnWidth > 0)
                        {
                            //show column header
                            var content = new GUIContent(GetHeader(column.Name, columnWidth), column.Tooltip?.Invoke());
                            GUILayout.Label(content, GetTableHeaderStyle(i), BGEditorUtility.GetOptions(columnWidth, BGEditorUtility.MinRowHeight));

                            var lastRect = GUILayoutUtility.GetLastRect();
                            if (OnAdd != null && addButtonRect == null) addButtonRect = new Rect(lastRect) { width = BGEditorUtility.MinRowHeight };

                            OnHeaderDraw(i, lastRect);
                            column.OnHeaderDraw?.Invoke(lastRect);

                            if (
                                Event.current.type == EventType.MouseDown &&
                                lastRect.Contains(Event.current.mousePosition) &&
                                (addButtonRect == null || !addButtonRect.Value.Contains(Event.current.mousePosition))
                            ) headerClicked = i;
                        }

                        TempRects.Add(GUILayoutUtility.GetLastRect());
                    }

                    //remove shift when horizontal scrollbar is visible
                    GUILayout.Space(20);
                    // GUILayoutUtility.GetRect(20, BGEditorUtility.MinRowHeight);

                    //resizer
                    var resizerConsumedEvent = false;
                    if (RowHeightAdjustmentSupported) heightResizer.Start(RowHeight);
                    //resize height
                    if (RowHeightAdjustmentSupported)
                    {
                        var firstRect = new Rect(TempRects[0]);
                        var lastRect = new Rect(TempRects[TempRects.Count - 1]);
                        resizerConsumedEvent = heightResizer.Process(AdjustRowHeight, new Rect(firstRect.x, firstRect.y, lastRect.xMax - firstRect.x, lastRect.yMax - firstRect.y), forceMouseDown);
                    }

                    for (var i = 0; i < columns.Count; i++)
                    {
                        var column = columns[i];
                        if (column.IsHidden != null && column.IsHidden()) continue;

                        if (column.IsServiceColumn || column.SetWidth == null) continue;

                        //resize width
                        resizerConsumedEvent = widthResizer.Process(columns[i], TempRects[i]) || resizerConsumedEvent;
                    }

                    if (headerClicked >= 0 && !resizerConsumedEvent) OnHeaderClick(headerClicked);

                    TempRects.Clear();

                    // add handler
                    if (OnAdd != null && addButtonRect != null)
                        using (BGUsingEditor.DisableGUI(dataProtectionUi.IsAddDisabled(Meta.Id)))
                        {
                            if (GUI.Button(addButtonRect.Value, onAddContent, BGStyle.ButtonAdd))
                                BGEditorUtility.CatchException(() =>
                                {
                                    OnAdd();
                                    AfterAdd();
                                });
                        }
                });
                GUILayout.EndScrollView();

                //data
                var data = Provider();
                if (data != null)
                {
                    BeforeShowData();
                    ShowTheData(data, viewPortWidth, viewPortHeight);
                    AfterShowData();
                }
            }, BGEditorUtility.GetOptions(viewPortWidth, viewPortHeight + BGEditorUtility.MinRowHeight));
        }


        private void ShowTheData(List<BGEntity> data, float viewPortWidth, float viewPortHeight)
        {
            dataScrollView.Gui(() =>
            {
                viewPort.Reset(RowHeight, viewPortWidth, viewPortHeight, columns, data);
                if (BGEditorUtility.EventIsLayout) tableScrollPos = dataScrollView.Position;


                if (viewPort.spaceTop > 0) SpaceVertical(viewPort.totalWidth, viewPort.spaceTop);
                if (VerticalTab)
                    BGEditorUtility.Horizontal(() =>
                    {
                        if (viewPort.spaceLeft > 0) GUILayout.Space(viewPort.spaceLeft);

                        for (var col = viewPort.fromColumn; col < columns.Count && col < viewPort.toColumn; col++)
                        {
                            var column = columns[col];
                            if (column.IsHidden != null && column.IsHidden()) continue;

                            var fieldViewContext = contexts[col];

                            BGEditorUtility.Vertical(() =>
                            {
                                for (var row = viewPort.fromRow; row < data.Count && row < viewPort.toRow; row++)
                                {
                                    var entity = data[row];
                                    EntityStarted(entity);
                                    BGEditorUtility.Horizontal(() =>
                                    {
                                        using (BGUsingEditor.DisableGUI(column.IsDisabled != null && column.IsDisabled(entity)))
                                        {
                                            if (column.UseGuiMethod) column.OnGui(entity, fieldViewContext);
                                            else column.Gui(entity, fieldViewContext);
                                        }
                                    });
                                    EntityFinished(entity);
                                }
                            }, fieldViewContext.Options);
                        }

                        if (viewPort.spaceRight > 0) GUILayout.Space(viewPort.spaceRight);
                        else GUILayout.FlexibleSpace();
                    });
                else
                    //iterate data
                    for (var row = viewPort.fromRow; row < data.Count && row < viewPort.toRow; row++)
                    {
                        var entity = data[row];
                        EntityStarted(entity);
                        BGEditorUtility.Horizontal(() =>
                        {
                            if (viewPort.spaceLeft > 0) GUILayout.Space(viewPort.spaceLeft);
                            for (var col = viewPort.fromColumn; col < columns.Count && col < viewPort.toColumn; col++)
                            {
                                var column = columns[col];
                                if (column.IsHidden != null && column.IsHidden()) continue;

                                var fieldViewContext = contexts[col];

                                using (BGUsingEditor.DisableGUI(column.IsDisabled != null && column.IsDisabled(entity)))
                                {
                                    if (column.UseGuiMethod) column.OnGui(entity, fieldViewContext);
                                    else column.Gui(entity, fieldViewContext);
                                }
                            }

                            if (viewPort.spaceRight > 0) GUILayout.Space(viewPort.spaceRight);
                            else GUILayout.FlexibleSpace();
                        });
                        EntityFinished(entity);
                    }

                if (viewPort.spaceBottom > 0) SpaceVertical(viewPort.totalWidth, viewPort.spaceBottom);


                for (var i = 0; i < columns.Count; i++)
                {
                    var column = columns[i];
                    if (column.OnComplete == null) continue;
                    if (column.IsHidden != null && column.IsHidden()) continue;
                    column.OnComplete();
                }

                BGEntityNavigation.ProcessEffect(BGEntityNavigation.EffectOrigin.TableRelation);
            }, false, false, BGEditorUtility.GetOptions(viewPortWidth, viewPortHeight));
        }

        private static void SpaceVertical(float width, float height)
        {
            var rect = GUILayoutUtility.GetRect(width, height, BGEditorUtility.GetOptions(width, height));
            if (!BGEditorUtility.EventIsRepaint) return;
            GUI.DrawTexture(rect, BGStyle.GuiSkin == BGGuiSkin.Dark ? BlackTexture : WhiteTexture, ScaleMode.StretchToFill);
        }

        private void AttachListeners()
        {
            Meta.Repo.Events.OnAnyChange += OnAnyChange;
        }

        private void DetachListeners()
        {
            if (Meta == null || Meta.Repo == null) return;
            Meta.Repo.Events.OnAnyChange -= OnAnyChange;
        }

        private void OnAnyChange(object sender, BGEventArgsAnyChange e)
        {
            if (onAnyChangeIgnore && entitiesCount == Meta.CountEntities) return;
            onAnyChange = true;
        }

        private void SortFieldValueChanged()
        {
            sortFieldValueChanged = true;
        }

        protected abstract BGEntity NewEntity();

        //================================================================================================
        //                                              Delta
        //================================================================================================
        protected bool deltaOn;
        private BGMetaEntity deltaMeta;
        private bool deltaCurrentEntityIsAdded;
        private BGEntity deltaCurrentEntity;

        protected override void EntityStarted(BGEntity entity)
        {
            rowHighLighter.RowStarted(entity);
            if (!deltaOn) return;
            deltaCurrentEntity = entity;
            deltaCurrentEntityIsAdded = BGDeltaManager.IsAdded(entity);
        }

        protected override void EntityFinished(BGEntity entity)
        {
            rowHighLighter.RowEnded(entity);
            deltaCurrentEntity = null;
        }

        private bool deltaFilterOnWithRemoveState;
        private Vector2 tableScrollPos;
        private bool requestRepaint;

        protected override void BeforeShowData()
        {
            rowHighLighter.BeforeShowData();
            deltaFilterOnWithRemoveState = DeltaFilterOnWithRemoveState;
            if (deltaFilterOnWithRemoveState) GUI.enabled = false;
        }

        protected override void AfterShowData()
        {
            rowHighLighter.AfterShowData();
            shortCutsController?.PostProcess();
        }

        public class FieldColumnDelta : FieldColumn
        {
            private readonly BGField savedField;
            private readonly Func<bool> deltaFilterOnWithRemoveState;
            private readonly Func<bool> deltaCurrentEntityIsAdded;
            private readonly Func<BGEntity> deltaCurrentEntity;

            public FieldColumnDelta(BGEntityViewContext Context, BGField field, BGFieldManagerA editor, BGEntitySelection selection, BGDataProtectionUI dataProtection,
                BGTableShortCutsController shortCutsController,
                Func<bool> deltaFilterOnWithRemoveState, Func<bool> deltaCurrentEntityIsAdded,
                BGField savedField, Func<BGEntity> deltaCurrentEntity) : base(Context, field, editor, selection, dataProtection, shortCutsController)
            {
                this.savedField = savedField;
                this.deltaFilterOnWithRemoveState = deltaFilterOnWithRemoveState;
                this.deltaCurrentEntityIsAdded = deltaCurrentEntityIsAdded;
                this.deltaCurrentEntity = deltaCurrentEntity;
            }

            public override void OnGui(BGEntity o, BGFieldViewContext context)
            {
                using (BGUsingEditor.DisableGUI(
                        field.System && !(field is BGFieldEntityName)
                        || protectionUi.On && protectionUi.RepoProtection.IsEditDisabled(field.MetaId, field.Id, o.Id)
                    )
                )
                {
                    if (deltaFilterOnWithRemoveState())
                    {
                        //removed filter on
                        if (savedField == null) GUILayout.Label("[Can not read value]", BGStyle.Cell, context.Options);
                        else editor.Edit(entityContext, savedField, o, context);
                    }
                    else
                    {
                        if (!deltaCurrentEntityIsAdded())
                        {
                            var savedEntityIndex = -1;
                            var currentEntity = deltaCurrentEntity();
                            if (BGDeltaManager.IsChanged(field, currentEntity, savedField, ref savedEntityIndex))
                            {
                                //edit 
                                var width = context.Width;
                                context.Set(width - 22, context.Height);
                                editor.Edit(entityContext, field, o, context);
                                context.Set(width, context.Height);

                                //highlight
                                if (BGEditorUtility.EventIsRepaint)
                                {
                                    var rect = GUILayoutUtility.GetLastRect();
                                    GUI.DrawTextureWithTexCoords(rect, BGDeltaManager.TextureChanged, new Rect(0, 0, 1, 1));
                                }

                                //revert
                                var currentValue = field.ToString(currentEntity.Index);
                                var oldValue = savedField.ToString(savedEntityIndex);
                                if (GUILayout.Button(new GUIContent("", currentValue + "->" + oldValue),
                                    BGStyle.ButtonRevert, GUILayout.Width(22), GUILayout.Height(22)))
                                {
                                    field.CopyValue(savedField, currentEntity.Id, savedEntityIndex, currentEntity.Id);
                                    field.FireValueChanged(currentEntity);
                                }
                            }
                            else editor.Edit(entityContext, field, o, context);
                        }
                        else
                        {
                            //added
                            editor.Edit(entityContext, field, o, context);
                            if (BGEditorUtility.EventIsRepaint)
                            {
                                var rect = GUILayoutUtility.GetLastRect();
                                GUI.DrawTextureWithTexCoords(rect, BGDeltaManager.TextureAdded, new Rect(0, 0, 1, 1));
                            }
                        }
                    }
                }
            }
        }

        //================================================================================================
        //                                              View Source
        //================================================================================================

        public BGId LastChangedFieldId
        {
            set => lastChangedFieldId = value;
        }

        public BGId LastEditRequestEntityId
        {
            get => lastEditRequestEntityId;
            set => lastEditRequestEntityId = value;
        }

        public BGId LastEditRequestFieldId
        {
            get => lastEditRequestFieldId;
            set => lastEditRequestFieldId = value;
        }

        public void AssignToContext()
        {
            Context.Widget = this;
        }


        //================================================================================================
        //                                              Columns
        //================================================================================================

        protected virtual void AddColumns()
        {
            resetRequested = false;

            //delta
            deltaOn = BGDeltaManager.IndicatorOn;
            if (deltaOn) deltaMeta = BGDeltaManager.SavedRepo[Meta.Id];


            Clear();
            var columns = new List<Column>();

            // Id
            var idColumnWidth = BGSettingsEditor.Model.GetColumnWidthId(Meta.Id);
            var columnEntityIdWithMenu = new BGColumnEntityIdWithMenu(this, Meta, GetIdMenuOptions(), !Meta.IsManagingItsOwnEntities)
            {
                Tooltip = () => "Unique row's id",
                GetWidth = () => idColumnWidth,
                SetWidth = i =>
                {
                    idColumnWidth = i;
                    BGSettingsEditor.Model.SetColumnWidthId(Meta.Id, i);
                },
                IsGuiEnabled = () => !dataProtectionUi.PaintEnabled
            };
            columnEntityIdWithMenu.DataChanged += MarkDataDirty;
            columns.Add(columnEntityIdWithMenu);

            //selection
            columns.Add(new Column(SelectedColumnName)
            {
                IsServiceColumn = true,
                GetWidth = () => BGEditorUtility.MinRowHeight,
                Tooltip = () => "Click or Click-And-Drag over this column to select/deselect rows ",
                Gui = (entity, context) => entitySelection.ColumnGui(entity, context, context.ColumnIndex == context.ColumnsCount - 1)
            });


            // Validation column
            columns.Add(new Column(ValidColumnName)
            {
                IsServiceColumn = true,
                GetWidth = () => BGEditorUtility.MinRowHeight,
                IsHidden = () => !BGValidation.On,
                Tooltip = () => "This column shows if the row is valid or not",
                Gui = (entity, context) =>
                {
                    GUILayout.Label("", BGStyle.Cell, context.Options);
                    BGValidation.ShowEntityValid(entity.Id);
                }
            });

            // index service column
            columns.Add(new ColumnInt(IndexColumnName, entity => entity.Index)
            {
                IsServiceColumn = true,
                Tooltip = () => "Physical row index",
                GetWidth = () => Mathf.Max(BGEditorUtility.MinRowHeight, ("" + (Meta.CountEntities - 1)).Length * 10)
            });


            AddFieldsColumns(columns);

            if (dataProtectionUi.PaintEnabled)
            {
                // Paint row Delete rules
                columns.Add(new Column("D")
                {
                    IsServiceColumn = true,
                    GetWidth = () => BGEditorUtility.MinRowHeight,
                    Tooltip = () => "Paint row delete rules",
                    Gui = (entity, context) => dataProtectionUi.ProcessRowDelete(entity, context)
                });
                // Paint row edit rules
                columns.Add(new Column("E")
                {
                    IsServiceColumn = true,
                    GetWidth = () => BGEditorUtility.MinRowHeight,
                    Tooltip = () => "Paint row edit rules",
                    Gui = (entity, context) => dataProtectionUi.ProcessRowEdit(entity, context)
                });
            }
            else
            {
                // Del service column
                var deleteColumn = new ColumnWithButton(DeleteColumnName, () => deltaFilterOnWithRemoveState ? BGStyle.ButtonRevert : BGStyle.ButtonDelete,
                    entity => "", entity =>
                    {
                        if (BGEditorPrefs.DisableDeleteWarning) Delete(entity);
                        else
                        {
                            var entityName = BGEditorUtility.GetEntityName(entity);
                            BGEditorUtility.Confirm("Are you sure you want to delete entity " +
                                                    (string.IsNullOrEmpty(entityName) ? "" : "[" + entityName + "]") +
                                                    "? (You can disable this popup under Settings->Preferences->Disable warning popup on entity deleting)", () =>
                            {
                                Delete(entity);
                            });
                        }
                    })
                {
                    Tooltip = () => "Delete",
                    IsServiceColumn = true,
                    GetWidth = () => BGEditorUtility.MinRowHeight,
                    BeforeGui = () =>
                    {
                        if (deltaFilterOnWithRemoveState) GUI.enabled = true;
                    },
                    AfterGui = () =>
                    {
                        if (deltaFilterOnWithRemoveState) GUI.enabled = false;
                    },
                    IsDisabled = e => deltaOn && dataProtectionUi.IsDeleteDisabled(e.MetaId, e.Id)
                };
                columns.Add(deleteColumn);
            }

            settingsGui.ColumnOrder.Sort(columns);
            foreach (var column in columns)
            {
                Add(column);
                if (column is BGFieldColumnI) continue;
                column.AddGui((entity, context) => rowHighLighter.FieldPostProcess(entity, context, column));
            }

            MarkDataDirty();
        }

        public void MarkFilterDirty()
        {
            if (filterEnabled) entityFilter.MarkDataDirty();
        }

        private void Delete(BGEntity entity)
        {
            if (deltaFilterOnWithRemoveState)
            {
                //if delta mode is on and removed rows are shown we need to revert delete instead of removing the row
                var revertedEntity = Meta.NewEntity(entity.Id);
                BGRepoDeltaUtils.ForEachMatchingField(Meta, entity.Meta, (field, storedField) =>
                {
                    field.CopyValue(storedField, entity.Id, entity.Index, revertedEntity.Id);
                });
            }
            else
            {
                //usual delete
                entity.Delete();
                entitySelection.Update();
            }

            MarkDataDirty();
            MarkFilterDirty();
            BGEditorUtility.ResetHotControl();
//                GUIUtility.ExitGUI();
        }

        protected virtual void AddFieldsColumns(List<Column> columns)
        {
            var meta = Meta;
            var hidden = BGSettingsEditor.Model.GetHiddenFieldsList(meta.Id);

            //Fields
            meta.ForEachField(field =>
            {
                if (hidden != null && hidden.Contains(field.Id)) return;

                if (Meta.EmptyName && field is BGFieldEntityName) return;

                var editor = BGFieldManagerA.GetManager(field.GetType(), true);
                if (editor == null)
                {
                    Debug.Log(BGUtil.Format("Unable to find field editor for $ field type: field name is $", field.GetType(), field.Name));
                    return;
                }

                var fieldColumn = GetColumn(field, editor);
                AssignColumnWidthHandlers(fieldColumn, meta, field.Id);

                if (columns != null) columns.Add(fieldColumn);
                else Add(fieldColumn);
            });
        }

        protected virtual Column GetColumn(BGField field, BGFieldManagerA editor)
        {
            FieldColumn result;
            if (deltaOn)
                result = new FieldColumnDelta(Context, field, editor, entitySelection, dataProtectionUi, shortCutsController,
                    () => deltaFilterOnWithRemoveState,
                    () => deltaCurrentEntityIsAdded,
                    deltaMeta?.GetField(field.Id, false),
                    () => deltaCurrentEntity
                );
            else result = new FieldColumn(Context, field, editor, entitySelection, dataProtectionUi, shortCutsController);

            result.rowHighLighter = rowHighLighter;
            return result;
        }


        protected static void AssignColumnWidthHandlers(Column fieldColumn, BGMetaEntity meta, BGId fieldId)
        {
            var columnWidth = BGSettingsEditor.Model.GetColumnWidth(meta.Id, fieldId);
            fieldColumn.GetWidth = () => columnWidth;
            fieldColumn.SetWidth = i =>
            {
                columnWidth = i;
                BGSettingsEditor.Model.SetColumnWidth(meta.Id, fieldId, i);
            };
        }

        //================================================================================================
        //                                              Toolbar
        //================================================================================================
        private BGFoldableToolbar batchToolBar;

        private BGFoldableToolbar BatchToolBar => BGEditorUtility.Assign(ref batchToolBar,
            () => new BGFoldableToolbar(BGSettingsEditor.Model.TBBatchFolded, b =>
            {
                BGSettingsEditor.Model.TBBatchFolded = b;
                BGSettingsEditor.FireChange();
            }, () =>
            {
                using (BGUsingEditor.DisableGUI(dataProtectionUi.PaintEnabled))
                {
                    // BGEditorUtility.Assign(ref toolsContent, () => new GUIContent("", "Utility tools"));
                    if (GUILayout.Button(toolsContent, BGStyle.Tools, BGEditorUtility.OptionsMinRect))
                    {
                        var mousePos = GUIUtility.GUIToScreenPoint(Event.current.mousePosition);
                        var menu = new GenericMenu();

                        //batch insert
                        if (BatchNotAllowed || (deltaOn && dataProtectionUi.IsAddDisabled(Meta.Id))) menu.AddDisabledItem(new GUIContent("Batch insert"));
                        else
                        {
                            menu.AddItem(new GUIContent("Batch insert"), false, () =>
                            {
                                var rowsNumber = 1;
                                var atRow = Meta.CountEntities;
                                var generateName = false;
                                BGPopup.Popup("Batch insert", 300, 105, popup =>
                                {
                                    rowsNumber = EditorGUILayout.IntField("Insert (number of rows)", rowsNumber, BGStyle.Editor_textField);
                                    atRow = EditorGUILayout.IntField("At row (0" + (Meta.CountEntities > 0 ? "-" + Meta.CountEntities : "") + ")", atRow, BGStyle.Editor_textField);
                                    using (BGUsingEditor.DisableGUI(Meta.EmptyName))
                                    {
                                        generateName = EditorGUILayout.Toggle("Generate names", generateName, BGStyle.Editor_toggle);
                                    }

                                    if (BGEditorUtility.Button("Insert", 100))
                                    {
                                        BGEditorUtility.ExitIf(rowsNumber < 1, "Invalid number of rows $. It should be more than 0", rowsNumber);
                                        BGEditorUtility.ExitIf(atRow < 0 || atRow > Meta.CountEntities,
                                            "Invalid 'At row position' parameter $. It should be more or equal to 0 and less or equal than total number of rows", atRow);

                                        //add entities
                                        var count = Meta.CountEntities;
                                        for (var i = 0; i < rowsNumber; i++)
                                        {
                                            var entity = NewEntity();
                                            if (generateName) entity.Name = BGEditorUtility.GenerateEntityName(Meta);
                                        }

                                        if (atRow != count)
                                            //change places
                                            Meta.MoveEntities(count, atRow, rowsNumber);

                                        popup.Close();
                                        MarkDataDirty();
                                    }
                                }, null, () => mousePos);
                            });
                        }

                        //batch delete
                        if (BatchNotAllowed) menu.AddDisabledItem(new GUIContent("Batch delete"));
                        else
                        {
                            menu.AddItem(new GUIContent("Batch delete"), false, () =>
                            {
                                var startRow = 0;
                                var endRow = 0;
                                BGPopup.Popup("Batch delete", 300, 105, popup =>
                                {
                                    startRow = EditorGUILayout.IntField("Start row (0" + (Meta.CountEntities > 1 ? "-" + (Meta.CountEntities - 1) : "") + ")", startRow,
                                        BGStyle.Editor_textField);
                                    endRow = EditorGUILayout.IntField("End row (0" + (Meta.CountEntities > 1 ? "-" + (Meta.CountEntities - 1) : "") + ")", endRow, BGStyle.Editor_textField);
                                    if (!BGEditorUtility.Button("Delete", 100)) return;

                                    //Delete!
                                    BGEditorUtility.ExitIf(startRow < 0, "Invalid startRow $. It should be more than 0", startRow);
                                    BGEditorUtility.ExitIf(startRow >= Meta.CountEntities, "Invalid startRow $. It should be less than total number of rows $", startRow, Meta.CountEntities);
                                    BGEditorUtility.ExitIf(endRow < 0, "Invalid endRow $. It should be more than 0", endRow);
                                    BGEditorUtility.ExitIf(endRow >= Meta.CountEntities, "Invalid endRow $. It should be less than total number of rows $", endRow, Meta.CountEntities);
                                    BGEditorUtility.ExitIf(startRow > endRow, "StartRow should be less or equal to endRow");

                                    var entities = new HashSet<BGEntity>();
                                    GetRowsForBatchDelete(startRow, endRow, entities);
                                    Meta.DeleteEntities(entities);
                                    entitySelection.Update();
                                    popup.Close();
                                    MarkDataDirty();
                                    MarkFilterDirty();
                                }, null, () => mousePos);
                            });
                        }

                        //batch change
                        if (BatchNotAllowed) menu.AddDisabledItem(new GUIContent("Batch update"));
                        else menu.AddItem(new GUIContent("Batch update"), false, BGBatchUpdateWindow.OpenBatchUpdateWindow);


                        menu.AddSeparator("");
                        foreach (var tool in Tools)
                        {
                            var tool1 = tool;
                            menu.AddItem(new GUIContent(tool1.Title, tool1.Description), false, data => tool1.Open(entitySelection, Meta, Owner, mousePos), null);
                        }

                        menu.ShowAsContext();
                    }
                }

                using (BGUsingEditor.DisableGUI(SettingsNotAllowed)) settingsGui.Gui();


                if (!BGValidation.On && onlyNotValid)
                {
                    onlyNotValid = false;
                    MarkDataDirty();
                }

                using (BGUsingEditor.DisableGUI(!BGValidation.On))
                {
                    if (GUILayout.Button(new GUIContent("", BGValidation.On ? "Only not valid entities are shown" : "Turn on validation to enable this filter"),
                        onlyNotValid ? BGStyle.NotValidOnlyOn : BGStyle.NotValidOnly, BGEditorUtility.OptionsMinRect))
                    {
                        onlyNotValid = !onlyNotValid;
                        MarkDataDirty();
                    }
                }


                if (GUILayout.Button(new GUIContent("", "Enable/disable filter"), filterEnabled ? BGStyle.FilterOn : BGStyle.Filter, BGEditorUtility.OptionsMinRect))
                {
                    filterEnabled = !filterEnabled;
                    BGSettingsEditor.Model.SetFilterEnabled(Meta.Id, filterEnabled);
                    entityFilter.MarkDataDirty();
                    MarkDataDirty();
                }

                using (BGUsingEditor.DisableGUI(dataProtectionUi.PaintEnabled)) shortCutsController?.Gui();
            })
        );

        private BGFoldableToolbar selectToolBar;

        private BGFoldableToolbar SelectToolBar => BGEditorUtility.Assign(ref selectToolBar,
            () => new BGFoldableToolbar(BGSettingsEditor.Model.TBSelectFolded, b =>
            {
                BGSettingsEditor.Model.TBSelectFolded = b;
                BGSettingsEditor.FireChange();
            }, () =>
            {
                using (BGUsingEditor.DisableGUI(dataProtectionUi.PaintEnabled)) entitySelection.Gui(this);
            }));


        private BGFoldableToolbar textToolBar;

        private BGFoldableToolbar TextToolBar => BGEditorUtility.Assign(ref textToolBar,
            () => new BGFoldableToolbar(BGSettingsEditor.Model.TBFilterFolded, b =>
            {
                BGSettingsEditor.Model.TBFilterFolded = b;
                BGSettingsEditor.FireChange();
            }, () => textFilter.Gui()));


        private BGFoldableToolbar pagerToolBar;
        private BGFoldableToolbar PagerToolBar => BGEditorUtility.Assign(ref pagerToolBar, () => new BGFoldableToolbar(BGSettingsEditor.Model.TBPageFolded, b =>
        {
            BGSettingsEditor.Model.TBPageFolded = b;
            BGSettingsEditor.FireChange();
        }, () => pager.Gui()));

        protected override void AdditionalHeader()
        {
            // BGEditorUtility.Horizontal(new GUIStyle(BGStyle.TableBack) { padding = new RectOffset(0, 0, 1, 1) }, () =>
            BGEditorUtility.Horizontal(() =>
            {
                BatchToolBar.Gui();
                GUILayout.Space(3);

                SelectToolBar.Gui();
                GUILayout.Space(3);

                TextToolBar.Gui();
                GUILayout.Space(3);

                PagerToolBar.Gui();
                GUILayout.Space(3);

                entityDeltaFilter.Gui();

                dataProtectionUi.Gui();

                MoreControls();
                GUILayout.FlexibleSpace();
            });


            if (filterEnabled) entityFilter.Gui();
            // GUILayout.Space(1);
        }


        protected virtual void MoreControls()
        {
        }

        public virtual void GetRowsForBatchDelete(int startRow, int endRow, HashSet<BGEntity> entities)
        {
            for (var i = startRow; i <= endRow; i++)
            {
                var entity = Meta[i];
                if (deltaOn && dataProtectionUi.IsDeleteDisabled(entity.MetaId, entity.Id)) continue;
                entities.Add(entity);
            }
        }

        public virtual BGEntity Owner => null;

        //================================================================================================
        //                                              Misc
        //================================================================================================


        protected override void OnHeaderClick(int index)
        {
            BGEditorUtility.ExitIf(filterEnabled, "You have filter enabled. Filter has it's own sort fields. Turn off the filter to be able to sort by a field");

            if (!sorter.OnHeaderClick(GetColumn(index))) return;

            //sort column changed
            Reset();
            BGEditorUtility.ExitGui();
        }

        protected override void OnHeaderDraw(int index, Rect rect)
        {
            var column = GetColumn(index);
            if (column == null || column.IsServiceColumn || column is BGColumnEntityIdWithMenu) return;

            var field = Meta.GetField(column.Name, false);
            if (field == null) return;

            if (BGValidation.On) BGValidation.ShowFieldValid(field.Id, true);

            if (field.Id != sorter.SortFieldId) return;

            if (cachedProvider.SortFieldValueChanged)
            {
                var height = rect.height - 2;
                if (!GUI.Button(new Rect(rect) { width = height, height = height, x = rect.xMax - height, y = rect.y + 1 },
                    new GUIContent("", "Sort field value was changed. Press to refresh sorting"),
                    BGStyle.ButtonReload)) return;

                MarkDataDirty();
                BGEditorUtility.ExitGui();
            }
            else
            {
                //we need it to not lose focus- UPD: WTF??????? which focus????
                // GUI.Button(new Rect(-10000000, 0, 0, 0), "");
            }
        }

        protected override GUIStyle GetTableHeaderStyle(int index)
        {
            if (filterEnabled) return base.GetTableHeaderStyle(index);

            return sorter.GetTableHeaderStyle(GetColumn(index)) ?? base.GetTableHeaderStyle(index);
        }

        protected override void AfterAdd()
        {
            if (Meta != null && Meta.CountEntities > 0)
            {
                var newEntity = Meta.GetEntity(Meta.CountEntities - 1);
                focusController.RowId = newEntity.Id;
                BGEntityNavigation.Navigate(Meta, newEntity, BGEntityNavigation.EffectOrigin.Buttons);
            }

//            UpdateData();
            BGEditorUtility.ResetHotControl();
        }

        protected virtual void MarkDataDirty()
        {
            cachedProvider.RefreshRequested = true;
        }

        //================================================================================================
        //                                              State
        //================================================================================================
        public virtual void To(BGRepoGuiState state)
        {
            //top level row
            state.DatabasePage = pager.Page;
            state.Nested = null;
        }

        public virtual void From(BGRepoGuiState state)
        {
//            entityFilter.FilterValue = state.DatabaseFilter;
            if (state.Nested == null || state.Nested.Length == 0) pager.Page = state.DatabasePage;
            else
            {
                pager.Page = state.DatabasePage;
                var ownerMeta = Meta;
                for (var i = 0; i < state.Nested.Length; i++)
                {
                    var nested = state.Nested[i];
                    var metaId = nested.MetaId;
                    var meta = BGRepo.I.GetMeta(BGId.Parse(metaId));
                    if (!(meta is BGMetaNested metaNested)) return;
                    var ownerEntity = ownerMeta.GetEntity(BGId.Parse(nested.OwnerId));
                    if (ownerEntity == null) return;
                    var tableNested = new BGTableNested(Context, ownerEntity, metaNested.OwnerRelation);
                    tableNested.pager.Page = nested.Page;
                    Context.HistoryManager.Push(ownerMeta.Name + "[" + ownerEntity.Name + "]", tableNested);
                    ownerMeta = metaNested;
                }
            }
        }

        //================================================================================================
        //                                              Misc
        //================================================================================================

        protected virtual BGColumnEntityIdWithMenu.MenuOption[] GetIdMenuOptions()
        {
            return null;
        }

        public static void WithSelectedGameObject(bool shouldHaveComponent, Action<GameObject, BGEntityGo> action)
        {
            WithSelectedGameObject(selectedObject =>
            {
                var entityGo = selectedObject.GetComponent<BGEntityGo>();
                BGEditorUtility.ExitIf(entityGo == null && shouldHaveComponent, "Can not execute command: BGEntityGo component is not attached");
                BGEditorUtility.ExitIf(entityGo != null && !shouldHaveComponent, "Can not execute command: BGEntityGo component is already added");

                action(selectedObject, entityGo);
            });
        }

        public static void WithSelectedGameObject(Action<GameObject> action)
        {
            var selectedObject = Selection.activeGameObject;
            BGEditorUtility.ExitIf(selectedObject == null, "Can not execute command: GameObject is not selected");
            action(selectedObject);
        }

        public void Select(BGEntity entity)
        {
            BGEditorUtility.ResetHotControl();
            BGEditorUtility.ResetKeyboardControl();
            LastEditRequestEntityId = entity.Id;
            var entities = FilteredEntitiesWithoutPager;
            var index = entities.IndexOf(entity);
            if (index == -1) return;
            pager.Sync(entity, entities);
            var height = RowHeight;
            var offset = index - pager.PageSize * pager.Page;
            dataScrollView.Position = new Vector2(0, height * offset);
            requestRepaint = true;
        }


        //================================================================================================
        //                                              Nested classes
        //================================================================================================
        public class FieldColumn : Column, BGFieldColumnI
        {
            protected readonly BGField field;
            protected readonly BGDataProtectionUI protectionUi;
            protected readonly BGFieldManagerA editor;
            protected readonly BGEntityViewContext entityContext;
            private readonly BGTableShortCutsController shortCutsController;
            private readonly bool columnDisabled;
            public BGTableEntityRowHighlighter rowHighLighter;

            public BGField Field => field;

            public FieldColumn(BGEntityViewContext entityContext, BGField field, BGFieldManagerA editor,
                BGEntitySelection selection, BGDataProtectionUI protectionUi, BGTableShortCutsController shortCutsController) : base(field.Name)
            {
                this.field = field;
                this.protectionUi = protectionUi;
                this.editor = editor;
                this.entityContext = entityContext;
                this.shortCutsController = shortCutsController;

                UseGuiMethod = true;

                columnDisabled = field.System && !(field is BGFieldEntityName) || protectionUi.PaintEnabled;
                Tooltip = () =>
                {
                    var tooltip = field.Description + (string.IsNullOrEmpty(field.Comment) ? "" : " (" + field.Comment + ")");
                    if (BGValidation.On)
                    {
                        var log = BGValidation.GetFieldLog(field.Id);
                        if (log != null && log.HasError) tooltip += Environment.NewLine + log.ToString(10);
                    }

                    if (field is BGFieldRelationSingle || field is BGFieldManyRelationsSingle) tooltip += Environment.NewLine + "Right+Click to navigate to related entity";

                    return tooltip;
                };
                /*
                Gui = (o, context) =>
                {
                    using (BGUsingEditor.DisableGUI(columnDisabled))
                    {
                        editor.Edit(Context, field, o, context);
                    }

                    protectionUi.ProcessCell(field, o, context);
                };
*/
//                IsDisabled = entity => sorter.SortFieldId == field.Id

                if (protectionUi.PaintEnabled) OnHeaderDraw = rect => protectionUi.ProcessHeader(field, rect);

                if (editor is BGFieldManagerA.FieldPostProcessor) OnComplete = () => ((BGFieldManagerA.FieldPostProcessor)editor).PostProcess();
            }

            public override void OnGui(BGEntity row, BGFieldViewContext context)
            {
                using (BGUsingEditor.DisableGUI(columnDisabled))
                {
                    editor.Edit(entityContext, field, row, context);
                }

                protectionUi.ProcessCell(field, row, context);
                rowHighLighter?.FieldPostProcess(row, context, this);
                shortCutsController?.Process(context, field, row);

                // base.OnGui(row, context);
            }
        }
    }

    public interface BGFieldColumnI
    {
        BGField Field { get; }
    }
}