/*
<copyright file="BGEntityColumnReference.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGEntityColumnReference 
    {
        private readonly string columnId;

        public string ColumnId => columnId;
        public string Name { get; }

        public BGEntityColumnReference(BGId id, string name) : this(id.ToString(), name){}
        public BGEntityColumnReference(BGField field) : this(field.Id.ToString(), field.Name){}
        public BGEntityColumnReference(string id, string name)
        {
            columnId = id;
            Name = name;
        }
        protected bool Equals(BGEntityColumnReference other)
        {
            return columnId.Equals(other.columnId);
        }

        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != GetType()) return false;
            return Equals((BGEntityColumnReference)obj);
        }

        public override int GetHashCode()
        {
            return columnId.GetHashCode();
        }

        public static bool operator ==(BGEntityColumnReference left, BGEntityColumnReference right)
        {
            return Equals(left, right);
        }

        public static bool operator !=(BGEntityColumnReference left, BGEntityColumnReference right)
        {
            return !Equals(left, right);
        }
    }
}