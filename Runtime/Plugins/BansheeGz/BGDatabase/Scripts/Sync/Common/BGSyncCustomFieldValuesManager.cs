/*
<copyright file="BGSyncFieldValuesManager.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;

namespace Origine.BGDatabase
{
    public class BGSyncCustomFieldValuesManager
    {
        private readonly Dictionary<BGId,IFieldValueProvider> fieldId2Provider = new Dictionary<BGId,IFieldValueProvider>(); 
        private readonly Dictionary<BGId,IFieldValueParser> fieldId2Parser = new Dictionary<BGId,IFieldValueParser>();

        public bool HasAny => fieldId2Provider.Count != 0 || fieldId2Parser.Count != 0;

        public IFieldValueProvider GetValueProvider(BGId fieldId) => BGUtil.Get(fieldId2Provider, fieldId);
        public IFieldValueParser GetValueParser(BGId fieldId) => BGUtil.Get(fieldId2Parser, fieldId);

        public void AddValueProvider(BGId fieldId, IFieldValueProvider provider) => fieldId2Provider[fieldId] = provider;
        public void AddValueParser(BGId fieldId, IFieldValueParser parser) => fieldId2Parser[fieldId] = parser;

        public void Clear()
        {
            fieldId2Provider.Clear();   
            fieldId2Parser.Clear();   
        }
        public interface IFieldValueProvider
        {
            string ToString(BGField field, int entityIndex);
        }
        public interface IFieldValueParser
        {
            void ToDatabase(BGEntity entity, string formattedValue, string unformattedValue);
        }
    }
}