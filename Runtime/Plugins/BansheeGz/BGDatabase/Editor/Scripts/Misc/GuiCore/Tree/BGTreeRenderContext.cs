/*
<copyright file="BGTreeRenderContext.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGTreeRenderContext
    {
        public int CurrentRow;
    }

    public class BGTreeRenderViewportContext : BGTreeRenderContext
    {
        public enum ViewPortState
        {
            Header,
            ShowingData,
            Footer
        }

        public readonly int viewPortOffset;
        public readonly int viewPortLimit;
        public int viewPortFooter;
        public ViewPortState state;

        public int visibleStart = -1;
        public int visibleEnd = -1;

        public int VisibleCount
        {
            get
            {
                if (visibleStart == -1) return 0;
                if (visibleEnd == -1) return CurrentRow - visibleStart;
                return visibleEnd - visibleStart;
            }
        }

        public BGTreeRenderViewportContext(int offset, int limit, ViewPortState state)
        {
            this.viewPortOffset = offset;
            this.viewPortLimit = limit;
            this.state = state;
        }

        public void ProcessNode<T>(BGTreeNode<T> node) where T : BGObjectWithNameI
        {
            switch (state)
            {
                case ViewPortState.Header:
                    if (CurrentRow >= viewPortOffset)
                    {
                        visibleStart = CurrentRow;
                        state = ViewPortState.ShowingData;
                        if (CurrentRow > 0) GUILayout.Space(CurrentRow * BGEditorUtility.MinRowHeight);
                    }

                    break;
                case ViewPortState.ShowingData:
                    if (CurrentRow > viewPortLimit)
                    {
                        visibleEnd = CurrentRow;
                        state = ViewPortState.Footer;
                        viewPortFooter += 1;
                    }
                    break;
                case ViewPortState.Footer:
                    viewPortFooter += 1;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        public void Complete()
        {
            if (state == ViewPortState.ShowingData) visibleEnd = CurrentRow;
        }
    }
}