/*
<copyright file="BGRuntimeEntitySorterI.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/


using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase
{
    public class BGRuntimePager : BGRuntimeEntityFilterI
    {
        public const int DefaultPageSize = 20;

        public event Action OnChange;

        private int pageSize = 20;
        private Func<int> totalProvider;
        private int count;
        private int page;
        public Func<int> SizeGetter;
        public Action<int> SizeSetter;
        private GUIContent pageContent;

        public BGGUICustomization guiCustomization;

        public bool RequireSortedList => true;

        public int Page
        {
            get { return page; }
            set
            {
                page = value;
                FireEvent();
            }
        }

        private int PageSize
        {
            get
            {
                if (SizeGetter == null) return DefaultPageSize;
                var pageSize = SizeGetter();
                if (pageSize <= 0) return DefaultPageSize;
                return pageSize;
            }
            set
            {
                if (SizeSetter != null) SizeSetter(Mathf.Max(1, value));
            }
        }

        public BGRuntimePager(Func<int> totalProvider)
        {
            this.totalProvider = totalProvider;
            pageContent = new GUIContent("Page:", "Pagination widget. Current page/Total pages, [Filtered rows (if any)/Total rows], rows per page.");
        }

        public void Filter(List<BGEntity> entities)
        {
            if (entities == null) return;

            count = entities.Count;

            var pageSize = PageSize;

            if (pageSize * page >= count) page = Mathf.FloorToInt(count / (float)pageSize);

            var start = page * pageSize;
            var end = start + pageSize > count ? count : start + pageSize;
            // for (var i = start; i < end; i++) result.Add(entities[i]);

            // for (var i = count - 1; i >= end; i--) entities.RemoveAt(i);
            // for (var i = start - 1; i >= 0; i--) entities.RemoveAt(i);

            if (end < entities.Count) entities.RemoveRange(end, entities.Count - end);
            if (start > 0) entities.RemoveRange(0, start);
        }

        private void Label(string message, GUIStyle style = null, params GUILayoutOption[] options)
        {
            Label(new GUIContent(message), style);
        }

        private void Label(GUIContent message, GUIStyle style = null, params GUILayoutOption[] options)
        {
            style = style ?? BGRuntimeStyle.Editor_label;
            if (guiCustomization == null || guiCustomization.tableToolbarFontSizeExtra == 0)
            {
                GUILayout.Label(message, style, options);
                return;
            }

            var newStyle = guiCustomization.GetToolbarStyle(style);
            GUILayout.Label(message, newStyle, options);
        }

        private string TextField(string value, GUIStyle style = null, params GUILayoutOption[] options)
        {
            style = style ?? BGRuntimeStyle.Editor_textField;
            if (guiCustomization == null || guiCustomization.tableToolbarFontSizeExtra == 0)
            {
                return GUILayout.TextField(value, style, options);
            }

            var newStyle = guiCustomization.GetToolbarStyle(style);
            return GUILayout.TextField(value, newStyle, options);
        }

        private bool Button(string value, params GUILayoutOption[] options)
        {
            var style = BGRuntimeStyle.Button;
            if (guiCustomization == null || guiCustomization.tableToolbarFontSizeExtra == 0)
            {
                return GUILayout.Button(value, style, options);
            }

            var newStyle = guiCustomization.GetToolbarStyle(style);
            return GUILayout.Button(value, newStyle, options);
        }

        public void Gui()
        {
            //Gui is called before Filter! Any fix for this?
            if (totalProvider != null && count > totalProvider()) count = totalProvider();

//            BGEditorUtility.Assign(ref valueStyle, () => new GUIStyle(EditorStyles.label) {richText = true});

            var pages = (int)Mathf.Ceil(count / (float)PageSize);
            if (Page + 1 > pages && pages > 0) Page = pages - 1;

            Label(pageContent);
            /*
            BGRuntimeUtility.IntFieldDelayed(page + 1, BGRuntimeStyle.Editor_textField, i =>
            {
                if (i <= 0 || i > pages) return;
                page = i - 1;
                FireEvent();
            }, BGRuntimeUtility.GetOptions(30, 18));
            */
            Label("" + (page + 1));

            var totalPagesText = new GUIContent("/ " + (pages == 0 ? 1 : pages), "Number of pages");
            var totalPagesStyle = guiCustomization == null ? BGRuntimeStyle.Editor_label : guiCustomization.GetToolbarStyle(BGRuntimeStyle.Editor_label);
            var totalPagesWidth = totalPagesStyle.CalcSize(totalPagesText).x;
//                totalPagesWidth = Math.Max(totalPagesWidth, 26);
            Label(totalPagesText, totalPagesStyle, GUILayout.Width(totalPagesWidth));


            var filtered = totalProvider != null && totalProvider() != count;
            var totalStyle = filtered ? new GUIStyle(BGRuntimeStyle.Editor_label) { normal = { textColor = Color.red } } : BGRuntimeStyle.Editor_label;
            if (guiCustomization != null) totalStyle = guiCustomization.GetToolbarStyle(totalStyle);
            var totalText = new GUIContent("[" + (filtered ? count + "/" + totalProvider() : "" + count) + "]", "Total number of rows");
            var totalWidth = totalStyle.CalcSize(totalText).x;
