/*
<copyright file="BGDatabaseCommandAlterTable.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    /// <summary>
    /// alter table command. If table/field is already present it will be omitted 
    /// </summary>
    public class BGDatabaseCommandAlterTable : BGDatabaseCommandA
    {
        private readonly List<string> toRemove = new List<string>();
        private readonly List<BGDatabaseCommandCreateTable.FieldProto> toAdd = new List<BGDatabaseCommandCreateTable.FieldProto>();
        private string metaName;

        public override string[] Identifiers
        {
            get { return new[] { "ALTER", "TABLE" }; }
        }

        public override int Stages => 1;

        public override void Init(BGRepo repo, int line, string[] tokens)
        {
            base.Init(repo, line, tokens);
            if (tokens.Length < 3) throw new BGException("Invalid format for '$' command, line($) : table name is missing", Name, line);
            metaName = tokens[2];
        }

        public override void AddParameters(int line, string command)
        {
            var tokens = command.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (tokens == null || tokens.Length == 0) throw new BGException("Can not read tokens at line($)", line);

            var isDrop = false;
            switch (tokens[0].ToLower())
            {
                case "add":
                {
                    break;
                }
                case "drop":
                {
                    isDrop = true;
                    break;
                }
                default:
                {
                    throw new BGException("Unknown command '$' at line $ ", tokens[0], line);
                }
            }

            if (tokens.Length < 2) throw new BGException("Missing column name at line $ ", line);
            if (isDrop) toRemove.Add(tokens[1]);
            else
            {
                if (tokens.Length < 3) throw new BGException("Missing column type at line $ ", line);
                toAdd.Add(new BGDatabaseCommandCreateTable.FieldProto(line, tokens[1], tokens[2]));
            }
        }

        public override void Execute()
        {
            if (!repo.HasMeta(metaName)) throw new BGException("Can not find meta with name '$', line($)", metaName, line);

            var meta = repo.GetMeta(metaName);
            //delete
            foreach (var fieldToRemove in toRemove)
                if (meta.HasField(fieldToRemove))
                    meta.GetField(fieldToRemove).Delete();

            //add
            foreach (var fieldToAdd in toAdd) BGDatabaseCommandCreateTable.CreateField(fieldToAdd, meta);
        }

        public override BGDatabaseCommandI Create()
        {
            return new BGDatabaseCommandAlterTable();
        }
    }
}