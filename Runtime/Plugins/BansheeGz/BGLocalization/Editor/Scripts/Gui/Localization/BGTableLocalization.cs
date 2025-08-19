/*
<copyright file="BGTableLocalization.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGTableLocalization : BGTableEntities
    {
        private readonly BGTranslationUi translation;

        // private readonly BGScrollView scrollView = new BGScrollView();

        public BGTableLocalization(BGMetaLocalizationA meta, BGEntityViewContext context) : base(meta, context)
        {
            if (meta.IsManagingItsOwnEntities)
            {
                //no add no delete
                OnAdd = null;
                BatchNotAllowed = true;
            }
            else OnAdd = () => NewEntity().Name = BGEditorUtility.GenerateEntityName(meta);

            translation = new BGTranslationUi(meta);

            UseScrollView = false;

            Reset();
        }

        protected override BGEntity NewEntity() => Meta.NewEntity();

        protected override void AddColumns()
        {
            base.AddColumns();

            if (Meta.IsManagingItsOwnEntities)
                //no delete (remove delete column)
                for (var i = 0; i < ColumnCount; i++)
                {
                    var column = GetColumn(i);
                    if (!column.IsServiceColumn || !string.Equals(column.Name, "D")) continue;

                    Delete(i);
                    break;
                }
        }

        protected override void OnHeaderDraw()
        {
            translation.Gui();
        }

        protected override BGColumnEntityIdWithMenu.MenuOption[] GetIdMenuOptions()
        {
            return new[]
            {
                new BGColumnEntityIdWithMenu.MenuOption(new GUIContent("Add LocalizationGo and assign id"), id =>
                {
                    WithSelectedGameObject(false, (go, entityGo) =>
                    {
                        var locGoType = BGUtil.GetType("Origine.BGDatabase.BGLocalizationGo");
                        BGEditorUtility.ExitIf(locGoType == null, "Can not load Origine.BGDatabase.BGLocalizationGo type");
                        entityGo = (BGLocalizationGoA)go.AddComponent(locGoType);
                        entityGo.EntityId = id;
                        EditorUtility.SetDirty(go);
                    });
                })
            };
        }

        protected override Column GetColumn(BGField field, BGFieldManagerA editor)
        {
            if (!(field is BGFieldLocaleI)) return base.GetColumn(field, editor);

            //ignore system fields being not editable
            return new ColumnWithTranslation(field, translation, editor, Context);
        }

        /*
        public override void Gui()
        {
            scrollView.Gui(() =>
            {
                using (BGUsingEditor.DisableGUI(translation.IsRunning))
                {
                    translation.Gui();
                    base.Gui();
                }
            });
        }
        */

        private class ColumnWithTranslation : Column, BGFieldColumnI
        {
            private readonly BGField field;
            private static GUIContent translateOutContent;
            private static GUIContent translateInContent;

            public BGField Field => field;

            public ColumnWithTranslation(BGField field, BGTranslationUi translation, BGFieldManagerA editor, BGEntityViewContext Context) : base(field.Name)
            {
                this.field = field;

                Tooltip = () => "Field[" + field.ValueType.Name + "] " + (string.IsNullOrEmpty(field.Comment) ? "" : ": " + field.Comment);
                Gui = (o, context) =>
                {
                    var editorShown = false;
                    var source = translation.SourceLocale;
                    var destination = translation.DestinationLocales;

                    var showTranslation = context.Width > 30 && field.ValueType == typeof(string) && source != null && destination != null && destination.Count > 0;
                    if (showTranslation)
                    {
                        var isSource = string.Equals(source.Name, field.Name);
                        var isDestination = !isSource && destination.Any(entity => string.Equals(entity.Name, field.Name));

                        if (isSource || isDestination)
                        {
                            var fieldOptions = new BGFieldViewContext(context.Width - 19, context.Height, 0, 1);
                            editor.Edit(Context, field, o, fieldOptions);
                            editorShown = true;

                            BGEditorUtility.Assign(ref translateInContent, () => new GUIContent("", "Translate to this locale using source locale"));
                            BGEditorUtility.Assign(ref translateOutContent, () => new GUIContent("", "Translate to all destination locales using this locale"));

                            var style = isSource ? BGStyleLocalization.TranslationOut : BGStyleLocalization.TranslationIn;
                            var content = isSource ? translateOutContent : translateInContent;

                            if (GUILayout.Button(content, style, BGEditorUtility.GetOptions(19, 19))) translation.Translate(o.Id, isSource ? null : field.Name);
                        }
                    }

                    if (!editorShown) editor.Edit(Context, field, o, context);
                };
            }
        }
    }
}