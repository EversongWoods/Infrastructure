/*
<copyright file="BGMergeTable.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGMergeTable : BGMergeTableA
    {
        private readonly Func<BGRepo> repo1Provider;
        private readonly Func<BGRepo> repo2Provider;

        private bool updateRequested;
        private bool showChangedOrder;
        private readonly GUIContent showChangedOrderContent;
        private bool rebuilding;

        public bool Rebuilding => rebuilding;

        public int Count => list?.Count ?? 0;


        public bool Valid
        {
            get
            {
                if (updateRequested) Rebuild();
                return repo1Provider() != null && repo2Provider() != null;
            }
        }


        public BGMergeTable(Func<BGRepo> repo1Provider, Func<BGRepo> repo2Provider) : base("List of changes")
        {
            // UseScrollView = true;
            this.repo1Provider = repo1Provider;
            this.repo2Provider = repo2Provider;
            AddColumns();
            RequestUpdate();
            showChangedOrderContent = new GUIContent("Show changes in ordering", "Search for changes in physical order of Metas, Fields and Entities");

            OnReturn = Rebuild;
        }

        protected override void AdditionalHeader()
        {
            if (customGui != null) return;
            BGEditorUtility.Horizontal(new GUIStyle(BGStyle.TableBack) { padding = new RectOffset(0, 0, 1, 1) }, () =>
            {
                BGEditorUtility.Toggle(showChangedOrderContent, showChangedOrder, b =>
                {
                    showChangedOrder = b;
                    Rebuild();
                }, GUILayout.Width(140));
                GUILayout.FlexibleSpace();
            });
        }

        public void RequestUpdate() => updateRequested = true;

        private void Rebuild()
        {
            updateRequested = false;
            customGui = null;

            list?.Clear();
            if (!Valid) return;

            updateRequested = false;

            rebuilding = true;
            BGEditorUtility.InvokeDelayed(1, () =>
            {
                try
                {
                    list = new BGMerger(showChangedOrder).Merge(repo1Provider(), repo2Provider());
                    Provider = () => list;
                    updateRequested = false;
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                }
                finally
                {
                    rebuilding = false;
                    BGRepoWindow.RepaintInstance();
                }
            }, null);
        }

        public override void Gui()
        {
            if (updateRequested) Rebuild();

            if (rebuilding)
            {
                GUILayout.Label("searching...", BGStyle.Attention);
                return;
            }

            if (!Valid)
            {
                GUILayout.Label("Please choose both databases", BGStyle.Attention);
                return;
            }
            base.Gui();
        }

        private void AddColumns()
        {

            AddColumn(new Column("Apply")
            {
                GetWidth = () => 80,
                Tooltip = () => "Click to apply the changes",
                Gui = (model, context) =>
                {
                    if (!GUILayout.Button("Apply", BGStyle.CellButton, context.Options)) return;

                    BGEditorUtility.CatchException(() =>
                    {
                        var oldCount = Provider().Count;
                        model.Apply();
                        BGEditorUtility.FireAnyChangeAndMarkDirtyKeysAndIndexes(repo1Provider());
                        Rebuild();
                        var newCount = Provider().Count;
                        BGEditorUtility.ExitOkIf(newCount != 0 && newCount != oldCount - 1, "Rows were changed. Please review carefully");
                    });
                    GUIUtility.ExitGUI();
                }
            });
        }


 
    }
}