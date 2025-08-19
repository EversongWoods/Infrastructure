/*
<copyright file="BGIdList.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

namespace Origine.BGDatabase
{
    /// <summary>
    /// serializable list with BGId
    /// </summary>
    [Serializable]
    public partial class BGIdList : List<BGId>, ISerializationCallbackReceiver
    {
        public List<string> values = new List<string>();

        public BGIdList()
        {
        }

        public BGIdList([NotNull] IEnumerable<BGId> collection) : base(collection)
        {
        }

        public void OnBeforeSerialize()
        {
            values.Clear();
            foreach (var val in this) values.Add(val.ToString());
        }

        public void OnAfterDeserialize()
        {
            foreach (var val in values) Add(new BGId(val));
            values.Clear();
        }
    }
}