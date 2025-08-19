/*
<copyright file="BGFilterOperatorRelationEqual.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGFilterOperatorRelationEqual : BGFilterOperatorA
    {
        private BGId relatedId;

        public override string Name => "relatedEqual";

        public override bool Support(BGField field)
        {
            return field is BGFieldRelationSingle;
        }

        public override string GetError(BGFilterFunction function)
        {
            if (!(function.Field is BGFieldRelationSingle)) return "field is not single relation";
            if (relatedId.IsEmpty) return "Related entity not chosen";
            return null;
        }

        public override List<BGEntity> Filter(List<BGEntity> entities, BGFilterFunction function)
        {
            if (!(function.Field is BGFieldRelationSingle relation)) return entities;
            if (relatedId.IsEmpty) return entities;

            return entities.FindAll(entity =>
            {
                var value = relation[entity.Index];
                if (value == null) return false;
                return value.Id == relatedId;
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
                if (!(filterFunction.Field is BGFieldRelationSingle relation))
                {
                    BGEditorUtility.Label("field is not single relation");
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
            if (relatedId.IsEmpty || !(function.Field is BGFieldRelationSingle rel)) return Name + " " + idMessage;

            var e = rel.RelatedMeta.GetEntity(relatedId);
            if (e != null) idMessage = BGEditorUtility.GetEntityName(e);
            return Name + " " + idMessage;
        }
    }
}