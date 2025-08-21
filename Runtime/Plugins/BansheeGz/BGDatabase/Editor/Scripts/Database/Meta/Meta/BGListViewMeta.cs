/*
<copyright file="BGListViewMeta.cs" company="Origine">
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
    public partial class BGListViewMeta : BGListView<BGMetaListModel.MetaListItemModel>
    {
        private BGMetaListModel listModel;
        private string filterValue;
        private readonly GUILayoutOption[] itemOptions = { GUILayout.Height(BGEditorUtility.MinRowHeight) };
        private Tuple<BGMetaEntity, string>[] MetaTypes;

        private BGMetaListItemRendererContext rendererContext;
        private bool initialized;
        public BGListViewMeta() : base("Metas", null)
        {
            Provider = () =>
            {
                if (listModel == null) Calculate();
                var result = listModel.Metas;
                if (BGSettingsEditor.Model.ShowMetaListFilter && !string.IsNullOrEmpty(filterValue))
                    result = result.Where(meta => !meta.IsSeparator && meta.Meta.Name.IndexOf(filterValue, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
                return result;
            };
            HeightProvider = () =>
            {
                var height = BGRepoWindow.Instance.SplitPaneHeight - 25;
                if (BGSettingsEditor.Model.ShowMetaListFilter) height -= BGEditorUtility.MinRowHeight;
                return height;
            };
            //can not do it here because onEnable code calls it before entering playmode!
            // FillMetaTypes();

            SelectionChanged += OnKeyNavigation;
        }

        //========================================================================================
        //              model
        //========================================================================================

        private void FillMetaTypes()
        {
            initialized = true;
            var countMeta = BGRepo.I.CountMeta;
            MetaTypes = new Tuple<BGMetaEntity, string>[countMeta];
            for (var i = 0; i < countMeta; i++)
            {
                var meta = BGRepo.I.GetMeta(i);
                MetaTypes[i] = new Tuple<BGMetaEntity, string>(meta,
                    BGMetaManagerA.GetManager(meta.GetType()).MetaTypeName.ToUpper());
            }
        }

        public void Calculate()
        {
            BGMetaListViewModel model = null;
            if (!string.IsNullOrEmpty(BGSettingsEditor.Model.MetaListViewModelActive) && BGSettingsEditor.Model.MetaListViewModels != null)
                model = BGSettingsEditor.Model.MetaListViewModels.Find(viewModel =>
                    string.Equals(BGSettingsEditor.Model.MetaListViewModelActive, viewModel.Id));

            listModel = new BGMetaListModel(model, true);
            BGRepoWindow.RepaintInstance();
        }

        //========================================================================================
        //              view
        //========================================================================================

        public override void Gui()
        {
            if(!initialized) FillMetaTypes();
            base.Gui();
        }

        protected override void ItemUi(BGMetaListModel.MetaListItemModel meta, GUIStyle guiStyle, bool isCurrent)
        {
            if (listModel == null) Calculate();

            if (meta.IsSeparator)
            {
                BGEditorUtility.Horizontal(() =>
                {
                    GUILayout.Label(meta.SeparatorName, new GUIStyle(BGStyle.TableName)
                    {
                        fixedWidth = 0,
                        fixedHeight = 0,
                        fontStyle = FontStyle.Normal
                    }, GUILayout.Height(BGEditorUtility.MinRowHeight));
                });
            }
            else
            {
                var renderer = BGMetaListItemRendererProvider.Renderer;
                if (renderer == null) RenderItem(meta.Meta, guiStyle, isCurrent);
                else
                {
                    if (rendererContext == null) rendererContext = new BGMetaListItemRendererContext(this);
                    rendererContext.Meta = meta.Meta;
                    rendererContext.IsCurrent = isCurrent;
                    renderer.RenderItem(rendererContext);
                }
            }
        }

        internal void RenderItem(BGMetaEntity meta, GUIStyle guiStyle, bool isCurrent)
        {
            BGEditorUtility.Horizontal(() =>
            {
                //meta name
                if (string.IsNullOrEmpty(meta.Comment)) GUILayout.Label(meta.Name, guiStyle, itemOptions);
                else GUILayout.Label(new GUIContent(meta.Name, meta.Comment), guiStyle, itemOptions);

                //meta type
                DrawMetaTypeCached(meta, isCurrent);

                if (BGValidation.On) BGValidation.ShowMetaValid(meta.Id);
            });
        }


        public void DrawMetaTypeCached(BGMetaEntity meta, bool isCurrent)
        {
            if (!BGEditorUtility.EventIsRepaint) return;
            //this is unnecessary, because of the check above
            if(!initialized) FillMetaTypes();
            if (MetaTypes.Length <= meta.Index) FillMetaTypes();
            var tuple = MetaTypes[meta.Index];
            if (tuple.Item1 != meta)
            {
                FillMetaTypes();
                tuple = MetaTypes[meta.Index];
            }

            DrawMetaType(tuple.Item2, isCurrent);
        }

        public static void DrawMetaType(BGMetaEntity meta, bool isCurrent) =>
            DrawMetaType(BGMetaManagerA.GetManager(meta.GetType()).MetaTypeName.ToUpper(), isCurrent);

        public static void DrawMetaType(string metaType, bool isCurrent)
        {
            if (!BGEditorUtility.EventIsRepaint) return;

            var lastRect = GUILayoutUtility.GetLastRect();
            // var style = new GUIStyle(BGStyle.Editor_label) {fontStyle = FontStyle.Bold, normal = {textColor = isCurrent ? Color.white : new Color(0.75f, 0.75f, 0.75f)}};
            var style = new GUIStyle(BGStyle.Editor_label)
            {
                fontStyle = FontStyle.Bold, normal =
                {
                    textColor = BGStyle.GuiSkin == BGGuiSkin.Light
                        ? isCurrent
                            ? new Color(0.95f, 0.95f, 0.95f)
                            : new Color(0.77f, 0.77f, 0.77f)
                        : new Color(0.77f, 0.77f, 0.77f)
                }
            };
            var guiContent = new GUIContent(metaType);
            var size = style.CalcSize(guiContent);
            var width = size.x;
            var height = size.y;
            GUI.Label(new Rect(lastRect.xMax - width - 4, lastRect.y + (lastRect.height - height) * .5f, width, height), guiContent, style);
        }

        protected override void CustomHeader()
        {
            var style = BGStyle.Settings;
            var active = BGSettingsEditor.Model.MetaListViewModelActiveModel;
            if (active != null && active.Hidden?.Count > 0) style = BGStyle.SettingsRed;
            if (!GUILayout.Button("", style, BGEditorUtility.OptionsMinRect)) return;

            var mousePos = GUIUtility.GUIToScreenPoint(Event.current.mousePosition);
            var menu = new GenericMenu();
            menu.AddItem(new GUIContent("Open meta list settings"), false, () => new BGMetaListView(Calculate).Show(mousePos));
            menu.AddSeparator("");
            menu.AddDisabledItem(new GUIContent("\u2193    Presets    \u2193"));

            if (active == null) menu.AddDisabledItem(new GUIContent("[default]"), true);
            else
                menu.AddItem(new GUIContent("[default]"), false, () =>
                {
                    BGSettingsEditor.Model.MetaListViewModelActive = "";
                    Calculate();
                    BGSettingsEditor.FireChange();
                });

            foreach (var viewPreset in BGSettingsEditor.Model.MetaListViewModels)
            {
                if (active != null && viewPreset.Id == active.Id) menu.AddDisabledItem(new GUIContent(viewPreset.Name), true);
                else
                    menu.AddItem(new GUIContent(viewPreset.Name), false, () =>
                    {
                        BGSettingsEditor.Model.MetaListViewModelActive = viewPreset.Id;
                        Calculate();
                        BGSettingsEditor.FireChange();
                    });
            }

            menu.ShowAsContext();
        }

        public override void Reset()
        {
            listModel = null;
            filterValue = null;
        }

        protected override void AdditionalHeader()
        {
            if (!BGSettingsEditor.Model.ShowMetaListFilter) return;

            BGEditorUtility.Horizontal(new GUIStyle(BGStyle.TableBack) { padding = new RectOffset(0, 0, 1, 1) },
                () => BGEditorUtility.SimpleFilter(ref filterValue));
        }
        
        private void OnKeyNavigation()
        {
            var @event = Event.current;
            //only keyboard navigation
            if (@event != null)
            {
                if (@event.type != EventType.KeyDown || (@event.keyCode != KeyCode.DownArrow && @event.keyCode != KeyCode.UpArrow)
                                                     || (@event.control || @event.shift || @event.alt)
                   ) return;
            }
            if (Selected?.Meta != null) SelectAndNavigate(Selected.Meta);
        }

        internal void SelectAndNavigate(BGMetaEntity value)
        {
            var metas = Provider();
            var index = metas.FindIndex(model => !model.IsSeparator && model.Meta.Id == value.Id);

            var currentSelected = Selected;
            //do not change (value == currentSelected.Meta), reference comparison is intended
            var noChange = currentSelected?.Meta?.IsDeleted == false && value == currentSelected.Meta;
            var isVisible = false;
            if (index >= 0)
            {
                if (HeightProvider != null)
                {
                    var availableHeight = HeightProvider();
                    var visibleFrom = Mathf.Floor(scrollView.Position.y / BGEditorUtility.MinRowHeight);
                    var visibleTo = visibleFrom + (Mathf.Floor((float)availableHeight / BGEditorUtility.MinRowHeight));
                    isVisible = index > visibleFrom && index < visibleTo;
                }
            }

            if (!noChange) selected = null;
            if (index >= 0 && BGRepoWindow.Active)
            {
                if (!isVisible) BGRepoWindow.Instance.Offset(scrollView, index, BGSettingsEditor.Model.ShowMetaListFilter ? BGEditorUtility.MinRowHeight : 0);
                if (!noChange)
                {
                    BGEntityNavigation.DisableNavigation(currentSelected?.Meta?.Id == value?.Id, () => Selected = metas[index]);
                }
            }
        }

        public BGMetaListModel.MetaListItemModel FindMetaModel(BGId metaId) =>
            Provider().FirstOrDefault(model => !model.IsSeparator && model.Meta.Id == metaId);
    }
}