/*
<copyright file="BGPlasticSCMStateProcessorA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGPlasticSCMStateProcessorA
    {
        protected readonly BGPlasticSCMStateDb2 state2;
        protected readonly BGPlasticSCMState state;

        protected BGPlasticSCMStateProcessorA(BGPlasticSCMStateDb2 state2)
        {
            this.state2 = state2;
            this.state = state2.state;
        }

        public abstract void Process();
        
        protected static int GetLatestCsByBranch(BGPlasticSCMCliHelper cli, string branch)
        {
            var latestCsString = cli.ExecuteWithStringResult($"cm find branch where name='{GetBranchName(branch)}' --nototal --format={{changeset}}");
            if (!int.TryParse(latestCsString, out var latestCs)) return -1;
            return latestCs;
        }
        
        protected static string GetBranchName(string fullBranchName)
        {
            var index = fullBranchName.LastIndexOf('/');
            if (index == -1)return fullBranchName;

            return fullBranchName.Substring(index + 1, fullBranchName.Length - index - 1);
        }
       
    }
}