/*
<copyright file="BGRuntimeEntityTools.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/


using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase
{
    public class BGRuntimeEntityTools
    {
        private static List<BGRuntimeEntityTool> tools;

        private static List<BGRuntimeEntityTool> GetTools(BGRuntimeEntitiesTable table)
        {
                if (tools != null) return tools;
                tools = new List<BGRuntimeEntityTool>();
                var subTypes = BGUtil.GetAllSubTypes(typeof(BGRuntimeEntityTool));
                if (subTypes != null)
                {
                    foreach (var subType in subTypes)
                    {
                        try
                        {
                            var tool = (BGRuntimeEntityTool) Activator.CreateInstance(subType);
                            tool.Table = table;
                            tool.Init();
                            if (tool.Enabled) tools.Add(tool);
                        }
                        catch
                        {
                            //ignore
                        }
                    }
                }

                return tools;
        }


        private readonly BGRuntimeDropDownList<BGRuntimeEntityTool> toolsList;

        private readonly BGRuntimeEditorHideGui hideGui;
        public BGRuntimeEntityTools(BGRuntimeEntitiesTable table)
        {
            this.hideGui = table.context.hideGui;
            
            toolsList = new BGRuntimeDropDownList<BGRuntimeEntityTool>(
                tool => GUILayout.Button("Tools", table.context.guiCustomization.GetToolbarStyle(BGRuntimeStyle.Button)/*, BGRuntimeUtility.GetOptions(80, table.context.guiCustomization.ToolbarHeaderHeight)*/),
                tool =>
                {
                    if (tool.IsHidden(hideGui)) return false;
                    return GUILayout.Button(tool.Name, table.context.guiCustomization.GetToolbarStyle(BGRuntimeStyle.Button));
                },
                () => GetTools(table)
            ) {ManualClosing = true};
            toolsList.OnChange += () => toolsList.Current.OnChoose();
            
            
        }

        public void Gui()
        {
            if (hideGui.HideTools) return;
            toolsList.Gui();
        }

        public static void Reset()
        {
            tools = null;
        }
    }
}