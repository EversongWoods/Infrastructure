/*
<copyright file="BGPlasticSCMStateProcessorBranch.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGPlasticSCMStateProcessorBranch : BGPlasticSCMStateProcessorA
    {
        public BGPlasticSCMStateProcessorBranch(BGPlasticSCMStateDb2 state2) : base(state2)
        {
        }

        public override void Process()
        {
            BGPlasticSCMException.Throw(string.IsNullOrEmpty(state2.CustomBranch), $"Provided custom branch is null");
            state2.ServerPath = state.DB2State.ServerPathOverride ? state.DB2State.CustomServerPath : state.DB0State.ServerPath;
            BGPlasticSCMException.Throw(string.IsNullOrEmpty(state2.ServerPath), $"Server path is null");
            BGPlasticSCMStateProcessorSameBranch.UpdateByBranch(state.Cli, state2, state2.CustomBranch, state.DB0State.Repo, state.DB0State.Server);
        }
    }
}