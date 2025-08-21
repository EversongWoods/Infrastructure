/*
<copyright file="BGLiveUpdateHttpHeadersTable.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGLiveUpdateHttpHeadersTable : BGLiveUpdateParametersTableA<BGLiveUpdateUrl.HttpHeader>
    {
        public BGLiveUpdateHttpHeadersTable(BGLiveUpdateUrl url) : base("Http headers", null)
        {
            Provider = () => url.HttpHeaders;
            OnAdd = () => url.AddHttpHeader("NewHeader", "");
        }
        protected override void OnDelete(BGLiveUpdateUrl.HttpHeader obj) => url.RemoveHttpHeader(obj);
    }
}