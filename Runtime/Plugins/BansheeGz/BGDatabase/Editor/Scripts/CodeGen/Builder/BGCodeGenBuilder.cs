/*
<copyright file="BGCodeGenBuilder.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Text;

namespace Origine.BGDatabase.Editor
{
    public class BGCodeGenBuilder : BGCodeGenBuilder.BuilderI
    {
        private int linesCount;
        private readonly StringBuilder stringBuilder;

        public int Indent { get; set; }

        public IDisposable Braces => new BracesHelper(this);

        public string Content => stringBuilder.ToString();

        public int LinesCount => linesCount;

        private bool lineStart = true;
        
        public BGCodeGenBuilder()
        {
            stringBuilder = new StringBuilder();
        }

        //================================================================================================
        //                                              Builder
        //================================================================================================
        public void Append(string line, params object[] args)
        {
            CheckIndent();
            if (args == null || args.Length == 0) stringBuilder.Append(line);
            else
            {
                try
                {
                    ProcessArguments(line, args);
                }
                catch (Exception e)
                {
                    throw new Exception($"Can not format a message {line}: " + e.Message, e);
                }
            }
        }

        public void AppendLine(string line, params object[] args)
        {
            linesCount++;
            CheckIndent();

            if (args == null || args.Length == 0) stringBuilder.AppendLine(line);
            else
                try
                {
                    ProcessArguments(line, args);
                    stringBuilder.AppendLine();
                }
                catch (Exception e)
                {
                    throw new Exception($"Can not format a message {line}: " + e.Message, e);
                }
            lineStart = true;
        }

        private void ProcessArguments(string line, object[] args)
        {
            var argsLength = args.Length;
            var tokens = line.Split('$');
            if (tokens.Length > argsLength + 1)
                throw new BGException("Incorrect usage of Format() method: number of tokens greater than number of arguments+1: $>$", tokens.Length,
                    argsLength + 1);

            stringBuilder.Append(tokens[0]);
            for (var i = 1; i < tokens.Length; i++) stringBuilder.Append(args[i - 1]).Append(tokens[i]);
        }


        public void AppendLine()
        {
            linesCount++;
            stringBuilder.AppendLine();
            lineStart = true;
        }

        public void Clear()
        {
            stringBuilder?.Clear();
            linesCount = 0;
            Indent = 0;
            lineStart = true;
        }

        public bool Has(string value)
        {
            if (value == null) return false;
            var content = Content;
            if (content == null) return false;
            return content.Contains(value);
        }
        
        private void CheckIndent()
        {
            if (!lineStart) return;
            lineStart = false;
            if (Indent > 0) stringBuilder.Append('\t', Indent);
        }


        public readonly struct BracesHelper : IDisposable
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
            void Append(string line, params object[] args);
            void AppendLine(string line, params object[] args);
            void AppendLine();
            IDisposable Braces { get; }
            int Indent { get; set; }
            string Content { get; }
            void Clear();
        }
    }
}