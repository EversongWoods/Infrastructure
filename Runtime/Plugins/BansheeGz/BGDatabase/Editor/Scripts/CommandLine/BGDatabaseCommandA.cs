/*
<copyright file="BGDatabaseCommandA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public abstract class BGDatabaseCommandA : BGDatabaseCommandI
    {
        protected BGRepo repo;
        protected int line;

        public abstract string[] Identifiers { get; }

        public string Name => string.Join(" ", Identifiers);

        public abstract int Stages { get; }

        public abstract void Execute();

        public virtual void Init(BGRepo repo, int line, string[] tokens)
        {
            this.repo = repo;
            this.line = line;
        }

        public virtual void AddParameters(int line, string tokens)
        {
            throw new BGException("This command does not support parameters, line($)", line);
        }

        public abstract BGDatabaseCommandI Create();
    }
}