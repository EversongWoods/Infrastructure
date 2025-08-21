/*
<copyright file="BGMetaListViewModel.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Reflection;

namespace Origine.BGDatabase.Editor
{
    [Obfuscation(Exclude = true, ApplyToMembers = true)]
    [Serializable]
    public class BGMetaListViewModel
    {
        public List<string> Objects = new List<string>();
        public List<string> Hidden = new List<string>();

        public string Id;
        public string Name;

        public bool IsHidden(BGMetaEntity meta) => Hidden != null && Hidden.Contains(meta.Id.ToString());

        protected bool Equals(BGMetaListViewModel other) => Id == other.Id;

        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != GetType()) return false;
            return Equals((BGMetaListViewModel)obj);
        }

        public override int GetHashCode() => Id.GetHashCode();

        public static bool operator ==(BGMetaListViewModel left, BGMetaListViewModel right) => Equals(left, right);

        public static bool operator !=(BGMetaListViewModel left, BGMetaListViewModel right) => !Equals(left, right);
    }
}