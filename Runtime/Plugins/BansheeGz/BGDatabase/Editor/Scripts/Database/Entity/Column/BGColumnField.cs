/*
<copyright file="BGColumnField.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public class BGColumnField : BGTableView<BGEntity>.Column, BGFieldColumnI, BGEntitiesColumnI
    {
        protected readonly BGField field;
        protected readonly BGDataProtectionUI protectionUi;
        protected readonly BGFieldManagerA editor;
        protected readonly BGEntityViewContext entityContext;
        private readonly BGTableShortCutsController shortCutsController;
        private readonly bool columnDisabled;
        private readonly BGKeyboardNavigationHolder keyboardNavigationHolder;
        public BGTableEntityRowHighlighter rowHighLighter;

        public BGField Field => field;

        public string ColumnId { get; }

        public BGColumnField(BGEntityViewContext entityContext, BGField field, BGFieldManagerA editor,
            BGEntitySelection selection, BGDataProtectionUI protectionUi, BGTableShortCutsController shortCutsController, 
            BGKeyboardNavigationHolder keyboardNavigationHolder) 
            : base( field.Name + (field is BGFieldNested ? " \u2192" :""))
        {
            this.field = field;
            ColumnId = field.Id.ToString();
            this.protectionUi = protectionUi;
            this.editor = editor;
            this.entityContext = entityContext;
            this.shortCutsController = shortCutsController;
            this.keyboardNavigationHolder = keyboardNavigationHolder;

            UseGuiMethod = true;

            columnDisabled = field.System && !(field is BGFieldEntityName) || protectionUi.PaintEnabled;
            Tooltip = () =>
            {
                var tooltip = field.Description + (string.IsNullOrEmpty(field.Comment) ? "" : " (" + field.Comment + ")");
                if (BGValidation.On)
                {
                    var log = BGValidation.GetFieldLog(field.Id);
                    if (log?.HasError == true) tooltip += Environment.NewLine + log.ToString(10);
                }

                if (field is BGFieldRelationSingleContract || field is BGFieldManyRelationsSingleContract) tooltip += Environment.NewLine + "Right+Click to navigate to related entity";

                return tooltip;
            };
            if (protectionUi.PaintEnabled) OnHeaderDraw = rect => protectionUi.ProcessHeader(field, rect);

            if (editor is BGFieldManagerA.FieldPostProcessor postProcessor) OnComplete = () => postProcessor.PostProcess();
        }

        public override void OnGui(BGEntity row, BGFieldViewContext context)
        {
            keyboardNavigationHolder.KeyboardNavigation?.Before(field, editor, row);
            
            using (BGUsingEditor.DisableGUI(columnDisabled)) editor.Edit(entityContext, field, row, context);
            
            keyboardNavigationHolder.KeyboardNavigation?.After(field, editor,  row);

            protectionUi.ProcessCell(field, row, context);
            rowHighLighter?.FieldPostProcess(row, context, this);
            shortCutsController?.Process(context, field, row);

            // base.OnGui(row, context);
        }
    }
}