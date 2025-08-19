/*
<copyright file="BGCommandLine.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.IO;

namespace Origine.BGDatabase.Editor
{
    public static class BGCommandLine
    {
        private static readonly List<BGDatabaseCommandI> AvailableCommands = new List<BGDatabaseCommandI>
        {
            new BGDatabaseCommandCreateTable(),
            new BGDatabaseCommandDropTable(),
            new BGDatabaseCommandAlterTable()
        };


        /// <summary>
        /// Execute command on default repo
        /// </summary>
        public static void Run(string commands, Action<string> logger = null)
        {
            Run(BGRepo.I, commands, logger);
        }

        /// <summary>
        /// Execute command on repo
        /// </summary>
        public static void Run(BGRepo repo, string commands, Action<string> logger = null)
        {
            if (commands == null) throw new Exception("Commands are null");
            if (string.IsNullOrEmpty(commands)) throw new Exception("Commands are empty");

            Log(logger, "Trying to read commands...");
            var commandList = ReadCommands(repo, commands);
            if (commandList.Count == 0) throw new Exception("Can not read any command");
            Log(logger, commandList.Count + " commands are successfully read.");
            Execute(commandList);
            Log(logger, commandList.Count + " commands executed successfully.");
        }

        // read commands
        private static List<BGDatabaseCommandI> ReadCommands(BGRepo repo, string commands)
        {
            var commandList = new List<BGDatabaseCommandI>();
            BGDatabaseCommandI command = null;


            using (var reader = new StringReader(commands))
            {
                string commandLine;
                var line = 1;
                while ((commandLine = reader.ReadLine()) != null)
                {
                    if (string.IsNullOrEmpty(commandLine.Trim()))
                    {
                        command = null;
                        continue;
                    }

                    commandLine = commandLine.Trim();

                    if (command == null)
                    {
                        var tokens = commandLine.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                        command = ResolveCommand(line, tokens);
                        command.Init(repo, line, tokens);
                        commandList.Add(command);
                    }
                    else command.AddParameters(line, commandLine);

                    line++;
                }
            }

/*
            var commandsLines = commands.Split(new[] {Environment.NewLine}, StringSplitOptions.None);
            for (var line = 0; line < commandsLines.Length; line++)
            {
                var commandLine = commandsLines[line];
            }
*/

            if (commandList.Count == 0) throw new Exception("No commands found.");

            return commandList;
        }

        // try to find command by tokens 
        private static BGDatabaseCommandI ResolveCommand(int line, string[] tokens)
        {
            foreach (var command in AvailableCommands)
            {
                var identifiers = command.Identifiers;
                if (tokens.Length < identifiers.Length) continue;

                for (var i = 0; i < identifiers.Length; i++)
                {
                    var identifier = identifiers[i];
                    var token = tokens[i];
                    if (!string.Equals(identifier, token, StringComparison.InvariantCultureIgnoreCase)) break;
                    if (i == identifiers.Length - 1) return command.Create();
                }
            }

            throw new BGException("Can not find command, line($): $", line, string.Join(" ", tokens));
        }

        // execute commands
        private static void Execute(List<BGDatabaseCommandI> commands)
        {
            foreach (var command in commands) command.Execute();
        }

        private static void Log(Action<string> logger, string log)
        {
            logger?.Invoke(log);
        }
    }
}