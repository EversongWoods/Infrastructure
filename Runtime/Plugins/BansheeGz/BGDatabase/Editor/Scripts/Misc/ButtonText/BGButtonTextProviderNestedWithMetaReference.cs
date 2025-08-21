/*
<copyright file="BGButtonTextProviderNestedWithMetaReference.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    //used by partition addon
    public class BGButtonTextProviderNestedWithMetaReference : BGButtonTextProviderI, BGButtonTextProviderInitializableI
    {
        private const int MaxCount = 10;
        private BGFieldMetaReference relationField;


        public BGButtonTextResponse GetButtonText(BGButtonTextRequest request)
        {
            var response = new BGButtonTextResponse();
            if (!(request.Field is BGFieldNested nested))
            {
                response.Text = "ERROR: field is not a nested field!";
                return response;
            }

            if (relationField == null)
            {
                response.Text = "ERROR: Can not find BGFieldMetaReference field!";
                return response;
            }

            var entity = request.Entity;
            var list = nested[entity.Index];
            if (list == null || list.Count == 0) response.Text = "No value";
            else
            {
                response.Text = $"[{list.Count}]: ";
                for (var i = 0; i < list.Count && i < MaxCount; i++)
                {
                    if (i != 0) response.Text += " | ";
                    var relatedEntity = list[i];
                    var value = relationField[relatedEntity.Index];
                    if (value == null) response.Text += "[none]";
                    else response.Text += value.Name;
                }

                if (list.Count > MaxCount) response.Text += " ...";
            }

            return response;
        }

        public void Init(BGButtonTextInitRequest initRequest)
        {
            if (!(initRequest.Field is BGFieldNested nested)) return;
            var nestedMeta = nested.NestedMeta;
            relationField = (BGFieldMetaReference)nestedMeta.FindField(field => field is BGFieldMetaReference);
        }
    }
}