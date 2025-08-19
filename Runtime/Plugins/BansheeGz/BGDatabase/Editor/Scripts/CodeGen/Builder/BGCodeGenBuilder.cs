/*
<copyright file="BGCodeGenAbstractBuilder.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Text;

namespace Origine.BGDatabase.Editor
{
    public class BGCodeGenBuilder : BGCodeGenBuilder.BuilderI
    {
        private int linesCount;
        protected readonly StringBuilder stringBuilder;

        public int Indent { get; set; }

        public IDisposable Braces => new BracesHelper(this);

        public string Content => stringBuilder.ToString();

        public int LinesCount => linesCount;

        public BGCodeGenBuilder()
        {
            stringBuilder = new StringBuilder();
        }

        //================================================================================================
        //                                              Builder
        //================================================================================================
        public void AppendLine(string line, params object[] args)
        {
            linesCount++;
            // for (var i = 0; i < Indent; i++) stringBuilder.Append('\t');
            if (Indent > 0) stringBuilder.Append('\t', Indent);

            if (args == null || args.Length == 0) stringBuilder.AppendLine(line);
            else
                try
                {
                    var argsLength = args.Length;
                    var tokens = line.Split('$');
                    if (tokens.Length > argsLength + 1)
                        throw new BGException("Incorrect usage of Format() method: number of tokens greater than number of arguments+1: $>$", tokens.Length, argsLength + 1);

                    stringBuilder.Append(tokens[0]);
                    for (var i = 1; i < tokens.Length; i++) stringBuilder.Append(args[i - 1]).Append(tokens[i]);
                    stringBuilder.AppendLine();
                }
                catch (Exception e)
                {
                    throw new Exception("Can not format a message: " + e.Message, e);
                }
        }


        public void AppendLine()
        {
            linesCount++;
            stringBuilder.AppendLine();
        }

        public void Clear()
        {
            stringBuilder?.Clear();
            linesCount = 0;
            Indent = 0;
        }

        public bool Has(string value)
        {
            if (value == null) return false;
            var content = Content;
            if (content == null) return false;
            return content.Contains(value);
        }

        public struct BracesHelper : IDisposable
        {
            private readonly BuilderI codeGen;

            public BracesHelper(BuilderI codeGen)
            {
                this.codeGen = codeGen;
                codeGen.AppendLine("{");
                codeGen.Indent++;
            }

            public void Dispose()
            {
                codeGen.Indent--;
                codeGen.AppendLine("}");
            }
        }


        public interface BuilderI
        {
            int LinesCount { get; }
            void AppendLine(string line, params object[] args);
            void AppendLine();
            IDisposable Braces { get; }
            int Indent { get; set; }
            string Content { get; }
            void Clear();
        }
    }
}