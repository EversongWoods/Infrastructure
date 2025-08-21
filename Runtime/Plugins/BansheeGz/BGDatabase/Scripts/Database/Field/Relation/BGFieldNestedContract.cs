using System.Collections.Generic;

namespace Origine.BGDatabase
{
    public interface BGFieldNestedContract : BGFieldContract<List<BGEntity>>,  BGRelationI, BGFieldWithCustomConfigI
    {
        BGId OwnerRelationId { get; }
        BGFieldRelationSingleContract OwnerRelation { get; }
        BGMetaEntity NestedMeta { get; }
    }
}