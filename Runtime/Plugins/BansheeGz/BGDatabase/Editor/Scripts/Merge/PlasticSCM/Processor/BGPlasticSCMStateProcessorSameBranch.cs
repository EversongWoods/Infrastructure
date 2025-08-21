/*
<copyright file="BGPlasticSCMStateProcessorSameBranch.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGPlasticSCMStateProcessorSameBranch : BGPlasticSCMStateProcessorA
    {
        public BGPlasticSCMStateProcessorSameBranch(BGPlasticSCMStateDb2 state2) : base(state2)
        {
        }

        public override void Process()
        {
            if (state2.ServerPathOverride)
            {
                var mainFilePath = state2.CustomServerPath + '/' + BGPlasticSCMConstants.MainDbFileName;
                var mainFileResponse = state.Cli.ExecuteWithStringResult($"cm ls {mainFilePath}  --tree=br:/{state.DB0State.Branch}@{state.DB0State.Repo}@{state.DB0State.Server}  --format={{name}}");
                BGPlasticSCMException.Throw(!string.Equals(mainFileResponse, BGPlasticSCMConstants.MainDbFileName),
                    $"Main database file {BGPlasticSCMConstants.MainDbFileName} can not be found on the server for Db # 2 at server path " + mainFilePath);
            }
            else FindCsAndServerPath();


            //we can not use main DB cs because files can be updated without updating main Db file, we need to use the latest cs in the branch
            //https://forum.plasticscm.com/topic/1361-how-to-find-out-which-is-the-last-changeset-number-in-the-workspace/

            UpdateByBranch(state.Cli, state2, state.DB0State.Branch, state.DB0State.Repo, state.DB0State.Server);
        }

        public static void UpdateByBranch(BGPlasticSCMCliHelper cli, BGPlasticSCMStateDb2 state2, string branch, string repo, string server)
        {
            var latestCs = GetLatestCsByBranch(cli, branch);
            BGPlasticSCMException.Throw(latestCs == -1, $"Can not retrieve the latest change set number for {branch} branch");
            state2.ChangeSet = latestCs;
            SetFilesByCs(cli, state2, repo, server);
            state2.Branch = BGPlasticSCMStateDbA.GetBranchByCs(cli, state2.ChangeSet);
        }

        public static void SetFilesByCs(BGPlasticSCMCliHelper cli, BGPlasticSCMStateDb2 state2, string repo, string server)
        {
            var files = GetFiles(cli, state2.RealServerPath, state2.ChangeSet, repo, server);
            var mainFileFound = BGPlasticSCMStateDbA.FilterDbFiles(files);
            BGPlasticSCMException.Throw(!mainFileFound, $"Main database file {BGPlasticSCMConstants.MainDbFileName} can not be found on the server for Db # 2 at changeset=" + state2.ChangeSet);
            state2.Files = files;
        }

        private void FindCsAndServerPath()
        {
            var name2Param = state.Cli.ExecuteWithDictionaryResult("cm fileinfo \"" + state.DB1State.LocalDbFilePath + $"\" --fields={BGPlasticSCMConstants.RevisionHeadChangeset}");
            BGPlasticSCMException.Throw(!name2Param.ContainsKey(BGPlasticSCMConstants.RevisionHeadChangeset),
                $"It looks like the main database file ({BGPlasticSCMConstants.MainDbFileName}) is not under Plastic SCM");
            var mainDbHeadChangeSet = BGUtil.Get(name2Param, BGPlasticSCMConstants.RevisionHeadChangeset);
            BGPlasticSCMException.Throw(!int.TryParse(mainDbHeadChangeSet, out state2.ChangeSet), $"Unable to parse changeset as int, changeset={mainDbHeadChangeSet}");


            //try db0 path
            var files = GetFiles(state.Cli, state.DB0State.ServerPath, state2.ChangeSet, state.DB0State.Repo, state.DB0State.Server);
            var mainFileFound = BGPlasticSCMStateDbA.FilterDbFiles(files);

            if (mainFileFound) state2.ServerPath = state.DB0State.ServerPath;
            else
            {
                //files can be moved
                var csFiles = state.Cli.ExecuteWithListResult($"cm log cs:{mainDbHeadChangeSet} --csformat=\"{{items}}\" --itemformat=\"{{path}}{{newline}}\"");
                string folder = null;
                foreach (var file in csFiles)
                {
                    if (!file.EndsWith(BGPlasticSCMConstants.MainDbFileName) || file.Length <= BGPlasticSCMConstants.MainDbFileName.Length + 1) continue;
                    folder = file.Substring(0, file.Length - BGPlasticSCMConstants.MainDbFileName.Length).Replace("\\", "/");
                    if (folder.EndsWith("/")) folder = folder.Substring(0, folder.Length - 1);
                    if (!folder.StartsWith("/")) folder = '/' + folder;
                    break;
                }

                if (folder != null)
                {
                    //found new folder
                    state2.ServerPath = folder;
                    var movedFiles = GetFiles(state.Cli, state2.ServerPath, state2.ChangeSet, state.DB0State.Repo, state.DB0State.Server);
                    mainFileFound = BGPlasticSCMStateDbA.FilterDbFiles(movedFiles);
                }
            }

            BGPlasticSCMException.Throw(!mainFileFound, $"Main database file {BGPlasticSCMConstants.MainDbFileName} can not be found on the server for Db # 2 at changeset=" + state2.ChangeSet);
        }

        protected static List<string> GetFiles(BGPlasticSCMCliHelper cli, string serverPath, int changeSet, string repo, string server)
        {
            var files = cli.ExecuteWithListResult("cm ls \"" + serverPath + $"\" --tree={changeSet}@{repo}@{server}" + " --format={name}");
            return files;
        }
    }
}