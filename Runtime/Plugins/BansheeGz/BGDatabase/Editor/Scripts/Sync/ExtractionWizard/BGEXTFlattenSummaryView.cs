/*
<copyright file="BGEXTFlattenSummaryView.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGEXTFlattenSummaryView : BGView
    {
        private enum StateEnum
        {
            TopOffset,
            InsideView,
            BottomOffset
        }


        private readonly BGEXTSummaryTable summaryTable;
        private readonly BGScrollView.DefaultScrollView scrollView;
        private int scrollPosition;
        private int viewPortHeight;

        public BGEXTFlattenSummaryView(BGEXTSummaryTable summaryTable)
        {
            this.summaryTable = summaryTable;
            scrollView = new BGScrollView.DefaultScrollView(ShowData, false, false);
        }

        public override void Gui()
        {
            scrollView.Gui();
        }

        private void ShowData()
        {
            if (BGEditorUtility.EventIsLayout)
            {
                scrollPosition = (int)scrollView.Position.y;
                viewPortHeight = (int)(BGImportStructureWizard.I.position.size.y - BGImportStructureWizard.ButtonHeight * 2 - BGEditorUtility.MinRowHeight);
            }

            var state = StateEnum.TopOffset;
            var cursor = 0;
            var bottomSpace = 0;
            var tables = summaryTable.Provider();
            foreach (var table in tables)
            {
                var tableHeight = table.ContentHeight;
                var nextCursor = cursor + tableHeight;
                switch (state)
                {
                    case StateEnum.TopOffset:
                        if (nextCursor > scrollPosition)
                        {
                            if (cursor > 0) GUILayout.Space(cursor);
                            state = StateEnum.InsideView;
                            table.Gui();
                        }

                        break;
                    case StateEnum.InsideView:
                        if (cursor >= scrollPosition + viewPortHeight)
                        {
                            bottomSpace += tableHeight;
                            state = StateEnum.BottomOffset;
                        }
                        else table.Gui();

                        break;
                    case StateEnum.BottomOffset:
                        bottomSpace += tableHeight;
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }

                cursor = nextCursor;
            }

            if (bottomSpace > 0) GUILayout.Space(bottomSpace);
        }
    }
}