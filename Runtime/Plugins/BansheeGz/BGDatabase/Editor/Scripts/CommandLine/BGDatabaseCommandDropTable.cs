/*
<copyright file="BGDatabaseCommandDropTable.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    /// <summary>
    /// drop table command.  
    /// </summary>
    public class BGDatabaseCommandDropTable : BGDatabaseCommandA
    {
        private string metaName;

        public override string[] Identifiers
        {
            get { return new[] { "DROP", "TABLE" }; }
        }

        public override int Stages => 1;

        public override void Init(BGRepo repo, int line, string[] tokens)
        {
            base.Init(repo, line, tokens);
            if (tokens.Length < 3) throw new BGException("Invalid format for '$' command, line($) : table name is missing", Name, line);
            metaName = tokens[2];
        }

        public override void Execute()
        {
            var meta = repo.GetMeta(metaName);
            meta?.Delete();
        }

        public override BGDatabaseCommandI Create()
        {
            return new BGDatabaseCommandDropTable();
        }
    }
}