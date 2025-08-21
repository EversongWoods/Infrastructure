/*
<copyright file="BGPager.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    //layout version of pager
    public partial class BGPager<T> : BGView //where T : BGObjectI
    {
        private const int DefaultPageSize = 30;

        //================================================================================================
        //                                              Events
        //================================================================================================
        public event Action StateChanged;

        //================================================================================================
        //                                              fields
        //================================================================================================

        private readonly GUIContent pageContent;

        public int PageSize
        {
            get
            {
                if (SizeGetter == null) return DefaultPageSize;
                var pageSize = SizeGetter();
                if (pageSize <= 0) return DefaultPageSize;
                return pageSize;
            }
            set => SizeSetter?.Invoke(value);
        }

//        private GUIStyle valueStyle;

        public Func<int> SizeGetter;
        public Action<int> SizeSetter;

        private readonly List<T> result = new List<T>();
        private int count;
        private int lastCount;
        private int page;
        private Func<int> totalProvider;
        public bool DisableGoButton;
        public int Page
        {
            get => page;
            set
            {
                page = value;
                FireEvent();
            }
        }

        public BGPager(Func<int> totalProvider = null, BGPager<T> source = null)
        {
            this.totalProvider = totalProvider;
            pageContent = new GUIContent("Page:", "Pagination widget. Current page/Total pages, [Filtered rows (if any)/Total rows], rows per page.");
            if (source != null)
                if (totalProvider() > PageSize * source.page)
                    page = source.page;
        }

        //================================================================================================
        //                                              Gui
        //================================================================================================

        public override void Gui()
        {
            //Gui is called before Filter! Any fix for this?
            if (totalProvider != null && count > totalProvider()) count = totalProvider();

//            BGEditorUtility.Assign(ref valueStyle, () => new GUIStyle(EditorStyles.label) {richText = true});

            var pages = (int)Mathf.Ceil(count / (float)PageSize);
            if (Page + 1 > pages && pages > 0) Page = pages - 1;

            BGEditorUtility.Horizontal(() =>
            {
                BGEditorUtility.Label(pageContent);
                BGEditorUtility.IntFieldDelayed(page + 1, BGStyle.Editor_textField, i =>
                {
                    if (i <= 0 || i > pages) return;
                    page = i - 1;
                    FireEvent();
                }, BGEditorUtility.GetOptions(30, 18));

/*
                var pagesText = new GUIContent("/ <color=#0398d5ff>" + (pages == 0 ? 1 : pages) + "</color>", "Number of pages");
                GUILayout.Label(pagesText, valueStyle, GUILayout.Width(valueStyle.CalcSize(pagesText).x));
                var countText = new GUIContent("[<color=#0398d5ff>" + count + "</color>]", "Total number of rows");
                GUILayout.Label(countText, valueStyle, GUILayout.Width(valueStyle.CalcSize(countText).x));
*/
                var totalPagesText = new GUIContent("/ " + (pages == 0 ? 1 : pages), "Number of pages");
                var totalPagesStyle = BGStyle.Editor_label;
                var totalPagesWidth = totalPagesStyle.CalcSize(totalPagesText).x;
//                totalPagesWidth = Math.Max(totalPagesWidth, 26);
                GUILayout.Label(totalPagesText, totalPagesStyle, GUILayout.Width(totalPagesWidth));


                var filtered = totalProvider != null && totalProvider() != count;
                var totalStyle = filtered ? new GUIStyle(BGStyle.Editor_label) { normal = { textColor = Color.red } } : BGStyle.Editor_label;
                var totalText = new GUIContent("[" + (filtered ? count + "/" + totalProvider() : "" + count) + "]", "Total number of rows");
                var totalWidth = totalStyle.CalcSize(totalText).x;
