/*
<copyright file="BGPlasticSCMState.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGPlasticSCMState
    {
        public static BGPlasticSCMState I = new BGPlasticSCMState();
        private readonly object monitor = new object();
        private bool running;
        private string error;
        private bool outdated;

        private readonly BGPlasticSCMStateDb0 db0State;
        private readonly BGPlasticSCMStateDb1 db1State;
        private readonly BGPlasticSCMStateDb2 db2State;
        private readonly BGPlasticSCMStateDbA[] states;
        private readonly BGPlasticSCMStateLog log;

        private BGPlasticSCMCliHelper cli;
        private Exception exception;

        public bool Running
        {
            get
            {
                lock (monitor) return running;
            }
        }

        public Exception Exception
        {
            get => exception;
            set => exception = value;
        }

        public string Error => error;

        public BGPlasticSCMStateDb0 DB0State => db0State;

        public BGPlasticSCMStateDb1 DB1State => db1State;

        public BGPlasticSCMStateDb2 DB2State => db2State;

        public BGPlasticSCMStateLog Log => log;

        public BGPlasticSCMCliHelper Cli => cli;

        public bool Outdated
        {
            get => outdated;
            set => outdated = value;
        }

        private BGPlasticSCMState()
        {
            db0State = new BGPlasticSCMStateDb0(this);
            db1State = new BGPlasticSCMStateDb1(this);
            db2State = new BGPlasticSCMStateDb2(this);
            states = new BGPlasticSCMStateDbA[] { db0State, db1State, db2State };

            log = new BGPlasticSCMStateLog();
        }

        public void Update(bool debug)
        {
            lock (monitor)
            {
                if (running) return;
                running = true;
            }


            log.Clear();
            cli = new BGPlasticSCMCliHelper(BGPlasticSCMStateDbA.ProjectRoot, log, debug);

            error = null;
            exception = null;
            foreach (var state in states) state.Reset();

            //can not move it to another thread
            db1State.UpdateOnMainThread();


            var thread = new Thread(UpdateThreaded)
            {
                IsBackground = true
            };
            thread.Start();
        }

        private void Finish(Exception exception = null)
        {
            lock (monitor)
            {
                this.exception = exception;
                this.error = exception == null ? null : exception.Message ?? "Unknown exception";
                log.AddLog(error == null ? "Finished ok!" : "Finished with error :" + error);
                running = false;
                outdated = false;
            }
        }

        private void UpdateThreaded()
        {
            try
            {
                //check command line accessibility
                CheckVersion();

                //check if project is under plastic
                CheckProject();

                //check if local db path is resolved
                BGPlasticSCMException.Throw(db1State.Folder == null || db1State.Files == null || db1State.Files.Count == 0, "Local DB path can not be found");

                //update states
                foreach (var state in states) state.Update();

                Finish();
            }
            catch (Exception e)
            {
                Finish(e);
            }
        }

        private void CheckProject()
        {
            var name2Param = Cli.ExecuteWithDictionaryResult($"cm fileinfo . --fields={BGPlasticSCMConstants.ServerPath}");
            BGPlasticSCMException.Throw(!name2Param.ContainsKey(BGPlasticSCMConstants.ServerPath), "It looks like Plastic SCM is not enabled for your project");
        }


        private void CheckVersion()
        {
            var version = Cli.ExecuteWithStringResult("cm version");
            BGPlasticSCMException.Throw(version == null || version.Length < 7, "It looks like cm command can not be found: " + (version ?? ""));
            var tokens = version.Split('.');
            BGPlasticSCMException.Throw(tokens.Length != 4, "It looks like cm command can not be found: " + version);

            foreach (var token in tokens) BGPlasticSCMException.Throw(!int.TryParse(token, out _), "It looks like cm command can not be found: " + version);
        }
    }
}