/*
<copyright file="BGListViewMeta.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGListViewMeta : BGListView<BGMetaEntity>
    {
        private BGMetaListModel listModel;
        private string filterValue;
        private readonly GUILayoutOption[] itemOptions = {GUILayout.Height(BGEditorUtility.MinRowHeight)};

        public BGListViewMeta() : base("Metas", null)
        {
            Provider = () =>
            {
                if (listModel == null) Calculate();
                var result = listModel.Metas;
                if (BGSettingsEditor.Model.ShowMetaListFilter && !string.IsNullOrEmpty(filterValue))
                    result = result.Where(meta => meta.Name.IndexOf(filterValue, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
                return result;
            };
        }

        //========================================================================================
        //              model
        //========================================================================================

        public void Calculate()
        {
            BGMetaListViewModel model = null;
            if (!string.IsNullOrEmpty(BGSettingsEditor.Model.MetaListViewModelActive) && BGSettingsEditor.Model.MetaListViewModels != null)
                model = BGSettingsEditor.Model.MetaListViewModels.Find(viewModel => string.Equals(BGSettingsEditor.Model.MetaListViewModelActive, viewModel.Id));

            listModel = new BGMetaListModel(model, true);
            BGRepoWindow.RepaintInstance();
        }

        //========================================================================================
        //              view
        //========================================================================================

        protected override void ItemUi(BGMetaEntity meta, GUIStyle guiStyle, bool isCurrent)
        {
            if (listModel == null) Calculate();

            //separators
            ShowSeparators(listModel.GetSeparators(meta));

            BGEditorUtility.Horizontal(() =>
            {
                //meta name
                if (string.IsNullOrEmpty(meta.Comment)) GUILayout.Label(meta.Name, guiStyle, itemOptions);
                else GUILayout.Label(new GUIContent(meta.Name, meta.Comment), guiStyle, itemOptions);

                //meta type
                DrawMetaType(meta, isCurrent);

                if (BGValidation.On) BGValidation.ShowMetaValid(meta.Id);
            });
        }

        private void ShowSeparators(List<BGMetaListModel.SeparatorModel> separators)
        {
            if (separators == null) return;

            foreach (var separator in separators)
                BGEditorUtility.Horizontal(() =>
                {
                    GUILayout.Label(separator.Name, new GUIStyle(BGStyle.TableName)
                    {
                        fixedWidth = 0,
                        fixedHeight = 0,
                        fontStyle = FontStyle.Normal
                    });
                });
        }

        protected override void OnDataEnd() => ShowSeparators(listModel.GetSeparators(null));

        public static void DrawMetaType(BGMetaEntity meta, bool isCurrent) => DrawMetaType(BGMetaManagerA.GetManager(meta.GetType()).MetaTypeName.ToUpper(), isCurrent);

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
            if (active != null && active.Hidden != null && active.Hidden.Count > 0) style = BGStyle.SettingsRed;
            if (!GUILayout.Button("", style, BGEditorUtility.OptionsMinRect)) return;
            var view = new BGMetaListView(Calculate);
            view.Show();
        }

        public override void Reset()
        {
            listModel = null;
            filterValue = null;
        }

        protected override void AdditionalHeader()
        {
            if (!BGSettingsEditor.Model.ShowMetaListFilter) return;

            BGEditorUtility.Horizontal(new GUIStyle(BGStyle.TableBack) { padding = new RectOffset(0, 0, 1, 1) }, () =>
            {
                GUILayout.Label("Filter:", BGStyle.Editor_label, GUILayout.Width(40));
                filterValue = GUILayout.TextField(filterValue, BGStyle.Editor_textField);
                if (GUILayout.Button("", !string.IsNullOrEmpty(filterValue) ? BGStyle.ButtonClearFilterActive : BGStyle.ButtonClearFilter, BGEditorUtility.OptionsMinRect)) filterValue = null;
            });
        }

        internal void SelectAndNavigate(BGMetaEntity value)
        {
            selected = null;
            var metas = Provider();
            var index = metas.IndexOf(value);
            if (index >= 0 && BGRepoWindow.Active)
            {
                var window = BGRepoWindow.Instance;
                var viewPortHeight = window.position.size.y - 74;
                var requiredSpace = (index + 1) * BGEditorUtility.MinRowHeight;
                var offset = requiredSpace - viewPortHeight;
                if (offset > 0) scrollView.Position = new Vector2(0, offset);
                Selected = value;
            }
        }
    }
}