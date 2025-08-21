/*
<copyright file="BGRuntimeEditorFieldSettings.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    public class BGRuntimeEditorFieldSettings
    {
        private BGRuntimeEditorItemStateEnum state;

        public BGRuntimeEditorItemStateEnum State
        {
            get => state;
            set => state = value;
        }
    }
}