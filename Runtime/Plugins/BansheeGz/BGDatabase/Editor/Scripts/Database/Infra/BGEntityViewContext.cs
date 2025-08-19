/*
<copyright file="BGEntityViewContext.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public partial class BGEntityViewContext
    {
        public enum ModeEnum
        {
            Table,
            Editor
        }

        public readonly BGHistoryManager HistoryManager;
        private readonly ModeEnum mode;
        public ViewSource Widget;

        public ModeEnum Mode => mode;

        public BGEntityViewContext(ModeEnum mode, BGHistoryManager historyManager)
        {
            HistoryManager = historyManager;
            this.mode = mode;
        }

        public void SetLastUpdatedFieldId(BGId fieldId)
        {
            if (Widget != null) Widget.LastChangedFieldId = fieldId;
        }

        public void SetLastEditRequestEntityId(BGId entityId, BGId fieldId)
        {
            if (Widget == null) return;
            Widget.LastEditRequestEntityId = entityId;
            Widget.LastEditRequestFieldId = fieldId;
        }

        public interface ViewSource
        {
            BGId LastChangedFieldId { set; }
            BGId LastEditRequestEntityId { get; set; }
            BGId LastEditRequestFieldId { get; set; }
            void AssignToContext();
        }
    }
}