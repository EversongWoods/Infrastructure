/*
<copyright file="BGPlasticSCMStateDb0.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGPlasticSCMStateDb0 : BGPlasticSCMStateDbA
    {
        public string ServerPath;
        public int ChangeSet;
        public string Repo;
        public string Server;
        public string Branch;
        public bool Changed;


        public BGPlasticSCMStateDb0(BGPlasticSCMState state) : base(state)
        {
        }

        public override void Reset()
        {
            base.Reset();
            ServerPath = null;
            ChangeSet = -1;
            Repo = null;
            Server = null;
            Branch = null;
            Changed = false;
        }

        public override void Update()
        {
            var name2Param = state.Cli.ExecuteWithDictionaryResult("cm fileinfo \"" + state.DB1State.LocalDbFilePath + $"\" --fields={BGPlasticSCMConstants.ServerPath}");

            BGPlasticSCMException.Throw(!name2Param.ContainsKey(BGPlasticSCMConstants.ServerPath), $"It looks like the main database file ({BGPlasticSCMConstants.MainDbFileName}) is not under Plastic SCM");

            ServerPath = GetFolder(BGUtil.Get(name2Param, BGPlasticSCMConstants.ServerPath));

            // cm status {path} --machinereadable
            var statusResult = state.Cli.ExecuteWithListResult($"cm status \"{state.DB1State.LocalDbFilePath}\" --machinereadable");
            if (statusResult.Count > 1 && statusResult[1].StartsWith("CH")) Changed = true;


            var status = state.Cli.ExecuteWithTokensResult($"cm status --machinereadable --header --fieldseparator={BGPlasticSCMCliHelper.SeparatorSymbol}", 4);

            var changeSet = status[1];
            BGPlasticSCMException.Throw(!int.TryParse(changeSet, out ChangeSet), $"Unable to parse changeset number as int, changeset={changeSet}");
            
            Repo = status[2];
            Server = status[3];

            Branch = GetBranchByCs(state.Cli, ChangeSet);

            // var files = BGPlasticSCMCliHelper.ExecuteWithListResult("cm ls " + ServerPath + $" --tree={cs}&{repo}@{server}" + " --format={name}", ProjectRoot);
            var files = state.Cli.ExecuteWithListResult("cm ls \"" + ServerPath + $"\" --tree={ChangeSet}@{Repo}@{Server}" + " --format={name}");
            var mainFileFound = FilterDbFiles(files);
            BGPlasticSCMException.Throw(!mainFileFound, $"Main database file {BGPlasticSCMConstants.MainDbFileName} can not be found on the server at changeset=" + ChangeSet);
            Files = files;
        }
    }
}