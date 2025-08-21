/*
<copyright file="BGMetaListViewModel.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.EF
{
    [Serializable]
    public class BGMetaListViewModel 
    {
        public List<string> Objects = new List<string>();
        public List<string> Hidden = new List<string>();

        public string Id;
        public string Name;

        public bool IsHidden(BGMetaEntity meta)
        {
            return Hidden != null && Hidden.Contains(meta.Id.ToString());
        }

        protected bool Equals(BGMetaListViewModel other)
        {
            return Id == other.Id;
        }

        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != this.GetType()) return false;
            return Equals((BGMetaListViewModel) obj);
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }

        public static bool operator ==(BGMetaListViewModel left, BGMetaListViewModel right)
        {
            return Equals(left, right);
        }

        public static bool operator !=(BGMetaListViewModel left, BGMetaListViewModel right)
        {
            return !Equals(left, right);
        }
    }
}