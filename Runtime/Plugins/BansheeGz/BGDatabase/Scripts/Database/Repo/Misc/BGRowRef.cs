/*
<copyright file="BGRowRef.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase
{
    /// <summary>
    /// Row reference (used by multi-threaded addon)
    /// </summary>
    public struct BGRowRef : IEquatable<BGRowRef>
    {
        public static BGRowRef Empty = new BGRowRef(BGId.Empty, BGId.Empty);

        private readonly BGId metaId;
        private readonly BGId entityId;

        public BGId MetaId => metaId;

        public BGId EntityId => entityId;

        public bool IsEmpty => metaId.IsEmpty && entityId.IsEmpty;

        public BGRowRef(BGId metaId, BGId entityId)
        {
            this.metaId = metaId;
            this.entityId = entityId;
        }

        public BGRowRef(string jsonString)
        {
            var fromJson = JsonUtility.FromJson<JsonConfig>(jsonString);
            BGId.TryParse(fromJson.MetaId, out metaId);
            BGId.TryParse(fromJson.EntityId, out entityId);
        }

        public BGRowRef(BGEntity entity)
        {
            metaId = entity.MetaId;
            entityId = entity.Id;
        }

        public BGRowRef(ArraySegment<byte> segment)
        {
            metaId = new BGId(segment.Array, segment.Offset);
            entityId = new BGId(segment.Array, segment.Offset + 16);
        }

        public BGRowRef(byte[] array, int offset)
        {
            metaId = new BGId(array, offset);
            entityId = new BGId(array, offset + 16);
        }

        public BGEntity GetEntity(BGRepo repo) => repo.GetMeta(metaId)?.GetEntity(entityId);

        //================================= serialization
        [Serializable]
        private class JsonConfig
        {
            public string MetaId;
            public string EntityId;
        }

        public string ToJson()
        {
            return JsonUtility.ToJson(new JsonConfig
            {
                MetaId = metaId.ToString(),
                EntityId = entityId.ToString()
            });
        }

        public string ToString(BGRepo repo)
        {
            if (repo == null) return ToString();
            var e = GetEntity(repo);
            if (e == null) return "[not found]";
            return e.MetaName + '.' + e.Name;
        }

        public byte[] ToBytes()
        {
            var result = new byte[32];
            metaId.ToByteArray(result, 0);
            entityId.ToByteArray(result, 16);
            return result;
        }

        //================================= Equality members
        public bool Equals(BGRowRef other) => metaId.Equals(other.metaId) && entityId.Equals(other.entityId);

        public override bool Equals(object obj) => obj is BGRowRef other && Equals(other);

        public override int GetHashCode()
        {
            unchecked
            {
                return (metaId.GetHashCode() * 397) ^ entityId.GetHashCode();
            }
        }

        public static bool operator ==(BGRowRef left, BGRowRef right) => left.Equals(right);

        public static bool operator !=(BGRowRef left, BGRowRef right) => !left.Equals(right);


        //================================= Misc
        public bool IsMatch(BGEntity entity)
        {
            if (entity == null) return metaId.IsEmpty && entityId.IsEmpty;
            return entity.MetaId == metaId && entity.Id == entityId;
        }

        public override string ToString() => metaId.ToString() + '.' + entityId;
    }
}