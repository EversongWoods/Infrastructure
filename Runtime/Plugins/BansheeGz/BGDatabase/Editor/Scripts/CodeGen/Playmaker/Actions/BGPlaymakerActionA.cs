using System;
using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGPlaymakerActionA : BGCodeGenClass
    {
        protected readonly BGPlaymakerActionsGenerator generator;
        protected BGPlaymakerActionA(BGPlaymakerActionsGenerator generator)
        {
            this.generator = generator;
        }

        protected static void Finish(BGCodeGenBuilder.BuilderI b) => b.AppendLine("Finish();");

        public void AddActionCategoryWithTooltip(string tooltip)
        {
            Add(new BGCodeGenClass.Attribute("ActionCategory", "\"" + generator.RepoSettings.ActionCategory + "\""));
            Add(new BGCodeGenClass.Attribute("HutongGames.PlayMaker.Tooltip", tooltip));
        }

        protected static void AppendNotNull(BGCodeGenBuilder.BuilderI builder, string s)
        {
            if (!string.IsNullOrEmpty(s)) builder.AppendLine(s);
        }
        protected static void ReturnWithFinish(BGCodeGenBuilder.BuilderI b)
        {
            Finish(b);
            b.AppendLine("return;");
        }

    }
}