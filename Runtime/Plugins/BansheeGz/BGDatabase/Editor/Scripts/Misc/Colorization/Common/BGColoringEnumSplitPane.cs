/*
<copyright file="BGColoringEnumSplitPane.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public class BGColoringEnumSplitPane : BGSplitPane<BGColoringEnumList, BGColoringEnumPane>
    {
        public Type enumType;
        public BGColoringModelCell model;

        internal BGColoringEnumSplitPane(BGColoringModelCell model, Type enumType) : base(null, null)
        {
            this.model = model;
            this.enumType = enumType;
            var list = new BGColoringEnumList(enumType);
            LeftView = list;
            RightView = new BGColoringEnumPane(list, model);
            SetLeftWidth(160);
        }
    }
}