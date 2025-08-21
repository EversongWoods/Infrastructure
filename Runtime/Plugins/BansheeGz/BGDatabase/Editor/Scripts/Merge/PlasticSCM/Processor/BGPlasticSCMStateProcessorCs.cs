/*
<copyright file="BGPlasticSCMStateProcessorCs.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGPlasticSCMStateProcessorCs : BGPlasticSCMStateProcessorA
    {
        public BGPlasticSCMStateProcessorCs(BGPlasticSCMStateDb2 state2) : base(state2)
        {
        }

        public override void Process()
        {
            BGPlasticSCMException.Throw(string.IsNullOrEmpty(state2.CustomChangeSet), $"Provided custom change set number is null");
            BGPlasticSCMException.Throw(!int.TryParse(state2.CustomChangeSet, out var cs), $"Can not parse provided change set number as int, change set={state2.CustomChangeSet}");
            
            //try to find provided cs
            var csResult = state.Cli.ExecuteWithStringResult($"cm log cs:{cs} --csformat={{changesetid}}");
            BGPlasticSCMException.Throw(csResult!=cs.ToString(), $"It looks like provided changeset does not exists, error={csResult}");
            
            state2.ChangeSet = cs;
            state2.Branch = BGPlasticSCMStateDbA.GetBranchByCs(state.Cli, state2.ChangeSet);
            state2.ServerPath = state.DB2State.ServerPathOverride ? state.DB2State.CustomServerPath : state.DB0State.ServerPath;
            BGPlasticSCMStateProcessorSameBranch.SetFilesByCs(state.Cli, state2, state.DB0State.Repo, state.DB0State.Server);
        }
    }
}