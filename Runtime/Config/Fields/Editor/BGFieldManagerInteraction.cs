/*
<copyright file="BGFieldManagerAnimationCurve2018.cs" company="Origine">
    Copyright (c) 2018-2020 All Rights Reserved
</copyright>
*/

using System;

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerInteraction : BGFieldManagerA
    {
        public override void Edit(BGEntityViewContext context, BGField field, BGEntity entity, BGFieldViewContext fieldContext)
        {
            var nested = (BGFieldNested)field;

            var value = nested.OwnerRelation.GetRelatedIn(entity.Id);
            var nameField = BGFieldManagerRelationA.GetNameField(nested.NestedMeta);

            var text = string.Empty;
            try
            {
                text = BGEditorUtility.GetButtonText(value, e => nameField[e.Index]);
            }
            catch (Exception ex)
            {
                text = ex.Message;
                Debug.LogError(ex);
            }

            if (!GUILayout.Button(text, BGFieldManagerWithButtonA.GetButtonStyle(fieldContext.Last, value.Count != 0), fieldContext.Options))
                return;

            context.SetLastEditRequestEntityId(entity.Id, field.Id);

            //navigation
            if (!BGEntityNavigation.IgnoreNavigation)
            {
                BGEntityNavigation.ClearForward();
                BGEntityNavigation.AddBack(entity.MetaId, entity.Id);
            }

            BGEditorUtility.ResetKeyboardControl();
            //if (context.HistoryManager != null)
            //{
            //    BGEditorUtility.ResetHotControl();
            //    context.HistoryManager.Push(entity.Meta.Name + "[" + entity.Name + "]", new BGTableNested(context, entity, nested.OwnerRelation));
            //}
            //else
            {
                var viewDelegate = new NestedViewDeletgate();
                var pane = new BGVerticalPane();
                viewDelegate.Delegate = pane;
                var newContext = new BGEntityViewContext(context.Mode, new BGHistoryManager(viewDelegate));
                var table = new BGTableNested(newContext, entity, nested.OwnerRelation);
                pane.Add(table);

                BGPopup.Popup("Nested entities", 600, 400, popup => { viewDelegate.Gui(); });
            }
        }

        public override string SettingsToString(BGField field) => "Nested: " + ((BGFieldNested)field).NestedMeta.Name;

        public override AddHandler GetAddHandler() => new AddHandlerNested();

        private class NestedViewDeletgate : BGViewWithDelegate
        {
        }

        private class AddHandlerNested : AddHandler
        {
            public override bool HasGUI => false;

            public override void OnGui(BGMetaEntity meta, Type fieldType)
            {
            }

            public override void AddField(BGMetaEntity meta, string name, Type fieldType)
            {
                var error = BGPaneMeta.CheckMetaNameCaseInsensitive(name);
                if (error != null) throw new Exception(error);
                new BGFieldNested(meta, name);
            }
        }
    }
}