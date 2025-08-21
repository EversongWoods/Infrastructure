/*
<copyright file="BGColoringRelationPane.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGColoringRelationPane : BGView
    {
        private readonly BGColoringModelCell model;
        private readonly BGButtonGroup group;
        private BGId currentId;

        public BGColoringRelationPane(BGColoringRelationList list, BGColoringModelCell model)
        {
            this.model = model;

            group = new BGButtonGroup(
                new GUIContent[] { new GUIContent("Off"), new GUIContent("On") },
                new int[] { 60, 60 },
                OnModeChange
            );

            list.OnSelect = m =>
            {
                if (m is BGEntity e) currentId = e.Id;
                else if(m==BGColoringRelationList.NoValue) currentId = BGCellColorRendererRelation.NoValueId;
                else currentId= BGId.Empty;
                
                if (!currentId.IsEmpty) group.Current = model.RelationModelNotNull.GetRelationSetting(currentId) == null ? 0 : 1;
            };
        }

        private void OnModeChange()
        {
            switch (group.Current)
            {
                case 0:
                {
                    model.RelationModelNotNull.RemoveRelationSetting(currentId);
                    break;
                }
                case 1:
                {
                    var settings = model.RelationModelNotNull.EnsureRelationSetting(currentId);
                    settings.Color = new Color(1, 0, 0, 0.2f);
                    BGColoringSettings.MarkDirty();
                    break;
                }
            }
        }

        public override void Gui()
        {
            if (currentId.IsEmpty)
            {
                BGEditorUtility.Horizontal(() =>
                {
                    BGEditorUtility.Label("<- Select entity");
                    GUILayout.FlexibleSpace();
                });
            }
            else
            {
                group.Gui();
                var settings = model.RelationModelNotNull.GetRelationSetting(currentId);
                if (settings != null)
                {
                    var newColor = EditorGUILayout.ColorField(new GUIContent("Color"), settings.Color);
                    if (settings.Color != newColor)
                    {
                        settings.Color = newColor;
                        BGColoringSettings.MarkDirty();
                    }
                }
            }
        }
    }
}