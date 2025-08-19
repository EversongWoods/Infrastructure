/*
<copyright file="BGHashtableIdKey.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;

namespace Origine.BGDatabase
{
    /// <summary>
    /// serializable dictioinary with BGId key
    /// </summary>
    [Serializable]
    public partial class BGHashtableIdKey<T> : BGHashtableForSerialization<BGId, T>
    {
        public List<string> myKeys = new List<string>();

        protected override void FromKeys()
        {
            myKeys.Clear();
            foreach (var key in keys) myKeys.Add(key.ToString());
        }

        protected override void ToKeys()
        {
            foreach (var key in myKeys) keys.Add(new BGId(key));
            myKeys.Clear();
        }
    }
}