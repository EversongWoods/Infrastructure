using System;
using System.Text;
using UnityEngine;

namespace Origine.BGDatabase
{
    [FieldDescriptor(Name = "bool2D", Folder = "Special", ManagerType = "Origine.BGDatabase.Editor.BGFieldManagerBool2d")]
    public class BGFieldBool2d : BGFieldCachedClassA<bool[,]>, BGBinaryBulkLoaderClass
    {
        public const ushort CodeType = 113;

        private static readonly BGBinaryReader reusableReader = new BGBinaryReader(null);

        //because of reusableReader
        public override bool SupportMultiThreadedLoading => false;

        /// <inheritdoc/>
        public override ushort TypeCode => CodeType;

        private int defaultRows = 1;
        private int defaultColumns = 1;
        private bool swapAxis;

        public int DefaultRows
        {
            get => defaultRows;
            set
            {
                if (defaultRows == value) return;
                defaultRows = Math.Max(1, value);
                events.MetaWasChanged(Meta);
            }
        }

        public int DefaultColumns
        {
            get => defaultColumns;
            set
            {
                if (defaultColumns == value) return;
                defaultColumns = Math.Max(1, value);
                events.MetaWasChanged(Meta);
            }
        }        
        public bool SwapAxis
        {
            get => swapAxis;
            set
            {
                if (swapAxis == value) return;
                swapAxis = value;
                events.MetaWasChanged(Meta);
            }
        }

        public BGFieldBool2d(BGMetaEntity meta, string name) : base(meta, name)
        {
        }

        internal BGFieldBool2d(BGMetaEntity meta, BGId id, string name) : base(meta, id, name)
        {
        }

        //================================================================================================
        //                                              Factory
        //================================================================================================
        /// <inheritdoc/>
        protected override Func<BGMetaEntity, BGId, string, BGField> CreateFieldFactory() => (meta, id, name) => new BGFieldBool2d(meta, id, name);

        //================================================================================================
        //                                              Serialization
        //================================================================================================
        /// <inheritdoc/>
        public override byte[] ToBytes(int entityIndex)
        {
            var value = this[entityIndex];
            if (value == null || value.Length == 0) return null;

            var writer = new BGBinaryWriter(8 + value.Length);
            var rows = value.GetLength(0);
            var columns = value.GetLength(1);
            writer.AddInt(rows);
            writer.AddInt(columns);
            for (var i = 0; i < rows; i++)
            {
                for (var j = 0; j < columns; j++) writer.AddBool(value[i, j]);
            }

            return writer.ToArray();
        }

        /// <inheritdoc/>
        public override void FromBytes(int entityIndex, ArraySegment<byte> segment)
        {
            var segmentCount = segment.Count;
            if (segmentCount == 0) ClearValueNoEvent(entityIndex);
            else
            {
                var reader = new BGBinaryReader(segment);
                var rows = reader.ReadInt();
                var columns = reader.ReadInt();
                var value = new bool[rows, columns];
                for (var i = 0; i < rows; i++)
                {
                    for (var j = 0; j < columns; j++) value[i, j] = reader.ReadBool();
                }

                StoreSet(entityIndex, value);
            }
        }

        /// <inheritdoc />
        public virtual void FromBytes(BGBinaryBulkRequestClass request)
        {
            var array = request.Array;
            var requests = request.CellRequests;
            var length = requests.Length;
            for (var i = 0; i < length; i++)
            {
                var cellRequest = requests[i];
                try
                {
                    reusableReader.Reset(new ArraySegment<byte>(array, cellRequest.Offset, cellRequest.Count));
                    var rows = reusableReader.ReadInt();
                    var columns = reusableReader.ReadInt();
                    var result = new bool[rows, columns];
                    StoreItems[cellRequest.EntityIndex] = result;
                    for (var r = 0; r < rows; r++)
                    {
                        for (var c = 0; c < columns; c++) result[r, c] = reusableReader.ReadBool();
                    }
                }
                catch (Exception e)
                {
                    request.OnError?.Invoke(e);
                }
            }

            reusableReader.Dispose();
        }

