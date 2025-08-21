using System.Collections.Generic;

namespace Origine.BGDatabase
{
    public interface BGMetaNestedContract : BGMetaEntityContract
    {
        BGMetaEntity Owner { get; }
        BGId OwnerRelationId { get; }
        BGFieldRelationSingleContract OwnerRelation { get; }
        BGMetaEntity TopLevelOwner { get; }
        BGFieldNested OwnerNestedField { get; }
        BGEntity GetOwner(BGEntity nestedEntity);
        List<BGEntity> GetNested(BGEntity owner, List<BGEntity> result = null);
        List<T> GetNestedGeneric<T>(BGEntity owner, List<T> result = null) where T : BGEntity;
        
        BGEntity NewEntity(BGEntity owner);
        BGEntity NewEntity(BGEntity owner, BGId entityId);
        BGEntity NewEntity(BGEntity owner, BGMetaEntity.NewEntityContext context);
    }
}