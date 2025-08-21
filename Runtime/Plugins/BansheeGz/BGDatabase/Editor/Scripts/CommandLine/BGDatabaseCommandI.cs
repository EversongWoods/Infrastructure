/*
<copyright file="BGDatabaseCommandI.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    /// <summary>
    /// Script command 
    /// </summary>
    public interface BGDatabaseCommandI
    {
        string[] Identifiers { get; }
        string Name { get; }
        int Stages { get; }
        void Execute();
        void Init(BGRepo repo, int line, string[] tokens);
        void AddParameters(int line, string tokens);
        BGDatabaseCommandI Create();
    }
}