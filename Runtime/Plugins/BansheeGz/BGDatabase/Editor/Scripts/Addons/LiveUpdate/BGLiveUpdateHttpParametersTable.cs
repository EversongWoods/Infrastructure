/*
<copyright file="BGLiveUpdateHttpParametersTable.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGLiveUpdateHttpParametersTable : BGLiveUpdateParametersTableA<BGLiveUpdateUrl.HttpParameter>
    {
        public BGLiveUpdateHttpParametersTable(BGLiveUpdateUrl url) : base("Http parameters", url)
        {
            Provider = () => url.HttpParameters;
            OnAdd = () => url.AddHttpParameter("NewParam", "");
        }

        protected override void OnDelete(BGLiveUpdateUrl.HttpParameter obj) => url.RemoveHttpParameter(obj);
    }
}