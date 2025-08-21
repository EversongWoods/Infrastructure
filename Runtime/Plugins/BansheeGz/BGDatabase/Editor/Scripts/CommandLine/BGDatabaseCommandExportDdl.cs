/*
<copyright file="BGDatabaseCommandExportDdl.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;
using System.Text;

namespace Origine.BGDatabase.Editor
{
    /// <summary>
    /// export ddl schema command (NOT READY)
    /// </summary>
    public class BGDatabaseCommandExportDdl : BGDatabaseCommandA
    {
        private string file;
        private bool ddl;
        private bool data;
        private bool constraintsOn;

        public override string[] Identifiers
        {
            get { return new[] { "EXPORT", "TO" }; }
        }

        public override int Stages => 1;

        public override void Init(BGRepo repo, int line, string[] tokens)
        {
            base.Init(repo, line, tokens);
            if (tokens.Length < 3) throw new BGException("Invalid format for '$' command, line($) : file name is missing", Name, line);
            file = tokens[2];

            if (tokens.Length <= 3) return;

            for (var i = 3; i < tokens.Length; i++)
                switch (@tokens[i].ToLower())
                {
                    case "ddl":
                    {
                        ddl = true;
                        constraintsOn = true;
                        break;
                    }
                    case "data":
                    {
                        data = true;
                        constraintsOn = true;
                        break;
                    }
                    default:
                    {
                        throw new BGException("Unrecognizable option [$] for command [$], line($)", tokens[i], Name, line);
                    }
                }
        }

        public override void Execute()
        {
            var b = new StringBuilder();

            if (!constraintsOn || constraintsOn && ddl) ExportDdl(b);
        }

        private static void ExportDdl(StringBuilder b)
        {
            var relations = new List<BGField>();
            BGRepo.I.ForEachMeta(meta =>
            {
                Append(b, "CREATE TABLE $", meta.Name);
                meta.ForEachField(field =>
                {
                });
//                BGDatabaseCommandCreateTable.GetFieldType()

                b.AppendLine();
            });
        }

        private static void Append(StringBuilder b, string value, params object[] parameters)
        {
            b.AppendLine(BGUtil.Format(value, parameters));
        }

        public override BGDatabaseCommandI Create()
        {
            return new BGDatabaseCommandExportDdl();
        }
    }
}