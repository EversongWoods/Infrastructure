using GameDevWare.Dynamic.Expressions;
using GameDevWare.Dynamic.Expressions.CSharp;

using Origine;

using System;
using System.Text;

namespace Origine.BGDatabase
{
    /// <summary>
    /// Field for entity name
    /// </summary>
    [FieldDescriptor(Name = "formula", Folder = "Special", ManagerType = "Origine.BGDatabase.Editor.BGFieldManagerExpression")]
    public class BGFieldExpression : BGFieldCachedClassA<UnboundExpression>
    {
        private static readonly BGBinaryWriter Writer = new BGBinaryWriter(1024);
        private static readonly BGBinaryReader Reader = new BGBinaryReader(null);

        public BGFieldExpression(BGMetaEntity meta, string name)
            : base(meta, name)
        {
        }

        private BGFieldExpression(BGMetaEntity meta, BGId id, string name)
            : base(meta, id, name)
        {
        }

        //================================================================================================
        //                                              Serialization
        //================================================================================================
        /// <inheritdoc />
        public override byte[] ToBytes(int entityIndex)
        {
            Writer.Clear();
            var result = this[entityIndex];
            var resultStr = result.SyntaxTree.Format();
            var resultArray = Encoding.UTF8.GetBytes(resultStr);
            Writer.AddByteArray(resultArray);
            return Writer.ToArray();
        }

        /// <inheritdoc />
        public override void FromBytes(int entityIndex, ArraySegment<byte> segment)
        {
            Reader.Reset(segment);
            var array = BGUtil.ToArray(Reader.ReadByteArray());
            var str = Encoding.UTF8.GetString(array);
            FromString(entityIndex, str);
            Reader.Dispose();
        }

        /// <inheritdoc />
        public override string ToString(int entityIndex)
        {
            var result = this[entityIndex];
            return result?.ToString() ?? string.Empty;
        }

        /// <inheritdoc />
        public override void FromString(int entityIndex, string value)
        {
            if (string.IsNullOrEmpty(value))
                ClearValueNoEvent(entityIndex);

            this[entityIndex] = value.ConvertToExpression();
        }

        protected override bool AreStoredValuesEqual(UnboundExpression myValue, UnboundExpression otherValue)
        {
            return string.Equals(myValue?.SyntaxTree?.Format(), otherValue?.SyntaxTree?.Format(), StringComparison.OrdinalIgnoreCase);
        }

        //================================================================================================
        //                                              Factory
        //================================================================================================
        protected override Func<BGMetaEntity, BGId, string, BGField> CreateFieldFactory()
        {
            return (meta, id, name) => new BGFieldExpression(meta, id, name);
        }
    }
}