//                totalWidth = Math.Max(totalWidth, 40);
            Label(totalText, totalStyle, GUILayout.Width(totalWidth));

            /*
            using (BGUsingRuntime.DisableGUI(SizeSetter == null))
            {
                BGRuntimeUtility.IntFieldDelayed(PageSize, BGRuntimeStyle.Editor_textField, i =>
                {
                    if (i <= 0) return;
                    PageSize = i;
                    FireEvent();
                }, BGRuntimeUtility.GetOptions(30, 18));
            }
            */

            //page size
            if (SizeGetter == null || SizeSetter == null) Label("" + PageSize);
            else
            {
                var newPage = TextField("" + PageSize, BGRuntimeStyle.Editor_textField, GUILayout.Width(40));
                if (!string.Equals(newPage, "" + PageSize))
                {
                    if (int.TryParse(newPage, out var newPageInt))
                    {
                        PageSize = newPageInt;
                        FireEvent();
                        GUIUtility.ExitGUI();
                    }
                }
                /*
                if (GUILayout.Button("" + PageSize, BGRuntimeStyle.Button))
                {
                    BGRuntimeDatabaseEditor.Popup(300, 40, "Set page size", () =>
                    {
                        BGRuntimeUtility.Horizontal(() =>
                        {
                            var newPageSize = Mathf.RoundToInt(GUILayout.HorizontalSlider(PageSize, 1, 100));
                            if (newPageSize != PageSize)
                            {
                                PageSize = newPageSize;
                                FireEvent();
                            }
                            BGRuntimeUtility.Label(""+PageSize, GUILayout.Width(26));
                        });
                        return false;
                    });
                }
            */
            }


            // var buttonOptions = BGRuntimeUtility.GetOptions(28, guiCustomization?.ToolbarHeaderHeight ?? BGRuntimeUtility.MinHeight);
            var buttonStyle = guiCustomization == null ? BGRuntimeStyle.Button : guiCustomization.GetToolbarStyle(BGRuntimeStyle.Button);
            var buttonOptions = new[] { GUILayout.Width(28), GUILayout.Height(buttonStyle.CalcSize(new GUIContent(">>")).y) };
            using (BGUsingRuntime.DisableGUI(page == 0))
            {
                if (GUILayout.Button(BGBinaryRuntimeResources.BGFirst.Texture, BGRuntimeStyle.Button, buttonOptions))
                {
                    page = 0;
                    Refresh();
                }
            }

            using (BGUsingRuntime.DisableGUI(page == 0))
            {
                if (GUILayout.Button(BGBinaryRuntimeResources.BGPrevious.Texture, BGRuntimeStyle.Button, buttonOptions))
                {
                    page -= 1;
                    Refresh();
                }
            }

            using (BGUsingRuntime.DisableGUI(page + 1 >= pages))
            {
                if (GUILayout.Button(BGBinaryRuntimeResources.BGNext.Texture, BGRuntimeStyle.Button, buttonOptions))
                {
                    page += 1;
                    Refresh();
                }
            }

            using (BGUsingRuntime.DisableGUI(page + 1 >= pages))
            {
                if (GUILayout.Button(BGBinaryRuntimeResources.BGLast.Texture, BGRuntimeStyle.Button, buttonOptions))
                {
                    page = pages - 1;
                    Refresh();
                }
            }

            //goto
            if (Button("Go", GUILayout.Width(buttonStyle.CalcSize(new GUIContent("Go")).x)))
            {
                var rowsNumberStr = "";
                BGRuntimeDatabaseEditor.Popup(300, 40, "Go to record #", () =>
                {
                    var exit = false;
                    BGRuntimeUtility.Horizontal(() =>
                    {
                        GUILayout.Label("Record # (0-" + (count - 1) + ")",
                            guiCustomization == null ? BGRuntimeStyle.Editor_label : guiCustomization.GetToolbarStyle(BGRuntimeStyle.Editor_label));
                        rowsNumberStr = GUILayout.TextField(rowsNumberStr,
                            guiCustomization == null ? BGRuntimeStyle.Editor_textField : guiCustomization.GetToolbarStyle(BGRuntimeStyle.Editor_textField));
                        if (Button("Go", GUILayout.Width(40)))
                        {
                            if (int.TryParse(rowsNumberStr, out var rowsNumber) && rowsNumber >= 0 && rowsNumber < count)
                            {
                                page = Mathf.FloorToInt(rowsNumber / PageSize);
                                BGRuntimeUtility.ResetHotControl();
                                FireEvent();
                                exit = true;
                            }
                        }

                        // GUILayout.FlexibleSpace();
                    });
                    return exit;
                });
            }
        }

        private void Refresh()
        {
            BGRuntimeUtility.ResetHotControl();
            FireEvent();
            GUIUtility.ExitGUI();
        }

        private void FireEvent()
        {
            OnChange?.Invoke();
        }
    }
}