/*
<copyright file="BGPaneFilterFunctionGroup.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGPaneFilterFunctionGroup : BGPaneFilterFunctionA
    {
        public BGPaneFilterFunctionGroup(BGFilterFunctionGroup @group, Action<BGFilterFunctionA> onStructureChanged)
        {
            UseScrollView = true;
            Add(new DefaultView(() =>
            {
                BGEditorUtility.Horizontal(BGStyle.Pane, () =>
                {
                    @group.Or = EditorGUILayout.Toggle("Use OR (not AND)", @group.Or, BGStyle.Editor_Toggle);
                    GUILayout.FlexibleSpace();
                    using (BGUsingEditor.DisableGUI(@group.Parent==null))
                    {
                        if (GUILayout.Button("Delete Group", BGStyle.Button))
                        {
                            @group.Parent?.Remove(@group);
                            onStructureChanged(null);
                        }
                    }

                    if (GUILayout.Button("Add Group", BGStyle.Button))
                    {
                        var functionGroup = new BGFilterFunctionGroup { Parent = @group };
                        @group.Add(functionGroup);
                        onStructureChanged(functionGroup);
                    }

                    if (GUILayout.Button("Add Function", BGStyle.Button))
                    {
                        var newFunction = new BGFilterFunction { Parent = @group };
                        @group.Add(newFunction);
                        onStructureChanged(newFunction);
                    }
                });
                OnGui();
            }));
        }

        protected virtual void OnGui()
        {
        }
    }
}