        /// <inheritdoc/>
        public override string ToString(int entityIndex)
        {
            var value = this[entityIndex];
            if (value == null || value.Length == 0) return null;
            var builder = new StringBuilder();
            var rows = value.GetLength(0);
            builder.Append(rows).Append(A);
            var columns = value.GetLength(1);
            builder.Append(columns).Append(A);
            for (var i = 0; i < rows; i++)
            {
                for (var j = 0; j < columns; j++) builder.Append(value[i, j] ? '1' : '0');
            }

            return builder.ToString();
        }

        /// <inheritdoc/>
        public override void FromString(int entityIndex, string value)
        {
            if (string.IsNullOrEmpty(value)) ClearValueNoEvent(entityIndex);
            else
            {
                var valueSet = false;
                var tokens = value.Split(AA);
                if (tokens.Length == 3)
                {
                    var rows = int.Parse(tokens[0]);
                    var columns = int.Parse(tokens[1]);
                    var data = tokens[2];
                    if (data.Length == rows * columns)
                    {
                        var result = new bool[rows, columns];
                        var index = 0;
                        for (var i = 0; i < rows; i++)
                        {
                            for (var j = 0; j < columns; j++) result[i, j] = data[index++] == '1';
                        }
                        StoreItems[entityIndex] = result;
                        valueSet = true;
                    }
                }

                if (!valueSet) ClearValueNoEvent(entityIndex);
            }
        }

        //================================================================================================
        //                                              Config
        //================================================================================================
        /// <inheritdoc />
        public override string ConfigToString() => JsonUtility.ToJson(new JsonConfig { DefaultRows = defaultRows, DefaultColumns = defaultColumns, SwapAxis = swapAxis});

        /// <inheritdoc />
        public override void ConfigFromString(string config)
        {
            if (string.IsNullOrEmpty(config)) return;
            var jsonConfig = JsonUtility.FromJson<JsonConfig>(config);
            defaultRows = jsonConfig.DefaultRows;
            defaultColumns = jsonConfig.DefaultColumns;
            swapAxis = jsonConfig.SwapAxis;
        }

        [Serializable]
        private struct JsonConfig
        {
            public int DefaultRows;
            public int DefaultColumns;
            public bool SwapAxis;
        }

        /// <inheritdoc />
        public override byte[] ConfigToBytes()
        {
            var writer = new BGBinaryWriter(13);
            //version
            writer.AddInt(2);

            //v.1
            writer.AddInt(defaultRows);
            writer.AddInt(defaultColumns);
            
            //v.2
            writer.AddBool(swapAxis);

            return writer.ToArray();
        }

        /// <inheritdoc />
        public override void ConfigFromBytes(ArraySegment<byte> config)
        {
            var reader = new BGBinaryReader(config);
            var version = reader.ReadInt();
            switch (version)
            {
                case 1:
                case 2:
                {
                    defaultRows = reader.ReadInt();
                    defaultColumns = reader.ReadInt();
                    if(version>=2) swapAxis = reader.ReadBool();
                    break;
                }
                default:
                {
                    throw new BGException("Unknown version: $", version);
                }
            }
        }

        //================================================================================================
        //                                              Misc
        //================================================================================================
        //copy/paste from parent class! should we remove it?
        public override void CopyValue(BGCopyCellRequest request)
        {
            request.Copy(this, () =>
            {
                var otherValue = ((BGFieldBool2d)request.FromField)[request.FromEntityIndex];
                if (otherValue == null || otherValue.Length == 0) ClearValueNoEvent(request.ToEntityIndex);
                else StoreSet(request.ToEntityIndex, (bool[,])otherValue.Clone());
            });
        }

        protected override bool AreStoredValuesEqual(bool[,] myValue, bool[,] otherValue)
        {
            if (myValue == otherValue) return true;
            if (myValue == null || otherValue == null) return false;
            
            var myRows = myValue.GetLength(0);
            var myColumns = myValue.GetLength(1);
            if (myRows != otherValue.GetLength(0) || myColumns != otherValue.GetLength(1)) return false;

            for (var i = 0; i < myRows; i++)
            {
                for (var j = 0; j < myColumns; j++)
                {
                    if (myValue[i, j] != otherValue[i, j]) return false;
                }
            }
            return true;
        }
    }
}