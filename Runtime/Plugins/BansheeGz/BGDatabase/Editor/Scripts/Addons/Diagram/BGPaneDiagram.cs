/*
<copyright file="BGPaneDiagram.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGPaneDiagram : BGAddonPane<BGAddonDiagram>
    {
        protected override string Description => "Diagram addon let you review database structure as a graph.";

        protected override string HelpUrl => "http://www.Origine.com/BGDatabase/Addons/Diagram/";

        protected override void GuiEnabled(BGAddonDiagram addon)
        {
            if (BGEditorUtility.Button("Edit graph", 100)) BGDiagramWindow.OpenWindow(addon);

        }
        
        protected override bool Disable()
        {
            if (!BGEditorUtility.Confirm("Disabling this addon will remove graph view layout! Are you sure?")) return false;

            return true;
        }

    }
}