using System;

namespace Origine.BGDatabase
{
    /// <summary>
    /// Database field 
    /// </summary>
    public interface BGFieldContract : BGObjectWithNameI
    {
        BGRepo Repo { get; }
        BGId MetaId { get; }
        bool IsDeleted { get; }
        BGMetaEntity Meta { get; }
        string MetaName { get; }
        string Name { set; get; }
        string Addon { set; get; }
        bool CustomStringFormatSupported { get; }
        string FullName { get; }
        Type ValueType { get; }
        object GetValue(BGId entityId);
        void SetValue(BGId entityId, object value);
        object GetValue(int entityIndex);
        void SetValue(int entityIndex, object value);
        object GetValue(BGEntity entity);
        void SetValue(BGEntity entity, object value);
        void ClearValue(int entityIndex);
        bool AreStoredValuesEqual(BGField otherField, int myEntityIndex, int otherEntityIndex);
        void FromCustomString(int entityIndex, string value);
        string ToCustomString(int entityIndex);
        void FromString(int entityIndex, string value);
        string ToString(int entityIndex);
    }
    
    /// <summary>
    /// A field with T value type
    /// </summary>
    public interface BGFieldContract<T> : BGFieldContract
    {
        T this[BGEntity entity] { get; set; }
        T this[BGId entityId] { get; set; }
        T this[int entityIndex] { get; set; }
    }

    /// <summary>
    /// A field with value type T and storing value with TV type 
    /// </summary>
    public interface BGFieldContract<T, TV> : BGFieldContract<T>, BGStorageI<TV>
    {
        void FireStoredValueChanged(BGEntity entity, TV oldValue, TV newValue);
    }
}