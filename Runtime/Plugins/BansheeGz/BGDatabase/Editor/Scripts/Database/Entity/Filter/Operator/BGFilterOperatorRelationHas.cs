/*
<copyright file="BGFilterOperatorRelationHas.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;
using System.Linq;

namespace Origine.BGDatabase.Editor
{
    public class BGFilterOperatorRelationHas : BGFilterOperatorA
    {
        private BGId relatedId;

        public override string Name => "relatedHas";

        public override bool Support(BGField field)
        {
            return field is BGFieldRelationMultipleContract;
        }

        public override string GetError(BGFilterFunction function)
        {
            if (!(function.Field is BGFieldRelationMultipleContract)) return "field is not multiple relation";
            if (relatedId.IsEmpty) return "Related entity not chosen";
            return null;
        }

        public override List<BGEntity> Filter(List<BGEntity> entities, BGFilterFunction function)
        {
            if (!(function.Field is BGFieldRelationMultipleContract relation)) return entities;
            if (relatedId.IsEmpty) return entities;

            return entities.FindAll(entity =>
            {
                var value = relation[entity.Index];
                if (value == null || value.Count == 0) return false;
                return value.FirstOrDefault(e => e.Id == relatedId) != null;
            });
        }

        public override string ConfigToString()
        {
            return relatedId.ToString();
        }

        public override void ConfigFromString(string config)
        {
            relatedId = BGId.Parse(config);
        }

        public override void Gui(BGFilterFunction filterFunction)
        {
            BGEditorUtility.Horizontal(() =>
            {
                BGEditorUtility.Label("Related entity", 120);
                if (!(filterFunction.Field is BGFieldRelationMultipleContract relation))
                {
                    BGEditorUtility.Label("field is not multiple relation");
                    return;
                }

                var message = "[No entity]";
                BGEntity relatedEntity = null;
                if (!relatedId.IsEmpty)
                {
                    relatedEntity = relation.RelatedMeta.GetEntity(relatedId);
                    message = relatedEntity == null ? "[Not found]" : BGEditorUtility.GetEntityName(relatedEntity);
                }

                if (!BGEditorUtility.Button(message)) return;

                var manager = BGMetaManagerA.GetManager(relation.RelatedMeta.GetType());
                var chooser = manager.GetEntityChoser(relation.RelatedMeta);

                if (relatedEntity != null) chooser.Selected = relatedEntity;

                var closeRequested = false;
                chooser.OnSelect = e =>
                {
                    relatedId = e.Id;
                    closeRequested = true;
                };
                BGPopup.Popup("Choose entity", 600, 600, popup =>
                {
                    chooser.Gui();

                    if (closeRequested) popup.Close();
                });
            });
        }

        public override string ToString(BGFilterFunction function)
        {
            var idMessage = relatedId.ToString();
            if (!relatedId.IsEmpty && function.Field is BGFieldRelationMultipleContract rel)
            {
                var e = rel.RelatedMeta.GetEntity(relatedId);
                if (e != null) idMessage = BGEditorUtility.GetEntityName(e);
            }

            return Name + " " + idMessage;
        }
    }
}