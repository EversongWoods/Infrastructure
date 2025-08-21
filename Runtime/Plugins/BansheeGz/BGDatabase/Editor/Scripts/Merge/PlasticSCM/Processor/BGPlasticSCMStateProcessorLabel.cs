/*
<copyright file="BGPlasticSCMStateProcessorLabel.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public class BGPlasticSCMStateProcessorLabel : BGPlasticSCMStateProcessorA
    {
        public BGPlasticSCMStateProcessorLabel(BGPlasticSCMStateDb2 state2) : base(state2)
        {
        }

        public override void Process()
        {
            BGPlasticSCMException.Throw(string.IsNullOrEmpty(state2.CustomLabel), $"Provided custom label is null");
            var csString = state.Cli.ExecuteWithStringResult($"cm find label where name='{state2.CustomLabel}' --nototal --format={{changeset}}");
            BGPlasticSCMException.Throw(string.IsNullOrEmpty(csString), $"Can not find the changeset for label={state2.CustomLabel}");
            BGPlasticSCMException.Throw(!int.TryParse(csString, out var cs), $"Can not parse change set number as int: {csString}");
            state2.ChangeSet = cs;
            state2.Branch = BGPlasticSCMStateDbA.GetBranchByCs(state.Cli, state2.ChangeSet);
            state2.ServerPath = state.DB2State.ServerPathOverride ? state.DB2State.CustomServerPath : state.DB0State.ServerPath;
            BGPlasticSCMStateProcessorSameBranch.SetFilesByCs(state.Cli, state2, state.DB0State.Repo, state.DB0State.Server);
        }
    }
}