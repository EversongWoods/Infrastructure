/*
<copyright file="BGButtonTextProviderNestedWithRelation.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    [BGButtonTextProvider(Name = "NestedWithRelation", Description = "Use on nested field. The first single relation field is used to get the name of the row " +
                                                                     "(or use relationName parameter to set relation name explicitly)", BuiltIn = true)]
    public class BGButtonTextProviderNestedWithRelation : BGButtonTextProviderI, BGButtonTextProviderInitializableI, BGButtonTextProviderWithParameters
    {
        private const string RelNameParam = "relationName";
        private const int MaxCount = 10;
        private BGField relationField;

        public string[] Parameters => new[] { RelNameParam };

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
                response.Text = "ERROR: Can not find relational field!";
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
                    var value = (BGEntity)relationField.GetValue(relatedEntity.Index);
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

            var nestedMeta = (BGMetaNestedContract)nested.NestedMeta;
            if (initRequest.Parameters != null && initRequest.Parameters.TryGetValue(RelNameParam, out var relName) && !string.IsNullOrEmpty(relName))
            {
                var field = nestedMeta.GetField(relName, false);
                if (field != null && (field is BGFieldRelationSingleContract || field is BGFieldManyRelationsSingleContract)) relationField = field;
            }
            else
            {
                //automapping
                var fields = nestedMeta.FindFields();
                foreach (var field in fields)
                {
                    switch (field)
                    {
                        case BGFieldRelationSingleContract relS:
                        {
                            if (relS.Id == nestedMeta.OwnerRelationId) continue;
                            relationField = field;
                            return;
                        }
                        case BGFieldManyRelationsSingleContract relMS:
                        {
                            relationField = field;
                            return;
                        }
                    }
                }
            }
        }
    }
}