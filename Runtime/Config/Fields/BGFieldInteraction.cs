using System;
using System.Collections.Generic;

namespace Origine.BGDatabase
{
    public class ExprMeta
    {
        public string Params { get; set; }
        public BGEntity Expr { get; set; }
    }

    /// <summary>
    /// Field for entity name
    /// </summary>
    [FieldDescriptor(Name = "interaction", Folder = "Special", ManagerType = "Origine.BGDatabase.Editor.BGFieldManagerInteraction")]
    public class BGFieldInteraction : BGFieldCachedA<List<ExprMeta>>
    {
        public BGFieldInteraction(BGMetaEntity meta, string name) : base(meta, name)
        {
        }

        public override List<ExprMeta> this[int index]
        {
            set => throw new NotImplementedException();
            get => throw new NotImplementedException();
        }

        public override void FromBytes(int entityIndex, ArraySegment<byte> segment)
        {
            throw new NotImplementedException();
        }

        public override void FromString(int entityIndex, string value)
        {
            throw new NotImplementedException();
        }

        public override byte[] ToBytes(int entityIndex)
        {
            throw new NotImplementedException();
        }

        public override string ToString(int entityIndex)
        {
            throw new NotImplementedException();
        }

        protected override Func<BGMetaEntity, BGId, string, BGField> CreateFieldFactory()
        {
            throw new NotImplementedException();
        }
    }
}