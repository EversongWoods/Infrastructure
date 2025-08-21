/*
<copyright file="BGTableEntities.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public abstract partial class BGTableEntities : BGView,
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
        internal const string PopupEditorColumnName = "F";

        internal const string ProtectEditColumnName = "E";

        protected internal readonly BGTableEntityRowHighlighter rowHighLighter = new BGTableEntityRowHighlighter();
        private BGTableShortCutsController shortCutsController;

        public readonly BGEntityViewContext Context;
        private readonly List<BGEntity> allEntities = new List<BGEntity>();
        protected internal readonly EditorWindow Window;
        public BGMetaEntity Meta;
        private BGEntityFilter entityFilter;
        private BGEntityDeltaFilter entityDeltaFilter;
        private BGTableEntitiesSetting settingsGui;
        private BGPager<BGEntity> pager;
        private BGEntitySelection entitySelection;
        private BGEntityTableSorter sorter;
        private BGEntityTextFilter textFilter;
        private BGCachedEntityProvider cachedProvider;
        private readonly BGTableFocusController focusController = new BGTableFocusController();
        private readonly BGKeyboardNavigationHolder keyboardNavigationProvider;
        private BGTableEntitiesRenderer renderer;
        private BGDataProtectionUI dataProtectionUi;
        public Func<Vector2> ViewportSizeProvider;
        public Action OnHeaderDrawAction;

        private bool onlyNotValid;
        private bool filterEnabled;

        protected internal bool BatchNotAllowed;
        protected internal bool SettingsNotAllowed;

        //these are used to monitor changes
        private bool onAnyChange;
        private bool onAnyChangeIgnore;
        private int entitiesCount;
        private bool sortFieldValueChanged;
        private BGId lastChangedFieldId;

        private bool resetRequested;
        private int fieldsCountOnInit;

        private bool SortFieldChanged => !lastChangedFieldId.IsEmpty && lastChangedFieldId == sorter.SortFieldId;

        private bool DeltaFilterOnWithRemoveState => entityDeltaFilter.On && entityDeltaFilter.State == BGEntityDeltaFilter.DeltaFilterEnum.Removed;

        public BGEntitySelection EntitySelection => entitySelection;

        public BGTableFocusController FocusController => focusController;

        public BGEntityFilter EntityFilter => entityFilter;

        public BGEntityDeltaFilter EntityDeltaFilter => entityDeltaFilter;

        public BGEntityTextFilter TextFilter => textFilter;

        public bool FilterEnabled
        {
            get => filterEnabled;
            set => filterEnabled = value;
        }

        public BGEntityTableSorter Sorter => sorter;

        public BGPager<BGEntity> Pager => pager;

        public BGDataProtectionUI DataProtectionUi => dataProtectionUi;

        public BGTableEntitiesSetting SettingsGui => settingsGui;

        public BGTableShortCutsController ShortCutsController => shortCutsController;

        protected BGTableEntitiesRenderer Renderer => renderer;

        public bool OnlyNotValid
        {
            get => onlyNotValid;
            set => onlyNotValid = value;
        }

        public virtual BGEntity Owner => null;
        public bool AddingDisabled { get; set; }

        public BGKeyboardNavigationHolder KeyboardNavigationProvider => keyboardNavigationProvider;

        protected BGTableEntities(BGMetaEntity meta, BGEntityViewContext context) : this(meta, context, null){}
            
        protected BGTableEntities(BGMetaEntity meta, BGEntityViewContext context, EditorWindow window)
        {
            Context = context;
            Window = window;
            AssignToContext();
            Meta = meta;
            keyboardNavigationProvider = new BGKeyboardNavigationHolder(window);
            Init();
        }

        protected void Init()
        {
            //data protection
            var modding = Meta.Repo.Addons.Get<BGAddonModding>();
            BGModdingRepoProtection repoProtection = null;
            if (modding?.EnableCellProtection == true) repoProtection = modding.RepoProtection;
            dataProtectionUi = new BGDataProtectionUI(Meta, repoProtection, () => deltaOn, () => resetRequested = true);

            //filter
            entityFilter = new BGEntityFilter(Meta);
            filterEnabled = BGSettingsEditor.Model.GetFilterEnabled(Meta.Id);
            if (filterEnabled) entityFilter.Execute(false);

            //delta
            entityDeltaFilter = new BGEntityDeltaFilter(Meta, MarkDataDirty);

            //settings
            settingsGui = new BGTableEntitiesSetting(Meta, () =>
            {
                Init();
                BGRepoWindow.RepaintInstance();
            });

            //sorting
            sorter = new BGEntityTableSorter(Meta);
            sorter.SortFieldValueChanged += SortFieldValueChanged;

            //selection
            entitySelection = new BGEntitySelection(Meta);
            rowHighLighter.Selection = entitySelection;
            rowHighLighter.ViewSource = this;

            //tab key direction
            VerticalTab = BGEditorPrefs.VerticalTab;

            //quick filter
            textFilter = new BGEntityTextFilter(Meta, textFilter?.Value);
            textFilter.FilterChanged += MarkDataDirtyAndRepaint;

            //copy paste
            shortCutsController = BGEditorPrefs.DisableCopyPasteMode ? null : new BGTableShortCutsController(dataProtectionUi, Window);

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
            pager.StateChanged += () =>
            {
                renderer.ResetHeight();
                MarkDataDirtyAndRepaint();
            };

            //provider
            cachedProvider = new BGCachedEntityProvider(() =>
            {
                var data = FilteredEntitiesWithoutPager;
                data = pager.Filter(data);
                return data;
            });
            Provider = cachedProvider.Provide;
            entitySelection.DataChanged += MarkDataDirtyAndRepaint;
            entityFilter.DataChanged += MarkDataDirtyAndRepaint;
            sorter.SortChanged += MarkDataDirtyAndRepaint;

            //renderer
            renderer = new BGTableEntitiesRenderer(this);
            AddColumns();


            //we need this call because pager GUI is invoked before provider and it gives wrong total size for 1st frame, resulting in GUI jerking
            cachedProvider.Provide();

            AttachListeners();

            //toolbar
            batchToolBar = new BGTableEntitiesBatchToolbar(this);
            selectToolBar = new BGTableEntitiesSelectToolbar(this);
            textToolBar = new BGTableEntitiesFilterToolbar(this);
            pagerToolBar = new BGTableEntitiesPagerToolbar(this);
        }

        internal List<BGEntity> FilteredEntitiesWithoutPager
        {
            get
            {
                var data = filterEnabled ? entityFilter.Entities : Meta.EntitiesToList(allEntities);

                Filter(data);

                data = textFilter.Filter(data);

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
            if (Meta?.IsDeleted == true)
            {
                Meta = BGRepo.I[Meta.Id];
                if (Meta == null) throw new BGSplitPaneDatabase.MetaNotFoundException();

                Init();
            }

            if (Meta == null) throw new BGSplitPaneDatabase.MetaNotFoundException();

            if (fieldsCountOnInit != Meta.CountFields || renderer.HasColumnWithDeletedField) resetRequested = true;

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

            keyboardNavigationProvider.BeforeGui();
            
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
            
            keyboardNavigationProvider.AfterGui();
            
            if (requestRepaint && BGEditorUtility.EventIsRepaint)
            {
                requestRepaint = false;
                GUIUtility.ExitGUI();
            }
        }

        public bool DisableNavigationButtons;

        private void MyGui()
        {
            //----------header
            BGEditorUtility.Horizontal(() =>
            {
                if (!DisableNavigationButtons) BGEntityNavigation.Gui(this);
                GUILayout.Label(Meta.Name, BGStyle.TableName);
                OnHeaderDraw();
                if (OnHeaderDrawAction == null) GUILayout.FlexibleSpace();
                else OnHeaderDrawAction();
                BGEntityNavigation.ProcessEffect(BGEntityNavigation.EffectOrigin.Buttons);
            });


            AdditionalHeader();

            renderer.Render();
        }

        public virtual void OnHeaderDraw()
        {
        }

        private void AttachListeners() => Meta.Repo.Events.OnAnyChange += OnAnyChange;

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

        private void SortFieldValueChanged() => sortFieldValueChanged = true;

        public abstract BGEntity NewEntity();

        //================================================================================================
        //                                              Delta
        //================================================================================================
        protected internal bool deltaOn;
        internal BGMetaEntity deltaMeta;
        internal bool deltaCurrentEntityIsAdded;
        internal BGEntity deltaCurrentEntity;

        protected internal void EntityStarted(BGEntity entity)
        {
            rowHighLighter.RowStarted(entity);
            if (!deltaOn) return;
            deltaCurrentEntity = entity;
            deltaCurrentEntityIsAdded = BGDeltaManager.IsAdded(entity);
        }

        protected internal void EntityFinished(BGEntity entity)
        {
            rowHighLighter.RowEnded(entity);
            deltaCurrentEntity = null;
        }

        internal bool deltaFilterOnWithRemoveState;

        private bool requestRepaint;

        protected internal void BeforeShowData()
        {
            rowHighLighter.BeforeShowData();
            deltaFilterOnWithRemoveState = DeltaFilterOnWithRemoveState;
            if (deltaFilterOnWithRemoveState) GUI.enabled = false;
        }

        protected internal void AfterShowData()
        {
            rowHighLighter.AfterShowData();
            shortCutsController?.PostProcess();
        }

        //================================================================================================
        //                                              View Source
        //================================================================================================

        public BGId LastChangedFieldId
        {
            set => lastChangedFieldId = value;
        }

        public BGId LastEditRequestEntityId { get; set; }

        public BGId LastEditRequestFieldId { get; set; }

        public void AssignToContext() => Context.Widget = this;


        //================================================================================================
        //                                              Columns
        //================================================================================================

        public virtual void AddColumns()
        {
            resetRequested = false;
            fieldsCountOnInit = Meta.CountFields;


            //delta
            deltaOn = BGDeltaManager.IndicatorOn;
            if (deltaOn) deltaMeta = BGDeltaManager.SavedRepo[Meta.Id];

            renderer.Rebuild();

            MarkDataDirty();
        }

        public virtual BGTableView<BGEntity>.Column ColumnProvider(BGField field, BGFieldManagerA editor) => null;

        public void MarkFilterDirty()
        {
            if (filterEnabled) entityFilter.MarkDataDirty();
        }

        public abstract void AddEntity();

        internal void Delete(BGEntity entity)
        {
            if (deltaFilterOnWithRemoveState)
            {
                //if delta mode is on and removed rows are shown we need to revert delete instead of removing the row
                var revertedEntity = Meta.NewEntity(entity.Id);
                BGRepoDeltaUtils.ForEachMatchingField(Meta, entity.Meta, (field, storedField) => { field.CopyValue(storedField, entity.Id, entity.Index, revertedEntity.Id); });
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


        //================================================================================================
        //                                              Toolbar
        //================================================================================================
        private BGTableEntitiesBatchToolbar batchToolBar;
        private BGTableEntitiesSelectToolbar selectToolBar;
        private BGTableEntitiesFilterToolbar textToolBar;
        private BGTableEntitiesPagerToolbar pagerToolBar;
        internal bool VerticalTab;
        internal Func<List<BGEntity>> Provider;


        private void AdditionalHeader()
        {
            // BGEditorUtility.Horizontal(new GUIStyle(BGStyle.TableBack) { padding = new RectOffset(0, 0, 1, 1) }, () =>
            BGEditorUtility.Horizontal(() =>
            {
                batchToolBar.Gui();
                GUILayout.Space(3);

                selectToolBar.Gui();
                GUILayout.Space(3);

                textToolBar.Gui();
                GUILayout.Space(3);

                pagerToolBar.Gui();
                GUILayout.Space(3);

                entityDeltaFilter.Gui();

                dataProtectionUi.Gui();

                MoreControls();
                GUILayout.FlexibleSpace();
            });


            if (filterEnabled) entityFilter.Gui();
            // GUILayout.Space(1);
        }


        public virtual void MoreControls()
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

        //================================================================================================
        //                                              Misc
        //================================================================================================


        public virtual void OnHeaderClick(int index)
        {
            BGEditorUtility.ExitIf(filterEnabled, "You have filter enabled. Filter has it's own sort fields. Turn off the filter to be able to sort by a field");

            if (!sorter.OnHeaderClick(renderer.GetColumn(index).column)) return;

            //sort column changed
            Reset();
            BGEditorUtility.ExitGui();
        }

        protected internal void OnHeaderDraw(int index, Rect rect)
        {
            var column = renderer.GetColumn(index).column;
            if (column == null || column.IsServiceColumn || column is BGColumnEntityIdWithMenu) return;

            if (!(column is BGFieldColumnI columnField)) return;

            var field = columnField.Field; //Meta.GetField(columnField.Name, false);
            if (field == null) return;

            if (BGValidation.On) BGValidation.ShowFieldValid(field.Id, true);

            if (field.Id != sorter.SortFieldId) return;

            if (cachedProvider.SortFieldValueChanged)
            {
                var height = rect.height - 2;
                var buttonRect = new Rect(rect) { width = height, height = height, x = rect.xMax - height, y = rect.y + 1 };
                /*
                if (!GUI.Button(buttonRect,
                    new GUIContent("", "Sort field value was changed. Press to refresh sorting"),
                    BGStyle.ButtonReload)) return;

                MarkDataDirty();
                BGEditorUtility.ExitGui();
                */
                GUI.DrawTextureWithTexCoords(buttonRect, BGBinaryResources.BGButtonReload.Texture, new Rect(0, 0, 1, 1));
                if (Event.current.type == EventType.MouseDown && buttonRect.Contains(Event.current.mousePosition))
                {
                    MarkDataDirty();
                    BGEditorUtility.ResetHotControl();
                    Event.current.Use();
                    // BGEditorUtility.ExitGui();
                }
            }
            else
            {
                //button does not work properly with hidden fields going visible->focus is lost anyway- so we switched to pseudo button instead
                //we need it to not lose focus- UPD: WTF??????? which focus????
                //UPD2: Do NOT remove the following line, cause the focus getting lost after typing the first letter!!! 
                // GUI.Button(new Rect(-10000000, 0, 0, 0), "");
            }
        }


        protected internal void AfterAdding()
        {
            //to make sure pager is updated
            cachedProvider.RefreshRequested = true;
            cachedProvider.Provide();

            if (Meta?.CountEntities > 0)
            {
                var newEntity = Meta.GetEntity(Meta.CountEntities - 1);
                focusController.RowId = newEntity.Id;
                var pointer = CreatePointer();
                pointer.EntityId = newEntity.Id;
                if(BGRepoWindow.Active) BGEntityNavigation.Navigate(pointer, BGEntityNavigation.EffectOrigin.Buttons);

                if (BGEditorPrefs.ShowPopupEditorOnAdd) BGEntityEditWindow.OpenWindow(newEntity);
            }

//            UpdateData();
            BGEditorUtility.ResetHotControl();
        }

        public virtual void MarkDataDirty() => cachedProvider.RefreshRequested = true;

        private void MarkDataDirtyAndRepaint()
        {
            MarkDataDirty();
            BGRepoWindow.RepaintInstance();
        }

        //================================================================================================
        //                                              State
        //================================================================================================
        public virtual void To(BGRepoGuiState state)
        {
                //top level row
                state.DatabasePage = pager.Page;
                state.DatabaseCurrentEntityId = LastEditRequestEntityId.ToString();
                state.Nested = null;
                state.RRelationId = null;
                state.RRelationTopMetaId = null;
                state.RRelationMetaId = null;
                state.RRelationOwnerMetaId = null;
                state.RRelationOwnerEntityId = null;
        }

        public virtual void From(BGRepoGuiState state)
        {
//            entityFilter.FilterValue = state.DatabaseFilter;
            if (state.Nested != null && state.Nested.Length != 0)
            {
                //nested
                pager.Page = state.DatabasePage;
                var target = state.Nested[state.Nested.Length - 1];
                var metaId = target.MetaId;
                var meta = BGRepo.I.GetMeta(BGId.Parse(metaId));
                if (!(meta is BGMetaNestedContract metaNested)) return;
                var ownerEntity = metaNested.Owner.GetEntity(BGId.Parse(target.OwnerId));
                if (ownerEntity == null) return;
                var tableNested = new BGTableNested(Context, ownerEntity, metaNested.OwnerRelation);
                tableNested.pager.Page = target.Page;
                if(BGId.TryParse(state.DatabaseCurrentEntityId, out var entityId)) tableNested.LastEditRequestEntityId = entityId;
                if (Context.parentView != null) Context.parentView.Delegate = tableNested;
            }
            else
            {
                if (BGId.TryParse(state.RRelationMetaId, out var rrMetaId)
                    && BGId.TryParse(state.RRelationId, out var rrRelationId)
                    && BGId.TryParse(state.RRelationOwnerEntityId, out var ownerEntityId)
                    && BGId.TryParse(state.RRelationOwnerMetaId, out var ownerMetaId)
                   )
                {
                    var meta = BGRepo.I.GetMeta(rrMetaId);
                    if (meta == null) return;
                    var relation = meta.GetField(rrRelationId, false);
                    if (!(relation is BGAbstractRelationI aRelation)) return;
                    var ownerMeta = BGRepo.I.GetMeta(ownerMetaId);
                    if (ownerMeta == null) return;
                    var ownerEntity = ownerMeta.GetEntity(ownerEntityId);
                    if (ownerEntity == null) return;
                    var relationTable = BGReverseRelationColumn.GetRelationTable(aRelation, ownerEntity, Context.parentView);
                    relationTable.pager.Page = state.DatabasePage;
                    if(BGId.TryParse(state.DatabaseCurrentEntityId, out var entityId)) relationTable.LastEditRequestEntityId = entityId;
                    if (Context.parentView != null) Context.parentView.Delegate = relationTable;
                }
                else
                {
                    if(BGId.TryParse(state.DatabaseCurrentEntityId, out var entityId)) LastEditRequestEntityId = entityId;
                    pager.Page = state.DatabasePage;
                }
            }
        }

        //================================================================================================
        //                                              Misc
        //================================================================================================

        public virtual BGColumnEntityIdWithMenu.MenuOption[] GetIdMenuOptions() => null;

        public static void ForEachSelectedObject(Action<GameObject> action)
        {
            var selectedObjects = Selection.gameObjects;
            BGEditorUtility.ExitIf(selectedObjects == null || selectedObjects.Length == 0, "Can not execute command: no GameObject selected");
            foreach (var gameObject in selectedObjects) action(gameObject);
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
            renderer.SetOffset(index - pager.PageSize * pager.Page);
            requestRepaint = true;
        }

        public virtual BGEntityNavigation.RowPointer CreatePointer() => new BGEntityNavigation.RowPointer(Meta.Id, LastEditRequestEntityId);
    }
}