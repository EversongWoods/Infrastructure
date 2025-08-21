/*
<copyright file="BGHistoryManager.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    [Obsolete]
    public partial class BGHistoryManager
    {
        private readonly Stack<BGView> stack = new Stack<BGView>();
        private readonly BGViewWithDelegate parentView;

        public Stack<BGView> Stack => stack;

        public BGHistoryManager(BGViewWithDelegate parentView)
        {
            this.parentView = parentView;
        }

        public void Push(string backToMessage, BGView view)
        {
            stack.Push(parentView.Delegate);
            if (view is BGEntityViewContext.ViewSource viewSource) viewSource.AssignToContext();

            if (view is CustomHistoryManagerView managerView)
            {
                managerView.OnGoBack = GoBack;
                parentView.Delegate = view;
            }
            else
                parentView.Delegate = new BGView.DefaultView(() =>
                {
                    BGEditorUtility.Horizontal(() =>
                    {
                        if (BGEditorUtility.Button("Back to " + backToMessage)) GoBack();
                    });
                    view.Gui();
                });
        }

        private void GoBack()
        {
            BGEntity ownerEntity = null;
            if (parentView.Delegate is BGTableNested nested) ownerEntity = nested.Owner; 
            parentView.Delegate = stack.Pop();
            if (parentView.Delegate is BGEntityViewContext.ViewSource viewSource) viewSource.AssignToContext();
            if (ownerEntity != null && parentView.Delegate is BGTableEntities table)
            {
                table.LastEditRequestEntityId = ownerEntity.Id;
            }
            // BGEditorUtility.ResetHotControl();
            // GUIUtility.ExitGUI();
            BGEditorUtility.ExitGui();
        }

        [Obsolete]
        public interface CustomHistoryManagerView
        {
            Action OnGoBack { set; }
        }
    }
}