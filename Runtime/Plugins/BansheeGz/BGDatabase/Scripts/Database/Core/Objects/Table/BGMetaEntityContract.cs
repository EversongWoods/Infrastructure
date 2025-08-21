using System;
using System.Collections.Generic;

namespace Origine.BGDatabase
{
    public interface BGMetaEntityContract : BGObjectWithNameI
    {
        //self
        bool UniqueName { get; set; }
        bool Singleton { get; set; }
        bool EmptyName { get; set; }
        bool System { get; set; }
        string Addon { get; set; }
        BGRepo Repo { get; }
        BGFieldEntityName NameField { get; }
        
        BGMetaEntity CloneTo(BGCloneContextMeta context);
        BGMetaEntity CloneTo(BGRepo repo, Predicate<BGId> metaFilter, Predicate<BGField> fieldFilter, bool copyValues, Predicate<BGEntity> entityFilter);
        BGMetaEntity CloneTo(BGRepo repo, Predicate<BGId> metaFilter, Predicate<BGField> fieldFilter, bool copyValues);
        void Delete();

        //fields
        int CountFields { get; }
        void ForEachField(Action<BGField> action);
        void ForEachField(Action<BGField> action, Predicate<BGField> filter);
        BGField FindField(Predicate<BGField> filter);
        BGField GetField(BGId fieldId, bool errorIfNotFound = true);
        BGField GetField(string name, bool errorIfNotFound = true);
        BGField GetField(int index);
        void SwapFields(int fieldIndex1, int fieldIndex2);
        bool HasField(string name);
        bool HasField(BGId id);
        List<BGField> FindFields(List<BGField> result = null, Predicate<BGField> filter = null);

        //entities
        BGEntity this[BGId entityId] { get; }
        BGEntity this[int index] { get; }
        BGEntity this[string entityName] { get; }
        int CountEntities { get; }
        void ClearEntities();
        void DeleteEntities(BGMetaEntity.DeleteEntitiesRequest request);
        void DeleteEntities(ICollection<BGEntity> entities);
        BGEntity GetEntity(BGId entityId);
        BGEntity GetEntity(string entityName);
        BGEntity GetEntity(int index);
        void ForEachEntity(Action<BGEntity> action, Predicate<BGEntity> filter = null, Comparison<BGEntity> sort = null);
        BGEntity FindEntity(Predicate<BGEntity> filter);
        List<BGEntity> FindEntities(Predicate<BGEntity> filter, List<BGEntity> result = null, Comparison<BGEntity> sort = null);
        void OnEntityCreate(BGEntity entity);
        bool HasEntity(BGId entityId);
        List<BGEntity> EntitiesToList(List<BGEntity> result = null);
        int FindEntityIndex(Predicate<BGEntity> filter);
        int FindEntityIndex(BGId id);
        BGId FindEntityId(int index);
        void SwapEntities(int entityIndex1, int entityIndex2);
        void MoveEntities(int fromIndex, int toIndex, int numberOfEntities);
        BGEntity NewEntity();
        BGEntity NewEntity(BGId entityId);
        BGEntity NewEntity(BGMetaEntity.NewEntityContext context);


        //keys
        int CountKeys { get; }
        void ForEachKey(Action<BGKey> action);
        void ForEachKey(Action<BGKey> action, Predicate<BGKey> filter);
        BGKey FindKey(Predicate<BGKey> filter);
        List<BGKey> FindKeys(List<BGKey> result = null, Predicate<BGKey> filter = null);
        BGKey GetKey(BGId keyID, bool errorIfNotFound = true);
        BGKey GetKey(string name, bool errorIfNotFound = true);
        BGKey GetKey(int index);

        //indexes
        int CountIndexes { get; }
        void ForEachIndex(Action<BGIndex> action);
        void ForEachIndex(Action<BGIndex> action, Predicate<BGIndex> filter);
        BGIndex FindIndex(Predicate<BGIndex> filter);
        List<BGIndex> FindIndexes(List<BGIndex> result = null, Predicate<BGIndex> filter = null);
        BGIndex GetIndex(BGId indexId, bool errorIfNotFound = true);
        BGIndex GetIndex(string name, bool errorIfNotFound = true);
        BGIndex GetIndex(int index);
        BGId GetIndexId(string name);
        int GetIndexIndex(BGId id);
        void SwapIndexes(int indexIndex1, int indexIndex2);
        bool HasIndex(string name);
        bool HasIndex(BGId id);

    }
}