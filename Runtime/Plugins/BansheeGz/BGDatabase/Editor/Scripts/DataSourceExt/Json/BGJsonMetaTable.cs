/*
<copyright file="BGJsonMetaTable.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGJsonMetaTable : BGTableView<BGMetaEntity>
    {
        private readonly List<BGMetaEntity> metas = new List<BGMetaEntity>();
        private Texture2D includedTexture;

        private Texture2D IncludedTexture
        {
            get
            {
                if (includedTexture != null) return includedTexture;
                includedTexture = BGEditorUtility.Texture1X1(new Color(0, 1, 0, 0.14f));
                return includedTexture;
            }
        }

        public BGJsonMetaTable(BGDsJson ds) : base("Metas", null)
        {
            UseScrollView = true;
            Provider = () =>
            {
                metas.Clear();
                BGRepo.I.FindMetas(metas);
                return metas;
            };

            Add(new Column("Name")
            {
                Gui = (meta, context) =>
                {
                    var included = ds.IsMetaIncluded(meta.Id);
                    GUILayout.Label(meta.Name, BGStyle.CellLB, context.Options);

                    if (included)
                    {
                        if (BGEditorUtility.EventIsRepaint)
                            GUI.DrawTextureWithTexCoords(GUILayoutUtility.GetLastRect(), IncludedTexture, new Rect(0, 0, 1, 1));
                    }
                },
                Tooltip = () => "The name of the meta. If it's highlighted in green, it means the meta is included",
                GetWidth = () => 300
            });

            Add(new ColumnBool("Override", meta =>
            {
                var settings = ds.GetMetaSettings(meta.Id);
                return settings != null;
            }, (meta, val) =>
            {
                if (val) ds.EnsureMetaSettings(meta.Id);
                else ds.RemoveMetaSettings(meta.Id);
                BGSettingsEditor.FireChange();
            })
            {
                Tooltip = () => "If set, creates a custom setting for this meta. Use 'Include' column to include the meta",
                GetWidth = () => 80
            });

            Add(new Column("Include")
            {
                Gui = (meta, context) =>
                {
                    var settings = ds.GetMetaSettings(meta.Id);
                    if (settings == null) GUILayout.Label("", BGStyle.CellLB, context.Options);
                    else
                    {
                        var newValue = GUILayout.Toggle(settings.Included, "", BGStyle.CellToggle, context.Options);
                        if (settings.Included != newValue)
                        {
                            settings.Included = newValue;
                            BGSettingsEditor.FireChange();
                        }
                    }
                },
                Tooltip = () => "Includes the meta if 'Override' is toggled on.",
                GetWidth = () => 80
            });
        }
    }
}