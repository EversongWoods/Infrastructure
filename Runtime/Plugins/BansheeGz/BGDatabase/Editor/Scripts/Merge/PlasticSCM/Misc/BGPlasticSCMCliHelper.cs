/*
<copyright file="BGPlasticSCMCliHelper.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGPlasticSCMCliHelper
    {
        public  static string SeparatorSymbol = ":!/!:";

        private readonly string workingFolder;
        private readonly BGPlasticSCMStateLog log;

        public BGPlasticSCMStateLog Log => log;

        public BGPlasticSCMCliHelper(string workingFolder, BGPlasticSCMStateLog log, bool debug = false)
        {
            this.workingFolder = workingFolder;
            this.log = log ?? new BGPlasticSCMStateLog();
            CmdRunner.InitConsole(debug ? new DebugAdapter() : null);
        }

        public string ExecuteWithStringResult(string command)
        {
            log.AddLog("<b>" + command + "</b>");
            var result = CmdRunner.ExecuteCommandWithStringResult(command, workingFolder);
            if (!string.IsNullOrEmpty(result))
            {
                if (result.EndsWith("\n")) result = result.Substring(0, result.Length - 1);
                log.AddLog(result + Environment.NewLine);
            }

            return result;
        }

        public List<string> ExecuteWithTokensResult(string command, int minTokens = 0)
        {
            var result = ExecuteWithStringResult(command);
            var list = new List<string>();
            var tokens = result.Split(new string[]{SeparatorSymbol}, StringSplitOptions.None);
            BGEditorUtility.Throw(minTokens > 0 && tokens.Length < minTokens, $"Invalid [{command}] command result " + result);
            foreach (var token in tokens) list.Add(token);
            return list;
        }

        public List<string> ExecuteWithListResult(string command)
        {
            var list = new List<string>();
            Execute(command,line => list.Add(line));
            return list;
        }

        public Dictionary<string, string> ExecuteWithDictionaryResult(string command)
        {
            var dict = new Dictionary<string, string>();
            Execute(command, line =>
            {
                var separator = line.IndexOf(": ", StringComparison.Ordinal);
                if (separator < 1 || separator == line.Length - 2) return;
                var key = line.Substring(0, separator);
                var value = line.Substring(separator + 2, line.Length - separator - 2);
                dict[key] = value;
            });
            return dict;
        }

        private void Execute(string command, Action<string> action)
        {
            var result = ExecuteWithStringResult(command);
            if (string.IsNullOrEmpty(result)) return;
            var reader = new StringReader(result);
            string line;
            while ((line = reader.ReadLine()) != null) action(line);
        }

        private class DebugAdapter : IConsoleWriter
        {
            public void WriteLine(string s) => Debug.Log(s);
        }
    }
}