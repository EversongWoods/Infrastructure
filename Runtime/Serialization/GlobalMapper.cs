using Origine.LiteDB;

using UnityEngine;

namespace Origine
{
    public static class BsonMapperBuilder
    {
        [RuntimeInitializeOnLoadMethod]
        internal static void Build()
        {
            BsonMapper.Global.Entity<Vector2>().Require(x => x.x).Require(y => y.y);
            BsonMapper.Global.Entity<Vector2Int>().Require(x => x.x).Require(y => y.y);

            BsonMapper.Global.Entity<Vector3>().Require(x => x.x).Require(y => y.y).Require(z => z.z);
            BsonMapper.Global.Entity<Vector3Int>().Require(x => x.x).Require(y => y.y).Require(z => z.z);

            BsonMapper.Global.Entity<Quaternion>().Require(x => x.x).Require(y => y.y).Require(z => z.z).Require(w => w.w);
            BsonMapper.Global.Entity<Color>().Require(x => x.r).Require(x => x.g).Require(x => x.b).Require(x => x.a);
        }
    }
}