//                totalWidth = Math.Max(totalWidth, 40);
                GUILayout.Label(totalText, totalStyle, GUILayout.Width(totalWidth));

                using (BGUsingEditor.DisableGUI(SizeSetter == null))
                {
                    BGEditorUtility.IntFieldDelayed(PageSize, BGStyle.Editor_textField, i =>
                    {
                        if (i <= 0) return;
                        PageSize = i;
                        FireEvent();
                    }, BGEditorUtility.GetOptions(30, 18));
                }


                using (BGUsingEditor.DisableGUI(page == 0))
                {
                    if (GUILayout.Button(BGBinaryResources.BGFirst.Texture, BGStyle.Button, BGEditorUtility.GetOptions(28, BGEditorUtility.ToolbarHeight)))
                    {
                        page = 0;
                        Refresh();
                    }
                }

                using (BGUsingEditor.DisableGUI(page == 0))
                {
                    if (GUILayout.Button(BGBinaryResources.BGPrevious.Texture, BGStyle.Button, BGEditorUtility.GetOptions(28, BGEditorUtility.ToolbarHeight)))
                    {
                        page -= 1;
                        Refresh();
                    }
                }

                using (BGUsingEditor.DisableGUI(page + 1 >= pages))
                {
                    if (GUILayout.Button(BGBinaryResources.BGNext.Texture, BGStyle.Button, BGEditorUtility.GetOptions(28, BGEditorUtility.ToolbarHeight)))
                    {
                        page += 1;
                        Refresh();
                    }
                }

                using (BGUsingEditor.DisableGUI(page + 1 >= pages))
                {
                    if (GUILayout.Button(BGBinaryResources.BGLast.Texture, BGStyle.Button, BGEditorUtility.GetOptions(28, BGEditorUtility.ToolbarHeight)))
                    {
                        page = pages - 1;
                        Refresh();
                    }
                }

                //goto
                if (!DisableGoButton)
                {
                    if (GUILayout.Button("Go", BGStyle.Button, BGEditorUtility.GetOptions(28, BGEditorUtility.ToolbarHeight)))
                    {
                        var rowsNumber = 0;
                        BGPopup.Popup("Go to record #", 300, 100, popup =>
                        {
                            rowsNumber = EditorGUILayout.IntField("Record # (0-" + (count - 1) + ")", rowsNumber, BGStyle.Editor_textField);
                            BGEditorUtility.Horizontal(() =>
                            {
                                GUILayout.FlexibleSpace();
                                if (BGEditorUtility.Button("Go", 88))
                                {
                                    BGEditorUtility.ExitIf(rowsNumber < 0, "Invalid row number $. It should be more than 0", rowsNumber);
                                    BGEditorUtility.ExitIf(rowsNumber >= count, "Invalid row number $. It should be less than $", rowsNumber, count);
                                    page = Mathf.FloorToInt(rowsNumber / PageSize);
                                    popup.Close();
                                    BGEditorUtility.ResetHotControl();
                                    FireEvent();
                                }
                            });
                        });
                    }
                }
            });
        }

        private void Refresh()
        {
            GUIUtility.hotControl = 0;
            GUIUtility.keyboardControl = 0;
            FireEvent();
            GUIUtility.ExitGUI();
        }

        public virtual List<T> Filter(List<T> entities)
        {
            count = entities?.Count ?? 0;

            var pageSize = PageSize;

            if (pageSize * page >= count) page = Mathf.FloorToInt(count / (float)pageSize);

            result.Clear();
            var start = page * pageSize;
            var end = start + pageSize > count ? count : start + pageSize;
            for (var i = start; i < end; i++) result.Add(entities[i]);
            return result;
        }

        //================================================================================================
        //                                              Misc
        //================================================================================================

        public void Sync(T current, System.Collections.Generic.List<T> list)
        {
            if (list == null) return;
            var index = list.IndexOf(current);
            if (index < 0) return; //no match

            page = Mathf.FloorToInt(index / (float)PageSize);
            FireEvent();
        }

        private void FireEvent() => StateChanged?.Invoke();
    }
}