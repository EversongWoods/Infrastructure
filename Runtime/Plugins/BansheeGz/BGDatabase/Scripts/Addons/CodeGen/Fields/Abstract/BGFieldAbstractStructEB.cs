using System;


namespace Origine.BGDatabase
{
    public abstract class BGFieldAbstractStructEB<T, TV> : BGField<TV>, BGStorageI<TV>, BGFieldWithRawSetter<TV>, BGFieldReplacementI
        where T : BGEntity where TV : struct , IEquatable<TV>
    {
        protected BGMetaEntityWithEntitiesI<T> MetaTyped;

        // private static readonly EqualityComparer<TV> Comparer = EqualityComparer<TV>.Default;
        protected BGFieldAbstractStructEB(BGMetaEntityWithEntitiesI<T> meta, BGId id, string name) : base((BGMetaEntity)meta, id, name) => MetaTyped = meta;

        protected override Func<BGMetaEntity, BGId, string, BGField> CreateFieldFactory() => null;

        public void SetValue(T entity, ref TV value, TV newValue)
        {
            var repoEvents = events;
            switch (GetEventsState(repoEvents))
            {
                case BGEventsStateEnum.NoEvents:
                    value = newValue;
                    break;
                case BGEventsStateEnum.InBatch:
                    if (value.Equals(newValue)) return;
                    value = newValue;
                    repoEvents.ConsumeOnChange(MetaId);
                    break;
                case BGEventsStateEnum.AnyChangeOnly:
                    if (value.Equals(newValue)) return;
                    value = newValue;
                    repoEvents.FireAnyChange();
                    break;
                case BGEventsStateEnum.AllEvents:
                    if (value.Equals(newValue)) return;
                    FireBeforeValueChanged(entity, value, newValue);
                    var oldValue = value;
                    value = newValue;
                    FireValueChanged(entity, oldValue, value);
                    break;
                default:
                    throw new ArgumentOutOfRangeException("eventsState");
            }
        }

        public void SetRawValue(BGEntity entity, TV value) => SetRawValue((T)entity, value);

        public abstract Type ReplacementForField { get; }

        public override void Delete()
        {
            base.Delete();
            MetaTyped = null;
        }

        public override void Swap(int entityIndex1, int entityIndex2)
        {
            // should we do anything?
        }

        public override void MoveEntitiesValues(int fromIndex, int toIndex, int numberOfValues)
        {
            // should we do anything?
        }

        public override void ClearValues()
        {
            // should we do anything?
        }

        public override void ClearValue(int entityIndex)
        {
            if (events.On)
            {
                var oldValue = this[entityIndex];
                if (oldValue.Equals(default)) return;
                var entity = Meta[entityIndex];
                FireBeforeValueChanged(entity, oldValue, default);
                SetRawValue(MetaTyped.GetEntityTyped(entityIndex), default);
                FireValueChanged(entity, oldValue, default);
            }
            else SetRawValue(MetaTyped.GetEntityTyped(entityIndex), default);
        }

        /// <inheritdoc/>
        public override BGField CloneTo(BGCloneContextField context)
        {
            var clone = base.CloneTo(context);
            context.OnAfterFieldCreated?.Invoke(clone);
            if (context.copyValues)
                Meta.ForEachEntity(entity => clone.CopyValue(this, entity.Id, entity.Index, entity.Id));

            return clone;
        }


        public TV[] CopyRawValues()
        {
            var result = new TV[Meta.CountEntities];
            for (var i = 0; i < result.Length; i++) result[i] = GetStoredValue(i);
            return result;
        }

        public override void ForEachValue(Action<int> action)
        {
            var count = Meta.CountEntities;
            for (var i = 0; i < count; i++) action(i);
        }

        public override void DuplicateValue(BGId fromEntityId, int fromEntityIndex, BGId toEntityId) => CopyValue(this, fromEntityId, fromEntityIndex, toEntityId);

        /// <inheritdoc />
        public override void CopyValue(BGField fromField, BGId fromEntityId, int fromEntityIndex, BGId toEntityId)
            => CopyValue(new BGCopyCellRequest
            {
                FromField = fromField,
                FromEntityIndex = fromEntityIndex,
                ToEntityIndex = Meta.FindEntityIndex(toEntityId),
            });

        /// <inheritdoc />
        public override void CopyValue(BGCopyCellRequest request) =>
            request.Copy(this,
                () => SetRawValue(MetaTyped.GetEntityTyped(request.ToEntityIndex), ((BGStorable<TV>)request.FromField).GetStoredValue(request.FromEntityIndex)));

        public void SetStoredValue(int entityIndex, TV value) => SetRawValue(MetaTyped.GetEntityTyped(entityIndex), value);

        public TV GetStoredValue(int entityIndex) => GetRawValue(MetaTyped.GetEntityTyped(entityIndex));

        public override TV this[BGId entityId]
        {
            get
            {
                var entity = MetaTyped.GetEntityTyped(entityId);
                if (entity == null) throw new BGException("Can not find entity with specified id=$, meta=$, field=$.", entityId, MetaName, Name);
                return GetRawValue(entity);
            }
            set
            {
                var entity = MetaTyped.GetEntityTyped(entityId);
                if (entity == null) throw new BGException("Can not find entity with specified id=$, meta=$, field=$.", entityId, MetaName, Name);
                var repoEvents = events;
                switch (GetEventsState(repoEvents))
                {
                    case BGEventsStateEnum.NoEvents:
                        SetRawValue(entity, value);
                        break;
                    case BGEventsStateEnum.InBatch:
                        if (GetRawValue(entity).Equals(value)) return;
                        SetRawValue(entity, value);
                        repoEvents.ConsumeOnChange(MetaId);
                        break;
                    case BGEventsStateEnum.AnyChangeOnly:
                        if (GetRawValue(entity).Equals(value)) return;
                        SetRawValue(entity, value);
                        repoEvents.FireAnyChange();
                        break;
                    case BGEventsStateEnum.AllEvents:
                        var oldValue = GetRawValue(entity);
                        if (oldValue.Equals(value)) return;
                        FireBeforeValueChanged(entity, oldValue, value);
                        SetRawValue(entity, value);
                        FireValueChanged(entity, oldValue, value);
                        break;
                    default:
                        throw new ArgumentOutOfRangeException("eventsState");
                }
            }
        }

        public override TV this[int entityIndex]
        {
            get => GetRawValue(MetaTyped.GetEntityTyped(entityIndex));
            set
            {
                var entity = MetaTyped.GetEntityTyped(entityIndex);
                if (events.On)
                {
                    var oldValue = GetRawValue(entity);
                    if (oldValue.Equals(value)) return;
                    FireBeforeValueChanged(entity, oldValue, value);
                    SetRawValue(entity, value);
                    FireValueChanged(entity, oldValue, value);
                }
                else SetRawValue(entity, value);
            }
        }

        public override TV this[BGEntity entity]
        {
            get => GetRawValue((T)entity);
            set
            {
                var typedEntity = (T)entity;
                if (events.On)
                {
                    var oldValue = this[entity];
                    if (oldValue.Equals(value)) return;
                    FireBeforeValueChanged(entity, oldValue, value);
                    SetRawValue(typedEntity, value);
                    FireValueChanged(entity, oldValue, value);
                }
                else SetRawValue(typedEntity, value);
            }
        }

        public override bool AreStoredValuesEqual(BGField otherField, int myEntityIndex, int otherEntityIndex)
        {
            if (!(otherField is BGStorable<TV> typed)) return false;

            if (myEntityIndex >= Meta.CountEntities) ThrowIndexOutOfBoundOnRead(this, myEntityIndex);
            if (otherEntityIndex >= otherField.Meta.CountEntities) ThrowIndexOutOfBoundOnRead(otherField, otherEntityIndex);

            var myValue = GetStoredValue(myEntityIndex);
            var otherValue = typed.GetStoredValue(otherEntityIndex);
            return Equals(myValue, otherValue);
        }

        public abstract void SetRawValue(T entity, TV value);
        public abstract TV GetRawValue(T entity);

        protected static void ThrowIndexOutOfBoundOnRead(BGField field, int index)
        {
            if (field.IsDeleted)
                throw new Exception(
                    $"An attempt to read value from field [{field.Name}], which was deleted or unloaded. Field can be unloaded when database is reloaded");
            throw new Exception($"Index is out of bounds while trying to read a value from field [{field.FullName}], it's greater or equal to maxIndex, " + index +
                                ">=" + field.Meta.CountEntities);
        }
    }
}