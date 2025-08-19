/*
<copyright file="BGMetaEntity.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase
{
    /// <summary>
    /// Abstract class for the table
    /// </summary>
    public abstract partial class BGMetaEntity : BGMetaObject, IEquatable<BGMetaEntity>
    {
        //================================================================================================
        //                                              Static
        //================================================================================================
        //microoptimization: dictionary to hold already created meta factories
        //safe-to-use in multi-threaded environment
        private static readonly Dictionary<string, Func<BGRepo, BGId, string, BGMetaEntity>> MetaTypeName2Factory = new Dictionary<string, Func<BGRepo, BGId, string, BGMetaEntity>>();

        /// <summary>
        /// Table's descriptor attribute 
        /// </summary>
        public class MetaDescriptor : BGAttributeWithManager
        {
            public bool SkipInList;
        }

        //safe-to-use in multi-threaded environment
        private static readonly List<Type> MetaTypesList = new List<Type>();

        /// <summary>
        /// all classes, that extends from BGMetaEntity
        /// </summary>
        public static List<Type> MetaTypes
        {
            get
            {
                if (MetaTypesList.Count != 0) return MetaTypesList;

                var allSubTypes = BGUtil.GetAllSubTypes(typeof(BGMetaEntity));
                foreach (var fieldType in allSubTypes) MetaTypesList.Add(fieldType);
                return MetaTypesList;
            }
        }

        //================================================================================================
        //                                              Misc
        //================================================================================================
        /// <summary>
        /// Meta's name (should be unique across database)
        /// </summary>
        public override string Name
        {
            set
            {
                if (string.Equals(Name, value)) return;
                Repo.ErrorIfMetaNameIsNotUnique(value);

                var oldName = Name;
                //name is checked in base class
                base.Name = value;

                Repo.MetaNameWasChanged(oldName, Name);
            }
        }

        /// <summary>
        /// Meta's name for GUI
        /// </summary>
        public string DisplayName => BGAttribute.GetName(GetType());

        /// <summary>
        /// the database, this meta belongs to
        /// </summary>
        public BGRepo Repo { get; private set; }

        protected abstract Func<BGRepo, BGId, string, BGMetaEntity> CreateMetaFactory();

        /// <summary>
        /// meta manages its own entities (create/delete)
        /// </summary>
        public virtual bool IsManagingItsOwnEntities => false;

        /// <summary>
        /// meta supports partition addon
        /// </summary>
        public virtual bool SupportPartitioningField => true;

        /// <summary>
        /// type code is used by internal database code. Do not override it
        /// </summary>
        public virtual ushort TypeCode => 0;

        private BGRepoEvents events;

        //================================================================================================
        //                                              Fields
        //================================================================================================

        private readonly BGIdDictionary<BGField> id2Field = new BGIdDictionary<BGField>();
        private readonly Dictionary<string, BGField> name2Field = new Dictionary<string, BGField>();
        private readonly List<BGField> fields = new List<BGField>();

        /// <summary>
        /// number of fields
        /// </summary>
        public int CountFields => fields.Count;

        //do not remove!!
        private void RebuildIndexes()
        {
            id2Field.Clear();
            name2Field.Clear();
            foreach (var field in fields)
            {
                id2Field[field.Id] = field;
                name2Field[field.Name] = field;
            }
        }

        //================================================================================================
        //                                              Entities
        //================================================================================================
        //rows store
        protected readonly BGStoreMeta Store = new BGStoreMeta();

        /// <summary>
        /// get the very first entity
        /// </summary>
        public BGEntity EntityFirst => Store.Count == 0 ? null : Store[0];

        /// <summary>
        /// get the entity by it's id
        /// </summary>
        public BGEntity this[BGId entityId] => Store[entityId];

        /// <summary>
        /// get the entity by it's index
        /// </summary>
        public BGEntity this[int index] => Store[index];

        /// <summary>
        /// get the entity by it's name
        /// </summary>
        public BGEntity this[string entityName] => Store[entityName];

        /// <summary>
        /// number of entities
        /// </summary>
        public int CountEntities => Store.Count;

        //================================================================================================
        //                                              Relations
        //================================================================================================

        // private List<BGRelationI> relationsInbound;

        //================================================================================================
        //                                              Parameters
        //================================================================================================

        private bool uniqueName;

        /// <summary>
        /// Is entity name unique? This is used by validation only (which works in Unity Editor)   
        /// </summary>
        public virtual bool UniqueName
        {
            get => uniqueName;
            set
            {
                if (uniqueName == value) return;
                uniqueName = value;
                if (events.On) events.MetaWasChanged(this);
            }
        }

        private bool singleton;

        /// <summary>
        /// Is only one entity supposed to exist? This is used by validation only (which works in Unity Editor)   
        /// </summary>
        public virtual bool Singleton
        {
            get => singleton;
            set
            {
                if (singleton == value) return;
                singleton = value;
                if (events.On) events.MetaWasChanged(this);
            }
        }

        private bool emptyName;

        /// <summary>
        /// Is entity name is empty?    
        /// </summary>
        public virtual bool EmptyName
        {
            get => emptyName;
            set
            {
                if (emptyName == value) return;
                if (fields.Count > 0)
                {
                    var nameField = NameField;
                    if (nameField != null) nameField.NameEmpty = value;
                }

                emptyName = value;
                if (events.On) events.MetaWasChanged(this);
            }
        }

        /// <inheritdoc/>
        public override int Index => Repo.GetMetaIndex(Id);

        /// <inheritdoc/>
        public override string Comment
        {
            set
            {
                var oldComment = base.Comment;
                if (string.Equals(value, oldComment)) return;
                var newCommentNull = string.IsNullOrEmpty(value);
                var commentNull = string.IsNullOrEmpty(oldComment);
                if (newCommentNull && commentNull) return;
                SetComment(value);
                if (events.On) events.MetaWasChanged(this);
            }
        }

        private bool userDefinedReadonly;

        /// <summary>
        /// if user marked the table as readonly
        /// </summary>
        public bool UserDefinedReadonly
        {
            get => userDefinedReadonly;
            set
            {
                if (userDefinedReadonly == value) return;
                userDefinedReadonly = value;
                Repo.Events.MetaWasChanged(this);
            }
        }

        //================================================================================================
        //                                              Constructors
        //================================================================================================

        // For new models only!
        protected BGMetaEntity(BGRepo repo, string name) : this(repo, repo.NewMetaId, name)
        {
            new BGFieldEntityName(this, null) { System = true };
            events = Repo.Events;
        }

        // For existing models
        protected BGMetaEntity(BGRepo repo, BGId id, string name) : base(id, name)
        {
            Repo = repo ?? throw new BGException("Repo can not be null");
            Repo.Register(this);
            events = Repo.Events;
        }


        //================================================================================================
        //                                              New entity
        //================================================================================================

        private BGEntity.EntityFactory factory;
        private bool factoryRetrieved;

        /// <summary>
        /// Create a new entity   
        /// </summary>
        public BGEntity NewEntity()
        {
            FireEntityBeforeAdded();
            if (!factoryRetrieved) InitFactory();
            var result = factory == null ? new BGEntity(this) : factory.NewEntity(this);
            FireEntityAdded(result);
            return result;
        }

        /// <summary>
        /// Create a new entity with id   
        /// </summary>
        public BGEntity NewEntity(BGId entityId)
        {
            FireEntityBeforeAdded();
            if (!factoryRetrieved) InitFactory();
            var result = factory == null ? new BGEntity(this, entityId) : factory.NewEntity(this, entityId);
            FireEntityAdded(result);
            return result;
        }

        /// <summary>
        /// Create a new entity using information from context   
        /// </summary>
        public BGEntity NewEntity(NewEntityContext context)
        {
            FireEntityBeforeAdded();
            if (context == null) return NewEntity();

            if (!factoryRetrieved) InitFactory();
            BGEntity result;
            if (context.EntityId != null) result = factory == null ? new BGEntity(this, context.EntityId.Value) : factory.NewEntity(this, context.EntityId.Value);
            else result = factory == null ? new BGEntity(this) : factory.NewEntity(this);

            if (context.Callback != null)
            {
                var oldOn = events.On;
                events.On = false;
                try
                {
                    context.Callback(result);
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                }
                finally
                {
                    events.On = oldOn;
                }
            }

            FireEntityAdded(result);
            return result;
        }

        //try to instantiate code generated entities factory
        private void InitFactory()
        {
            factoryRetrieved = true;
            var codeGenAddon = Repo.Addons.Get<BGAddonCodeGen>();
            if (codeGenAddon == null) return;

            var factoryTypeName = codeGenAddon.GetEntityFactoryTypeWithPackage(Name);
            var factoryType = BGUtil.GetType(factoryTypeName, true);
            if (factoryType == null) return;
            factory = Activator.CreateInstance(factoryType) as BGEntity.EntityFactory;
        }


        //================================================================================================
        //                                              Registration
        //================================================================================================

        //remove table from repo register
        protected void Unregister() => Repo?.Unregister(this);


        //================================================================================================
        //                                              Configuration
        //================================================================================================
        /// <inheritdoc/>
        public override string ConfigToString() => null;

        /// <inheritdoc/>
        public override void ConfigFromString(string config)
        {
        }

        /// <inheritdoc/>
        public override byte[] ConfigToBytes() => null;

        /// <inheritdoc/>
        public override void ConfigFromBytes(ArraySegment<byte> config)
        {
        }

        //================================================================================================
        //                                              Inbound relations
        //================================================================================================

        /// <summary>
        /// Get all relations which point to this meta   
        /// </summary>
        public List<BGAbstractRelationI> RelationsInbound
        {
            get
            {
                var relationsInbound = new List<BGAbstractRelationI>();

                Repo.ForEachMeta(meta =>
                {
                    foreach (var field in meta.fields)
                    {
                        if (!(field is BGAbstractRelationI relation)) continue;
                        switch (relation)
                        {
                            case BGRelationI relationI:
                            {
                                var relatedMeta = relationI.RelatedMeta;
                                if (relatedMeta == null || !Equals(relatedMeta, this)) continue;
                                relationsInbound.Add(relation);
                                break;
                            }
                            case BGManyTablesRelationI manyTablesRelationI:
                            {
                                var relatedMetas = manyTablesRelationI.RelatedMetas;
                                if (relatedMetas == null || !relatedMetas.Contains(this)) continue;
                                relationsInbound.Add(relation);
                                break;
                            }
                        }
                    }
                });
                return relationsInbound;
            }
        }

        //================================================================================================
        //                                              Delete
        //================================================================================================
        /// <inheritdoc/>
        public override void Delete()
        {
            if (IsDeleted) return;
            base.Delete();

            Repo.Events.Batch(() =>
            {
                //fields
                var fieldList = new List<BGField>(fields);
                foreach (var field in fieldList) field.Delete();

                //entities
                if (CountEntities > 0) DeleteEntities(new HashSet<BGEntity>(Store.ToList()));

                //reverse relations
                var reverseRelations = RelationsInbound;
                if (!BGUtil.IsEmpty(reverseRelations))
                    foreach (var reverseRelation in reverseRelations)
                        switch (reverseRelation)
                        {
                            case BGRelationI _:
                                //single
                                ((BGField)reverseRelation).Delete();
                                break;
                            case BGManyTablesRelationI manyRelation:
                                //multiple
                                manyRelation.RemoveRelatedMeta(this);
                                break;
                        }

                //views
                Repo.ForEachView(view =>
                {
                    if (!view.Mappings.IsIncluded(Id)) return;
                    view.Mappings.Remove(Id);
                });

                //unregister
                Unregister();
            });
            Unload();
            Repo = null;
        }

        /// <summary>
        /// Batch delete for multiple entities.
        /// </summary>
        public void DeleteEntities(ICollection<BGEntity> entities)
        {
            if (entities == null || entities.Count == 0) return;


            foreach (var entity in entities)
            {
                if (entity == null) throw new BGException("One of the entities, submitted for removal, is null");
                if (entity.Meta != this) throw new BGException("One of the entities, submitted for removal, does not belong to this meta");
                if (entity.IsDeleted) throw new BGException("One of the entities, submitted for removal, already deleted");
            }

            InvalidateNameCache();
            var toRemove = new List<BGEntity>(entities);
            //in desc order
            toRemove.Sort((e1, e2) => e2.Index.CompareTo(e1.Index));

            var allIds = new HashSet<BGId>();
            Exception ex = null;
            var entitiesCount = entities.Count;
            for (var i = 0; i < entitiesCount; i++)
            {
                var entity = toRemove[i];
                //duplicates handling
                if (!allIds.Add(entity.Id)) continue;
                Unregister(entity, false);
                entity.Unload();

                BGUtil.Catch(ref ex, () =>
                {
                    FireEntityDeleted(entity);
                });

                entity.Index = -1;
            }

            var reverseRelations = RelationsInbound;
            if (reverseRelations.Count > 0)
                foreach (var reverseRelation in reverseRelations)
                {
//                    var objects = reverseRelation.GetRelatedIn(allIds);
//                    if (BGUtil.IsEmpty(objects)) continue;
                    var relation = reverseRelation;
                    BGUtil.Catch(ref ex, () =>
                    {
                        relation.ClearToValue(allIds);
                    });
                }

            if (ex != null) throw ex;
        }

        //================================================================================================
        //                                              Events
        //================================================================================================
        //fire meta changed event (is it used??)
        protected bool FieldChanged<T>(ref T oldValue, T newValue)
        {
            var oldValueNull = oldValue == null;
            var newValueNull = newValue == null;
            if (oldValueNull && newValueNull) return false;

            if (oldValueNull == newValueNull && oldValue.Equals(newValue)) return false;

            oldValue = newValue;
            Repo.Events.MetaWasChanged(this);
            return true;
        }

        //========================================================================================
        //              Name field
        //========================================================================================
        /// <summary>
        /// Get entity's name field   
        /// </summary>
        public BGFieldEntityName NameField => GetField(BGFieldEntityName.NameFieldName, false) as BGFieldEntityName;

        //ensure required capacity for rows storage
        internal int EntitiesCapacity
        {
            set => Store.MinCapacity = value;
        }

        //========================================================================================
        //              FIELDS
        //========================================================================================
        //-------iterators
        /// <summary>
        /// Iterate all fields and apply the action to each of them   
        /// </summary>
        public void ForEachField(Action<BGField> action)
        {
            //do not convert to foreach 
            var fieldsCount = fields.Count;
            for (var i = 0; i < fieldsCount; i++) action(fields[i]);
        }

        /// <summary>
        /// Iterate all fields, which comply to the filter and apply the action to each of them   
        /// </summary>
        public void ForEachField(Action<BGField> action, Predicate<BGField> filter)
        {
            //do not convert to foreach 
            var fieldsCount = fields.Count;
            for (var i = 0; i < fieldsCount; i++)
            {
                var field = fields[i];
                if (filter != null && !filter(field)) continue;
                action(field);
            }
        }

        /// <summary>
        /// Find first field, which comply to the filter   
        /// </summary>
        public BGField FindField(Predicate<BGField> filter)
        {
            //do not convert to foreach
            var fieldsCount = fields.Count;
            for (var i = 0; i < fieldsCount; i++)
            {
                var field = fields[i];
                if (filter(field)) return field;
            }

            return null;
        }

        /// <summary>
        /// Fill list of fields, which comply to the filter     
        /// </summary>
        public List<BGField> FindFields(List<BGField> result = null, Predicate<BGField> filter = null)
        {
            if (result == null) result = new List<BGField>();
            else result.Clear();

            var count = CountFields;
            if (count == 0) return result;
            if (filter == null) result.AddRange(fields);
            else ForEachField(field => result.Add(field), filter);
            return result;
        }

        /// <summary>
        /// Fill list of fields, which comply to the filter   
        /// </summary>
        [Obsolete("FieldsToList is deprecated, please use FindFields instead.")]
        public List<BGField> FieldsToList(List<BGField> result = null, Predicate<BGField> filter = null) => FindFields(result, filter);

        //-------getters
        /// <summary>
        /// Get the field by its id. Second argument shows if exception is thrown in case of field is not found   
        /// </summary>
        public BGField GetField(BGId fieldId, bool errorIfNotFound = true)
        {
            if (id2Field.TryGetValue(fieldId, out var field)) return field;
            if (errorIfNotFound) throw new BGException("No field with id ($) at meta ($)", fieldId, Name);
            return field;
        }

        /// <summary>
        /// Get the field by its id. Second argument shows if exception is thrown in case of field is not found   
        /// </summary>
        public BGField<T> GetField<T>(BGId fieldId, bool errorIfNotFound = true)
        {
            var field = (BGField<T>)GetField(fieldId, errorIfNotFound);
            if (field == null && errorIfNotFound) throw new BGException("There is no field with id ($) and value type ($)", fieldId, typeof(T));
            return field;
        }

        /// <summary>
        /// Get the field by its name. Second argument shows if exception is thrown in case of field is not found   
        /// </summary>
        public BGField GetField(string name, bool errorIfNotFound = true)
        {
            if (name == null)
            {
                if (errorIfNotFound) throw new BGException("Field name can not be null");
                return null;
            }

            if (name2Field.TryGetValue(name, out var field)) return field;

            if (name.Length == 0) throw new BGException("Field name can not be empty");
            if (errorIfNotFound) throw new BGException("No field with name ($) at meta ($)", name, Name);
            return null;
        }

        /// <summary>
        /// Get the field by its name. Second argument shows if exception is thrown in case of field is not found   
        /// </summary>
        public BGField<T> GetField<T>(string name, bool errorIfNotFound = true)
        {
            var field = (BGField<T>)GetField(name, errorIfNotFound);
            if (field == null && errorIfNotFound) throw new BGException("There is no field with name ($) and value type ($)", name, typeof(T));
            return field;
        }

        /// <summary>
        /// Get the field by its index. Second argument shows if exception is thrown in case of field is not found   
        /// </summary>
        public BGField GetField(int index) => fields[index];

        /// <summary>
        /// Get the field by its name and cast to specified type. Second argument shows if exception is thrown in case of field is not found   
        /// </summary>
        public T GetFieldAs<T>(string name, bool errorIfNotFound = true) where T : BGField
        {
            var field = (T)GetField(name, errorIfNotFound);
            if (field == null && errorIfNotFound) throw new BGException("There is no field with name ($) and type ($)", name, typeof(T));
            return field;
        }

        /// <summary>
        /// Get the field by its id and cast to specified type. Second argument shows if exception is thrown in case of field is not found   
        /// </summary>
        public T GetFieldAs<T>(BGId id, bool errorIfNotFound = true) where T : BGField
        {
            var field = (T)GetField(id);
            if (field == null && errorIfNotFound) throw new BGException("There is no field with id ($) and type ($)", id, typeof(T));
            return field;
        }

        /// <summary>
        /// Get the field id by its name   
        /// </summary>
        public BGId GetFieldId(string name) => GetField(name).Id;

        /// <summary>
        /// Find field index by its id   
        /// </summary>
        public int GetFieldIndex(BGId id)
        {
            var fieldsCount = fields.Count;
            for (var i = 0; i < fieldsCount; i++)
            {
                var field = fields[i];
                if (field.Id != id) continue;
                return i;
            }

            return -1;
        }

        /// <summary>
        /// Swap physical order for 2 fields   
        /// </summary>
        public void SwapFields(int fieldIndex1, int fieldIndex2)
        {
            var count = CountFields;
            if (fieldIndex1 < 0 || fieldIndex2 < 0 || fieldIndex1 >= count || fieldIndex2 >= count) throw new BGException("Invalid fields indexes for swap: $ and $ ", fieldIndex1, fieldIndex2);

            (fields[fieldIndex1], fields[fieldIndex2]) = (fields[fieldIndex2], fields[fieldIndex1]);

            if (events.On) events.FireAnyChange();
        }


        //-------has field
        /// <summary>
        /// Does this meta have a field with specified name?   
        /// </summary>
        public bool HasField(string name)
        {
            return name2Field.ContainsKey(name);
        }

        /// <summary>
        /// Does this meta have a field with specified name and type?   
        /// </summary>
        public bool HasField(string name, Type fieldTypeType)
        {
            if (!HasField(name)) return false;
            return GetField(name).GetType() == fieldTypeType;
        }

        /// <summary>
        /// Does this meta have a field with specified id?   
        /// </summary>
        public bool HasField(BGId id)
        {
            return id2Field.ContainsKey(id);
        }

        //on field name changed
        internal void FieldNameWasChanged(BGField field, string oldName)
        {
            name2Field.Remove(oldName);
            name2Field.Add(field.Name, field);
            Repo.Events.MetaWasChanged(this);
        }

        //register (add) the field
        internal void Register(BGField field)
        {
            //Add
            CheckFieldName(field.Name);

            id2Field.Add(field.Id, field);
            name2Field.Add(field.Name, field);
            fields.Add(field);
            field.OnCreate();
            Repo.Events.MetaWasChanged(this);
        }

        //unregister (remove) field
        internal void Unregister(BGField field)
        {
            field.OnDelete();
            id2Field.Remove(field.Id);
            name2Field.Remove(field.Name);
            fields.Remove(field);

            if (CountKeys > 0)
            {
                var keysToRemove = new List<BGKey>();
                ForEachKey(key => keysToRemove.Add(key), key => key.HasField(field));
                foreach (var key in keysToRemove) key.Delete();
            }

            if (CountIndexes > 0)
            {
                var indexesToRemove = new List<BGIndex>();
                ForEachIndex(index => indexesToRemove.Add(index), index => Equals(index.Field, field));
                foreach (var index in indexesToRemove) index.Delete();
            }

            Repo.Events.MetaWasChanged(this);
        }

        /// <summary>
        /// Check if the specified string can be used as new field/key name   
        /// </summary>
        public void CheckFieldName(string name)
        {
            var hasField = HasField(name);
            if (hasField) throw new BGException("Name is not unique: field with name ($) already exists!", name);
            var hasKey = HasKey(name);
            if (hasKey) throw new BGException("Name is not unique: key with name ($) already exists!", name);
            var hasIndex = HasIndex(name);
            if (hasIndex) throw new BGException("Name is not unique: index with name ($) already exists!", name);
        }

        //========================================================================================
        //              KEYS
        //========================================================================================
        private Dictionary<BGId, BGKey> id2Key;
        private Dictionary<string, BGKey> name2Key;
        private List<BGKey> keys;

        /// <summary>
        /// number of keys
        /// </summary>
        public int CountKeys => keys?.Count ?? 0;

        /// <summary>
        /// Iterate all keys and call the action for each of them   
        /// </summary>
        public void ForEachKey(Action<BGKey> action) => ForEachKey(action, null);

        /// <summary>
        /// Iterate all keys, which comply to the filter and call the action for each of them   
        /// </summary>
        public void ForEachKey(Action<BGKey> action, Predicate<BGKey> filter)
        {
            if (keys == null) return;
            //do not convert to foreach 
            var keysCount = keys.Count;
            for (var i = 0; i < keysCount; i++)
            {
                var key = keys[i];
                if (filter != null && !filter(key)) continue;
                action(key);
            }
        }


        /// <summary>
        /// Find first key, which comply to the filter   
        /// </summary>
        public BGKey FindKey(Predicate<BGKey> filter)
        {
            if (keys == null) return null;
            //do not convert to foreach
            var keysCount = keys.Count;
            for (var i = 0; i < keysCount; i++)
            {
                var key = keys[i];
                if (filter(key)) return key;
            }

            return null;
        }

        /// <summary>
        /// Fill list of keys, which comply to the filter     
        /// </summary>
        public List<BGKey> FindKeys(List<BGKey> result = null, Predicate<BGKey> filter = null)
        {
            if (result == null) result = new List<BGKey>();
            else result.Clear();

            if (keys == null) return null;

            var count = CountKeys;
            if (count == 0) return result;
            if (filter == null) result.AddRange(keys);
            else ForEachKey(key => result.Add(key), filter);
            return result;
        }

        //-------getters
        /// <summary>
        /// Get the key by its id. Second argument shows if exception is thrown in case of key is not found   
        /// </summary>
        public BGKey GetKey(BGId keyID, bool errorIfNotFound = true)
        {
            if (id2Key == null) return null;

            if (id2Key.TryGetValue(keyID, out var key)) return key;
            if (errorIfNotFound) throw new BGException("No key with id ($) at meta ($)", keyID, Name);
            return key;
        }

        /// <summary>
        /// Get the key by its name. Second argument shows if exception is thrown in case of key is not found   
        /// </summary>
        public BGKey GetKey(string name, bool errorIfNotFound = true)
        {
            if (name == null)
            {
                if (errorIfNotFound) throw new BGException("Key name can not be null");
                return null;
            }

            if (name2Key == null) return null;

            if (name2Key.TryGetValue(name, out var key)) return key;

            if (name.Length == 0) throw new BGException("Key name can not be empty");
            if (errorIfNotFound) throw new BGException("No key with name ($) at meta ($)", name, Name);
            return null;
        }

        /// <summary>
        /// Get the key by its index. Second argument shows if exception is thrown in case of key is not found   
        /// </summary>
        public BGKey GetKey(int index)
        {
            if (keys == null) return null;

            return keys[index];
        }

        /// <summary>
        /// Get the key id by its name   
        /// </summary>
        public BGId GetKeyId(string name)
        {
            var key = GetKey(name);
            return key?.Id ?? BGId.Empty;
        }

        /// <summary>
        /// Find key index by its id   
        /// </summary>
        public int GetKeyIndex(BGId id)
        {
            if (keys == null) return -1;
            var keysCount = keys.Count;
            for (var i = 0; i < keysCount; i++)
            {
                var key = keys[i];
                if (key.Id != id) continue;
                return i;
            }

            return -1;
        }

        /// <summary>
        /// Swap physical order for 2 keys   
        /// </summary>
        public void SwapKeys(int keyIndex1, int keyIndex2)
        {
            if (keys == null) return;
            var count = CountKeys;
            if (keyIndex1 < 0 || keyIndex2 < 0 || keyIndex1 >= count || keyIndex2 >= count) throw new BGException("Invalid keys indexes for swap: $ and $ ", keyIndex1, keyIndex2);

            (keys[keyIndex1], keys[keyIndex2]) = (keys[keyIndex2], keys[keyIndex1]);

            if (events.On) events.FireAnyChange();
        }


        //-------has key
        /// <summary>
        /// Does this meta have a key with specified name?   
        /// </summary>
        public bool HasKey(string name)
        {
            return name2Key?.ContainsKey(name) ?? false;
        }

        /// <summary>
        /// Does this meta have a key with specified id?   
        /// </summary>
        public bool HasKey(BGId id)
        {
            return id2Key?.ContainsKey(id) ?? false;
        }

        //name of the key was changed
        internal void KeyNameWasChanged(BGKey key, string oldName)
        {
            if (name2Key == null) return;
            name2Key.Remove(oldName);
            name2Key.Add(key.Name, key);
            Repo.Events.MetaWasChanged(this);
        }

        //register (add) key
        internal void Register(BGKey key)
        {
            //Add
            CheckFieldName(key.Name);

            if (keys == null)
            {
                keys = new List<BGKey>();
                id2Key = new Dictionary<BGId, BGKey>();
                name2Key = new Dictionary<string, BGKey>();
            }

            id2Key.Add(key.Id, key);
            name2Key.Add(key.Name, key);
            keys.Add(key);
            key.OnCreate();
            Repo.Events.MetaWasChanged(this);
        }

        //unregister (remove) key
        internal void Unregister(BGKey key)
        {
            if (key == null) throw new Exception("Can not unregister the key cause the key is null!");
            if (key.Meta.Id != Id) throw new Exception("Can not unregister the key cause the key metaId is not matching metaId!");

            key.OnDelete();
            if (id2Key != null)
            {
                id2Key.Remove(key.Id);
                name2Key.Remove(key.Name);
                keys.Remove(key);
            }

            Repo.Events.MetaWasChanged(this);
        }

        //========================================================================================
        //              INDEXES
        //========================================================================================
        private Dictionary<BGId, BGIndex> id2Index;
        private Dictionary<string, BGIndex> name2Index;
        private List<BGIndex> indexes;

        /// <summary>
        /// number of indexes
        /// </summary>
        public int CountIndexes => indexes?.Count ?? 0;

        /// <summary>
        /// Iterate all indexes, which comply to the filter and apply the action to each of them   
        /// </summary>
        public void ForEachIndex(Action<BGIndex> action) => ForEachIndex(action, null);

        /// <summary>
        /// Iterate all indexes, which comply to the filter and apply the action to each of them   
        /// </summary>
        public void ForEachIndex(Action<BGIndex> action, Predicate<BGIndex> filter)
        {
            if (indexes == null) return;
            //do not convert to foreach 
            var indexesCount = indexes.Count;
            for (var i = 0; i < indexesCount; i++)
            {
                var index = indexes[i];
                if (filter != null && !filter(index)) continue;
                action(index);
            }
        }


        /// <summary>
        /// Find first index, which comply to the filter   
        /// </summary>
        public BGIndex FindIndex(Predicate<BGIndex> filter)
        {
            if (indexes == null) return null;
            //do not convert to foreach
            var indexesCount = indexes.Count;
            for (var i = 0; i < indexesCount; i++)
            {
                var index = indexes[i];
                if (filter(index)) return index;
            }

            return null;
        }

        /// <summary>
        /// Fill list of indexes, which comply to the filter     
        /// </summary>
        public List<BGIndex> FindIndexes(List<BGIndex> result = null, Predicate<BGIndex> filter = null)
        {
            if (result == null) result = new List<BGIndex>();
            else result.Clear();

            if (indexes == null) return null;

            var count = CountIndexes;
            if (count == 0) return result;
            if (filter == null) result.AddRange(indexes);
            else ForEachIndex(index => result.Add(index), filter);
            return result;
        }

        //-------getters
        /// <summary>
        /// Get the index by its id. Second argument shows if exception is thrown in case of index is not found   
        /// </summary>
        public BGIndex GetIndex(BGId indexId, bool errorIfNotFound = true)
        {
            if (id2Index == null) return null;

            if (id2Index.TryGetValue(indexId, out var index)) return index;
            if (errorIfNotFound) throw new BGException("No index with id ($) at meta ($)", indexId, Name);
            return index;
        }

        /// <summary>
        /// Get the index by its name. Second argument shows if exception is thrown in case of index is not found   
        /// </summary>
        public BGIndex GetIndex(string name, bool errorIfNotFound = true)
        {
            if (name == null)
            {
                if (errorIfNotFound) throw new BGException("Index name can not be null");
                return null;
            }

            if (name2Index == null) return null;

            if (name2Index.TryGetValue(name, out var index)) return index;

            if (name.Length == 0) throw new BGException("Index name can not be empty");
            if (errorIfNotFound) throw new BGException("No index with name ($) at meta ($)", name, Name);
            return null;
        }

        /// <summary>
        /// Get the index by its index. Second argument shows if exception is thrown in case of index is not found   
        /// </summary>
        public BGIndex GetIndex(int index)
        {
            if (indexes == null) return null;

            return indexes[index];
        }

        /// <summary>
        /// Get the index id by its name   
        /// </summary>
        public BGId GetIndexId(string name)
        {
            var index = GetIndex(name);
            return index?.Id ?? BGId.Empty;
        }

        /// <summary>
        /// Find index index by its id   
        /// </summary>
        public int GetIndexIndex(BGId id)
        {
            if (indexes == null) return -1;
            var indexesCount = indexes.Count;
            for (var i = 0; i < indexesCount; i++)
            {
                var index = indexes[i];
                if (index.Id != id) continue;
                return i;
            }

            return -1;
        }

        /// <summary>
        /// Swap physical order for 2 indexes   
        /// </summary>
        public void SwapIndexes(int indexIndex1, int indexIndex2)
        {
            if (indexes == null) return;
            var count = CountIndexes;
            if (indexIndex1 < 0 || indexIndex2 < 0 || indexIndex1 >= count || indexIndex2 >= count) throw new BGException("Invalid indexes for swap: $ and $ ", indexIndex1, indexIndex2);

            (indexes[indexIndex1], indexes[indexIndex2]) = (indexes[indexIndex2], indexes[indexIndex1]);

            if (events.On) events.FireAnyChange();
        }


        //-------has index
        /// <summary>
        /// Does this meta have a index with specified name?   
        /// </summary>
        public bool HasIndex(string name) => name2Index?.ContainsKey(name) ?? false;

        /// <summary>
        /// Does this meta have a index with specified id?   
        /// </summary>
        public bool HasIndex(BGId id) => id2Index?.ContainsKey(id) ?? false;

        //on index name changed
        internal void IndexNameWasChanged(BGIndex index, string oldName)
        {
            if (name2Index == null) return;
            name2Index.Remove(oldName);
            name2Index.Add(index.Name, index);
            Repo.Events.MetaWasChanged(this);
        }

        //register (add) index
        internal void Register(BGIndex index)
        {
            //Add
            CheckFieldName(index.Name);

            if (indexes == null)
            {
                indexes = new List<BGIndex>();
                id2Index = new Dictionary<BGId, BGIndex>();
                name2Index = new Dictionary<string, BGIndex>();
            }

            id2Index.Add(index.Id, index);
            name2Index.Add(index.Name, index);
            indexes.Add(index);
            index.OnCreate();
            Repo.Events.MetaWasChanged(this);
        }

        //unregister (remove) index
        internal void Unregister(BGIndex index)
        {
            if (index == null) throw new Exception("Can not unregister the index cause the index is null!");
            if (index.Meta.Id != Id) throw new Exception("Can not unregister the index cause the index metaId is not matching metaId!");

            index.OnDelete();
            if (id2Index != null)
            {
                id2Index.Remove(index.Id);
                name2Index.Remove(index.Name);
                indexes.Remove(index);
            }

            Repo.Events.MetaWasChanged(this);
        }

        //========================================================================================
        //              Entities
        //========================================================================================
        /// <summary>
        /// Get entity by its id   
        /// </summary>
        public BGEntity GetEntity(BGId entityId)
        {
            return Store[entityId];
        }

        /// <summary>
        /// Get entity by its name   
        /// </summary>
        public BGEntity GetEntity(string entityName)
        {
            return Store[entityName];
        }

        /// <summary>
        /// Get entity by index   
        /// </summary>
        public BGEntity GetEntity(int index)
        {
            return Store[index];
        }


        /// <summary>
        /// Iterate all entities, which comply to the filter and apply the action to each of them   
        /// </summary>
        public void ForEachEntity(Action<BGEntity> action, Predicate<BGEntity> filter = null, Comparison<BGEntity> sort = null)
        {
            if (sort == null)
            {
                var storeCount = Store.Count;
                //do not change to foreach
                for (var i = 0; i < storeCount; i++)
                {
                    var entity = Store[i];
                    if (filter != null && !filter(entity)) continue;
                    action(entity);
                }
            }
            else
            {
                using (var sharedList = BGListPoolDefault<BGEntity>.SharedList)
                {
                    var list = sharedList.Value;
                    var storeCount = Store.Count;
                    //do not change to foreach
                    for (var i = 0; i < storeCount; i++)
                    {
                        var entity = Store[i];
                        if (filter != null && !filter(entity)) continue;
                        list.Add(entity);
                    }

                    list.Sort(sort);
                    var count = list.Count;
                    //do not change to foreach
                    for (var i = 0; i < count; i++) action(list[i]);
                }
            }
        }

        /// <summary>
        /// Find the first entity, which comply to the filter   
        /// </summary>
        public BGEntity FindEntity(Predicate<BGEntity> filter)
        {
            if (Store.Count == 0) return null;
            for (var i = 0; i < Store.Count; i++)
            {
                var entity = Store[i];
                if (filter(entity)) return entity;
            }

            return null;
        }

        /// <summary>
        /// Find all entities, which comply to the filter. Pass in your own list as result to get rid of Garbage Collection   
        /// </summary>
        public List<BGEntity> FindEntities(Predicate<BGEntity> filter, List<BGEntity> result = null, Comparison<BGEntity> sort = null)
        {
            if (result == null) result = new List<BGEntity>();
            else result.Clear();

            for (var i = 0; i < Store.Count; i++)
            {
                var entity = Store[i];
                if (filter == null || filter(entity)) result.Add(entity);
            }

            if (sort != null) result.Sort(sort);
            return result;
        }

        /// <summary>
        /// Do not call this method   
        /// </summary>
        public virtual void OnEntityCreate(BGEntity entity)
        {
            ForEachField(field => field.OnEntityCreate(entity));
        }

        /// <summary>
        /// Do not call this method   
        /// </summary>
        internal void OnEntityNameChange(int entityIndex, string oldName, string newName)
        {
            Store.OnEntityNameChange(entityIndex, oldName, newName);
        }

        /// <summary>
        /// Do not call this method   
        /// </summary>
        internal void InvalidateNameCache()
        {
            Store.InvalidateNameCache();
        }


        /// <summary>
        /// Does this meta have an entity with specified id?   
        /// </summary>
        public bool HasEntity(BGId entityId)
        {
            return Store.ContainsKey(entityId);
        }

        /// <summary>
        /// Fill the list with all entities   
        /// </summary>
        public List<BGEntity> EntitiesToList(List<BGEntity> result = null)
        {
            return Store.ToList(result);
        }

        /// <summary>
        /// Find first entity index, which comply to specified filter   
        /// </summary>
        public int FindEntityIndex(Predicate<BGEntity> filter)
        {
            for (var i = 0; i < Store.Count; i++)
            {
                var entity = Store[i];
                if (filter(entity)) return i;
            }

            return -1;
        }

        /// <summary>
        /// Find entity index by its id   
        /// </summary>
        public int FindEntityIndex(BGId id)
        {
            var entity = GetEntity(id);
            return entity?.Index ?? -1;
        }

        /// <summary>
        /// Find entity id by its index   
        /// </summary>
        public BGId FindEntityId(int index)
        {
            var entity = GetEntity(index);
            return entity?.Id ?? BGId.Empty;
        }

        /// <summary>
        /// Remove all entities   
        /// </summary>
        public void ClearEntities()
        {
            ForEachField(field => field.ClearValues());
            Store.Clear();
        }

        //register (add) row
        internal void Register(BGEntity entity)
        {
            Store.Add(entity);
            for (var i = 0; i < fields.Count; i++) fields[i].OnEntityAdd(entity);
        }

        //unregister (remove) row
        internal void Unregister(BGEntity entity, bool clearRelations = true)
        {
            Store.Remove(entity);

            Exception ex = null;

            for (var i = 0; i < fields.Count; i++)
            {
                var field = fields[i];
                BGUtil.Catch(ref ex, () => field.OnEntityDelete(entity));
            }

            if (clearRelations)
            {
                var reverseRelations = RelationsInbound;
                if (reverseRelations.Count > 0)
                    foreach (var reverseRelation in reverseRelations)
                    {
                        var relation = reverseRelation;
                        /*
                        var objects = relation.GetRelatedIn(Id);
                        if (BGUtil.IsEmpty(objects)) continue;
                        */

                        BGUtil.Catch(ref ex, () => relation.ClearToValue(entity.Id));
                    }
            }

            if (ex != null) throw ex;
        }

        /// <summary>
        /// Swap physical order for 2 entities   
        /// </summary>
        public void SwapEntities(int entityIndex1, int entityIndex2)
        {
            if (entityIndex1 == entityIndex2) return;

            var count = CountEntities;
            if (entityIndex1 < 0 || entityIndex2 < 0 || entityIndex1 >= count || entityIndex2 >= count) throw new BGException("Invalid entity indexes for swap: $ and $ ", entityIndex1, entityIndex2);

            Store[entityIndex1].Index = entityIndex2;
            Store[entityIndex2].Index = entityIndex1;
            Store.Swap(entityIndex1, entityIndex2);
            for (var i = 0; i < fields.Count; i++) fields[i].Swap(entityIndex1, entityIndex2);

            FireEntitiesOrderChanged();
        }

        /// <summary>
        /// Change physical order by moving "numberOfEntities" entities from fromIndex to toIndex 
        /// </summary>
        public void MoveEntities(int fromIndex, int toIndex, int numberOfEntities)
        {
            //check input parameters
            if (fromIndex == toIndex) return;
            var count = CountEntities;
            if (numberOfEntities <= 0) throw new BGException("Invalid numberOfEntities: $. It should be more than 0", numberOfEntities);
            if (fromIndex < 0) throw new BGException("Invalid fromIndex: $. It should be equal or more than 0", fromIndex);
            if (fromIndex >= count) throw new BGException("Invalid fromIndex: $. It should be less than number of entities $", fromIndex, count);
            if (fromIndex + numberOfEntities > count)
                throw new BGException("Invalid fromIndex: $. fromIndex + numberOfEntities($) should not exceed the number of entities $", fromIndex, numberOfEntities, count);
            if (toIndex < 0) throw new BGException("Invalid toIndex: $. It should be equal or more than 0", toIndex);
            if (toIndex >= count) throw new BGException("Invalid toIndex: $. It should be less than number of entities $", toIndex, count);
            if (toIndex + numberOfEntities > count)
                throw new BGException("Invalid toIndex: $. toIndex + numberOfEntities($) should not exceed the number of entities $", toIndex, numberOfEntities, count);

            //move physical values
            Store.MoveValues(fromIndex, toIndex, numberOfEntities);

            //reassign indexes
            for (var i = Math.Min(fromIndex, toIndex); i < count; i++) Store[i].Index = i;

            //reassign fields values
            var fieldsCount = fields.Count;
            for (var i = 0; i < fieldsCount; i++) fields[i].MoveEntitiesValues(fromIndex, toIndex, numberOfEntities);

            //fire event
            Repo.Events.FireAnyChange();
        }


        //========================================================================================
        //              Misc
        //========================================================================================
        public override string ToString()
        {
            return "Meta [id:" + Id + ", name:" + Name + ", type:" + GetType().FullName + "]";
        }

        private void SetComment(string comment) => base.Comment = comment;

        /// <summary>
        /// Clone this meta to new repo   
        /// </summary>
        public virtual BGMetaEntity CloneTo(BGRepo repo, Predicate<BGId> metaFilter, Predicate<BGField> fieldFilter, bool copyValues)
        {
            if (metaFilter != null && !metaFilter(Id)) return null;
            var clone = CreateMetaFactory()(repo, Id, Name);
//            var clone = BGUtil.Create<BGMetaEntity>(GetType(), true, repo, Id, Name);
            clone.Addon = Addon;
            CopyAttributesTo(clone);

            if (copyValues) ForEachEntity(entity => clone.NewEntity(entity.Id));

            ForEachField(field => field.CloneTo(clone, copyValues), fieldFilter);

            ForEachKey(key => key.CloneTo(clone));
            ForEachIndex(index => index.CloneTo(clone));
            return clone;
        }

        /// <summary>
        /// copy table attributes to the clone object
        /// </summary>
        public void CopyAttributesTo(BGMetaEntity clone)
        {
            clone.System = System;
            clone.uniqueName = UniqueName;
            clone.singleton = Singleton;
            clone.emptyName = EmptyName;
            clone.SetComment(Comment);
            clone.UserDefinedReadonly = UserDefinedReadonly;
            var configToBytes = ConfigToBytes();
            clone.ConfigFromBytes(configToBytes == null ? new ArraySegment<byte>(Array.Empty<byte>()) : new ArraySegment<byte>(configToBytes));
        }

        //do not remove it's used by reflection
        internal void SwitchTo(BGRepo repo)
        {
            Repo = repo;
            Repo.Register(this);
            events = Repo.Events;
            ForEachField(field => field.SwitchTo(repo));
        }

        public bool Equals(BGMetaEntity other)
        {
            return other != null && Id == other.Id;
        }

        //========================================================================================
        //              Factory
        //========================================================================================
        /// <summary>
        /// Create new meta using string config 
        /// </summary>
        public static BGMetaEntity Create(BGRepo repo, string type, BGId id, string name, string config, bool system, string addon, bool uniqueName, bool singleton, bool emptyName)
        {
            var meta = Create(repo, type, id, name, system, addon, uniqueName, singleton, emptyName);
            meta.ConfigFromString(config);
            return meta;
        }

        /// <summary>
        /// Create new meta using byte array config   
        /// </summary>
        public static BGMetaEntity Create(BGRepo repo, string type, BGId id, string name, ArraySegment<byte> config, bool system, string addon, bool uniqueName, bool singleton, bool emptyName)
        {
            var meta = Create(repo, type, id, name, system, addon, uniqueName, singleton, emptyName);
            meta.ConfigFromBytes(config);
            return meta;
        }

        //create table with provided attributes
        private static BGMetaEntity Create(BGRepo repo, string type, BGId id, string name, bool system, string addon, bool uniqueName, bool singleton, bool emptyName)
        {
            //-------------------- create
            BGMetaEntity meta;
            if (MetaTypeName2Factory.TryGetValue(type, out var factory)) meta = factory(repo, id, name);
            else
            {
                meta = BGUtil.Create<BGMetaEntity>(type, true, repo, id, name);
                MetaTypeName2Factory[type] = meta.CreateMetaFactory();
            }

            //-------------------- fill all fields
            meta.System = system;
            meta.UniqueName = uniqueName;
            meta.Singleton = singleton;
            meta.EmptyName = emptyName;
            meta.Addon = addon;
            return meta;
        }

        //========================================================================================
        //              Duplicate
        //========================================================================================
        /*
        public virtual BGMetaEntity Duplicate(string newMetaName)
        {
            throw new BGException("This meta does not support duplication");
        }
        */


        //========================================================================================
        //              Events
        //========================================================================================
        private BGIdDictionary<BGEventsDelegatesHolder<BGEventArgsEntity>> entityId2DeleteEntityListener;
        private BGIdDictionary<BGEventsDelegatesHolder<BGEventArgsEntityUpdated>> entityId2UpdateEntityListener;

        public event EventHandler<BGEventArgsAnyEntity> AnyEntityAdded;
        public event EventHandler<BGEventArgsAnyEntityBeforeAdded> AnyEntityBeforeAdded;
        public event EventHandler<BGEventArgsAnyEntity> AnyEntityDeleted;
        public event EventHandler<BGEventArgsAnyEntity> AnyEntityBeforeDeleted;
        public event EventHandler<BGEventArgsAnyEntityUpdated> AnyEntityUpdated;
        
        public event EventHandler<BGEventArgsAnyEntityUpdated> AnyEntityBeforeUpdated;
        public event EventHandler<BGEventArgsEntitiesOrder> EntitiesOrderChanged;

        /// <summary>
        /// add listener to row value changed event
        /// </summary>
        public void AddEntityUpdatedListener(BGId entityId, EventHandler<BGEventArgsEntityUpdated> handler)
        {
            entityId2UpdateEntityListener = entityId2UpdateEntityListener ?? new BGIdDictionary<BGEventsDelegatesHolder<BGEventArgsEntityUpdated>>();
            if (!entityId2UpdateEntityListener.TryGetValue(entityId, out var holder))
            {
                holder = new BGEventsDelegatesHolder<BGEventArgsEntityUpdated>();
                entityId2UpdateEntityListener.Add(entityId, holder);
            }

            holder.Handler += handler;
        }

        /// <summary>
        /// add listener to row deleted event
        /// </summary>
        public void AddEntityDeletedListener(BGId entityId, EventHandler<BGEventArgsEntity> handler)
        {
            entityId2DeleteEntityListener = entityId2DeleteEntityListener ?? new BGIdDictionary<BGEventsDelegatesHolder<BGEventArgsEntity>>();
            if (!entityId2DeleteEntityListener.TryGetValue(entityId, out var holder))
            {
                holder = new BGEventsDelegatesHolder<BGEventArgsEntity>();
                entityId2DeleteEntityListener.Add(entityId, holder);
            }

            holder.Handler += handler;
        }

        /// <summary>
        /// remove listener from row value changed event
        /// </summary>
        public void RemoveEntityUpdatedListener(BGId entityId, EventHandler<BGEventArgsEntityUpdated> handler)
        {
            if (entityId2UpdateEntityListener == null) return;
            if (!entityId2UpdateEntityListener.TryGetValue(entityId, out var holder)) return;
            holder.Handler -= handler;
        }

        /// <summary>
        /// remove listener to row deleted event
        /// </summary>
        public void RemoveEntityDeletedListener(BGId entityId, EventHandler<BGEventArgsEntity> handler)
        {
            if (entityId2DeleteEntityListener == null) return;
            if (!entityId2DeleteEntityListener.TryGetValue(entityId, out var holder)) return;
            holder.Handler -= handler;
        }


        internal void FireValueChanged(BGField field, BGEntity entity, bool nested = false)
        {
            if (!nested && events.ConsumeOnChange(Id)) return;
            if (entityId2UpdateEntityListener != null && entityId2UpdateEntityListener.TryGetValue(entity.Id, out var delegates))
            {
                if (delegates.Handler != null)
                    using (var args = BGEventArgsEntityUpdated.GetInstance(entity, field.Id))
                        delegates.Handler.Invoke(this, args);
            }

            if (AnyEntityUpdated != null)
                using (var args = BGEventArgsAnyEntityUpdated.GetInstance(entity, field.Id))
                    AnyEntityUpdated.Invoke(this, args);

            if (!nested) events.FireAnyChange();
        }

        internal void FireValueChanged<T>(BGField<T> field, BGEntity entity, T oldValue, T newValue)
        {
            if (events.ConsumeOnChange(Id)) return;
            if (entityId2UpdateEntityListener != null && entityId2UpdateEntityListener.TryGetValue(entity.Id, out var delegates))
            {
                if (delegates.Handler != null)
                    using (var args = BGEventArgsEntityUpdatedWithValue<T>.GetInstance(entity, field, oldValue, newValue))
                        delegates.Handler.Invoke(this, args);
            }

            if (AnyEntityUpdated != null)
                using (var args = BGEventArgsAnyEntityUpdatedWithValue<T>.GetInstance(entity, field, oldValue, newValue))
                    AnyEntityUpdated.Invoke(this, args);
        }
        
        internal void FireBeforeValueChanged<T>(BGField<T> field, BGEntity entity, T oldValue, T newValue)
        {
            if (events.ConsumeOnChange(Id)) return;

            if (AnyEntityBeforeUpdated != null)
                using (var args = BGEventArgsAnyEntityUpdatedWithValue<T>.GetInstance(entity, field, oldValue, newValue))
                    AnyEntityBeforeUpdated.Invoke(this, args);
        }

        internal void FireStoredValueChanged<T, TStoreType>(BGFieldCachedA<T, TStoreType> field, BGEntity entity, TStoreType oldValue, TStoreType newValue, bool nested = false)
        {
            if (!nested && events.ConsumeOnChange(Id)) return;
            if (entityId2UpdateEntityListener != null && entityId2UpdateEntityListener.TryGetValue(entity.Id, out var delegates))
            {
                if (delegates.Handler != null)
                    using (var args = BGEventArgsEntityUpdatedWithValue<T, TStoreType>.GetInstance(entity, field, oldValue, newValue))
                        delegates.Handler.Invoke(this, args);
            }

            if (AnyEntityUpdated != null)
                using (var args = BGEventArgsAnyEntityUpdatedWithValue<T, TStoreType>.GetInstance(entity, field, oldValue, newValue))
                    AnyEntityUpdated.Invoke(this, args);

            if (!nested) events.FireAnyChange();
        }

        internal void FireEntityBeforeDelete(BGEntity entity)
        {
            if (events.ConsumeOnEntityDelete(Id)) return;
            if (AnyEntityBeforeDeleted != null)
                using (var args = BGEventArgsAnyEntity.GetInstance(entity))
                    AnyEntityBeforeDeleted.Invoke(this, args);
        }

        internal void FireEntityDeleted(BGEntity entity)
        {
            if (events.ConsumeOnEntityDelete(Id)) return;
            if (entityId2DeleteEntityListener != null && entityId2DeleteEntityListener.TryGetValue(entity.Id, out var delegates))
            {
                if (delegates.Handler != null)
                    using (var args = BGEventArgsEntity.GetInstance(entity))
                        delegates.Handler.Invoke(this, args);
            }

            if (AnyEntityDeleted != null)
                using (var args = BGEventArgsAnyEntity.GetInstance(entity))
                    AnyEntityDeleted.Invoke(this, args);

            events.FireAnyChange();
        }

        internal void FireEntityAdded(BGEntity entity)
        {
            if (events.ConsumeOnEntityAdded(Id)) return;

            if (AnyEntityAdded != null)
                using (var args = BGEventArgsAnyEntity.GetInstance(entity))
                    AnyEntityAdded.Invoke(this, args);

            events.FireAnyChange();
        }
        internal void FireEntityBeforeAdded()
        {
            if (events.ConsumeOnEntityAdded(Id)) return;
            if (AnyEntityBeforeAdded != null)
                using (var args = BGEventArgsAnyEntityBeforeAdded.GetInstance(this))
                    AnyEntityBeforeAdded.Invoke(this, args);
        }

        internal void FireEntitiesOrderChanged()
        {
            if (events.ConsumeOnEntitiesOrderChanged(Id)) return;
            if (EntitiesOrderChanged != null)
                using (var args = BGEventArgsEntitiesOrder.GetInstance(this))
                    EntitiesOrderChanged.Invoke(this, args);

            events.FireAnyChange();
        }


        internal void TransferEventsTo(BGEventsHolder eventsHolder)
        {
            if (AnyEntityAdded != null)
            {
                eventsHolder.AddOnAnyEntityAddedListeners(Id, AnyEntityAdded.GetInvocationList());
                AnyEntityAdded = null;
            }
            if (AnyEntityBeforeAdded != null)
            {
                eventsHolder.AddOnAnyEntityBeforeAddedListeners(Id, AnyEntityBeforeAdded.GetInvocationList());
                AnyEntityBeforeAdded = null;
            }

            if (AnyEntityUpdated != null)
            {
                eventsHolder.AddOnAnyEntityUpdatedListeners(Id, AnyEntityUpdated.GetInvocationList());
                AnyEntityUpdated = null;
            }
            if (AnyEntityBeforeUpdated != null)
            {
                eventsHolder.AddOnAnyEntityBeforeUpdatedListeners(Id, AnyEntityBeforeUpdated.GetInvocationList());
                AnyEntityBeforeUpdated = null;
            }

            if (AnyEntityDeleted != null)
            {
                eventsHolder.AddOnAnyEntityDeletedListeners(Id, AnyEntityDeleted.GetInvocationList());
                AnyEntityDeleted = null;
            }

            if (EntitiesOrderChanged != null)
            {
                eventsHolder.AddOnEntitiesOrderChangedListeners(Id, EntitiesOrderChanged.GetInvocationList());
                EntitiesOrderChanged = null;
            }

            if (entityId2UpdateEntityListener?.Count > 0) eventsHolder.AddOnEntityUpdatedListeners(Id, entityId2UpdateEntityListener);
            if (entityId2DeleteEntityListener?.Count > 0) eventsHolder.AddOnEntityDeletedListeners(Id, entityId2DeleteEntityListener);
        }

        internal void TransferEventsFrom(BGEventsHolder eventsHolder)
        {
            var delegates = eventsHolder.GetOnAnyEntityAddedListeners(Id);
            if (delegates != null && delegates.Length > 0)
            {
                foreach (var @delegate in delegates) AnyEntityAdded += (EventHandler<BGEventArgsAnyEntity>)@delegate;
            }
            
            delegates = eventsHolder.GetOnAnyEntityBeforeAddedListeners(Id);
            if (delegates != null && delegates.Length > 0)
            {
                foreach (var @delegate in delegates) AnyEntityBeforeAdded += (EventHandler<BGEventArgsAnyEntityBeforeAdded>)@delegate;
            }

            delegates = eventsHolder.GetOnAnyEntityUpdatedListeners(Id);
            if (delegates != null && delegates.Length > 0)
            {
                foreach (var @delegate in delegates) AnyEntityUpdated += (EventHandler<BGEventArgsAnyEntityUpdated>)@delegate;
            }

            delegates = eventsHolder.GetOnAnyEntityBeforeUpdatedListeners(Id);
            if (delegates != null && delegates.Length > 0)
            {
                foreach (var @delegate in delegates) AnyEntityBeforeUpdated += (EventHandler<BGEventArgsAnyEntityUpdated>)@delegate;
            }

            delegates = eventsHolder.GetOnAnyEntityDeletedListeners(Id);
            if (delegates != null && delegates.Length > 0)
            {
                foreach (var @delegate in delegates) AnyEntityDeleted += (EventHandler<BGEventArgsAnyEntity>)@delegate;
            }

            delegates = eventsHolder.GetOnEntitiesOrderChangedListeners(Id);
            if (delegates != null && delegates.Length > 0)
            {
                foreach (var @delegate in delegates) EntitiesOrderChanged += (EventHandler<BGEventArgsEntitiesOrder>)@delegate;
            }

            entityId2UpdateEntityListener = eventsHolder.GetOnEntityUpdatedListeners(Id);

            entityId2DeleteEntityListener = eventsHolder.GetOnEntityDeletedListeners(Id);
        }

        //========================================================================================
        //              Binary
        //========================================================================================
        // reconstruct table from binary stream 
        internal static BGMetaEntity FromBinary(BGBinaryReader binder, BGRepo repo)
        {
            var version = binder.ReadInt();
            switch (version)
            {
                case 1:
                {
                    var id = binder.ReadId();
                    var name = binder.ReadString();
                    var type = binder.ReadString();
                    var config = binder.ReadByteArray();
                    var system = binder.ReadBool();
                    var addon = binder.ReadString();
                    var nameUnique = binder.ReadBool();
                    var singleton = binder.ReadBool();
                    var nameEmpty = binder.ReadBool();
                    var meta = Create(repo, type, id, name, config, system, addon, nameUnique, singleton, nameEmpty);
                    meta.SetComment(binder.ReadString());
                    return meta;
                }
                case 2:
                case 3:
                {
                    var typeCode = binder.ReadUShort();
                    string type = null;
                    if (typeCode == 0) type = binder.ReadString();
                    var id = binder.ReadId();
                    var name = binder.ReadString();
                    // var type = binder.ReadString();
                    var config = binder.ReadByteArray();
                    var system = binder.ReadBool();
                    var addon = binder.ReadString();
                    var nameUnique = binder.ReadBool();
                    var singleton = binder.ReadBool();
                    var nameEmpty = binder.ReadBool();
                    var meta = typeCode == 0
                        ? Create(repo, type, id, name, config, system, addon, nameUnique, singleton, nameEmpty)
                        : BGMetaTypeCodeFactory.Instance.Create(repo, typeCode, id, name, config, system, addon, nameUnique, singleton, nameEmpty);
                    meta.SetComment(binder.ReadString());

                    //v.3
                    if (version == 3) meta.UserDefinedReadonly = binder.ReadBool();

                    return meta;
                }
                default:
                {
                    throw new BGException("Can not read meta from binary array: unsupported version $", version);
                }
            }
        }

        // flush table to binary stream
        internal static void ToBinary(BGBinaryWriter builder, BGMetaEntity meta)
        {
            //version
            builder.AddInt(3);

            //type code
            builder.AddUShort(meta.TypeCode);
            if (meta.TypeCode == 0) builder.AddString(meta.GetType().AssemblyQualifiedName);

            builder.AddId(meta.Id);
            builder.AddString(meta.Name);
            // builder.AddString(meta.GetType().AssemblyQualifiedName);
            builder.AddByteArray(meta.ConfigToBytes());
            builder.AddBool(meta.System);
            builder.AddString(meta.Addon);
            builder.AddBool(meta.UniqueName);
            builder.AddBool(meta.Singleton);
            builder.AddBool(meta.EmptyName);
            builder.AddString(meta.Comment);

            //v.3
            builder.AddBool(meta.UserDefinedReadonly);
        }

        /// <summary>
        /// Context to use while creating a row
        /// </summary>
        public class NewEntityContext
        {
            /// <summary>
            /// Entity ID if present
            /// </summary>
            public readonly BGId? EntityId;

            /// <summary>
            /// Callback to use before new entity event is fired. Can be used for initializing row's fields
            /// </summary>
            public readonly Action<BGEntity> Callback;

            public NewEntityContext(Action<BGEntity> callback)
            {
                Callback = callback;
            }

            public NewEntityContext(BGId entityId, Action<BGEntity> callback)
            {
                EntityId = entityId;
                Callback = callback;
            }
        }
    }
}