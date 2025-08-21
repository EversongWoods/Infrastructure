/*
<copyright file="BGMetaToolProvider.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGMetaToolProvider
    {
        private List<BGMetaToolGroup> AllGroups
        {
            get
            {
                var result = new List<BGMetaToolGroup>
                {
                    new BGMetaToolGroup
                    (
                        new BGMetaToolReorder(),
                        new BGMetaToolMoveUp(),
                        new BGMetaToolMoveDown()
                    ),
                    new BGMetaToolGroup
                    (
                        new BGMetaToolConvertNestedToRow(),
                        new BGMetaToolConvertRowToNested()
                    ),
                    new BGMetaToolGroup
                    (
                        new BGMetaToolClearEntityNames(),
                        new BGMetaToolDuplicate(),
                        new BGMetaToolDataStructureExtraction()
                    )
                };
                return result;
            }
        }

        public List<BGMetaToolGroup> Provide(BGMetaEntity meta)
        {
            var groups = AllGroups;
            for (var i = groups.Count - 1; i >= 0; i--)
            {
                var group = groups[i];
                var tools = group.Tools;
                for (var j = tools.Count - 1; j >= 0; j--)
                {
                    if (!tools[j].Comply(meta)) tools.RemoveAt(j);
                }
                if (group.Tools.Count == 0) groups.RemoveAt(i);
            }

            return groups;
        }
    }
}