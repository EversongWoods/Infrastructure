/*
<copyright file="BGRepoBinary.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Text;

namespace Origine.BGDatabase
{
    /// <summary>
    /// Default binary reader/writer
    /// </summary>
    public partial class BGRepoBinary : BGRepo.RepoReaderI, BGRepo.RepoWriterI
    {
        public const int LastVersion = 8;

        /// <inheritdoc/>
        public BGRepo Read(byte[] dataBytes)
        {
            if (dataBytes == null || dataBytes.Length < 5) return new BGRepo();
            var version = BGFieldInt.ValueFromBytes(new ArraySegment<byte>(dataBytes, 0, BGFieldInt.SizeOfTheValue));

            if (version < 1 || version > LastVersion) return FromJson(dataBytes, version);

            return GetReader(version).Read(dataBytes);
        }

        /// <inheritdoc/>
        public byte[] Write(BGRepo repo)
        {
            var settingsAddon = repo.Addons.Get<BGAddonSettings>();
            if (settingsAddon?.Format == BGAddonSettings.FormatEnum.Json) return ToJson(repo);

            return GetWriter(LastVersion).Write(repo);
        }

        private BGRepo.RepoReaderI GetReader(int version)
        {
            switch (version)
            {
                case 1:
                    return new BGRepoBinaryV1();
                case 2:
                    return new BGRepoBinaryV2();
                case 3:
                    return new BGRepoBinaryV3();
                case 4:
                    return new BGRepoBinaryV4();
                case 5:
                    return new BGRepoBinaryV5();
                case 6:
                    return new BGRepoBinaryV6();
                case 7:
                    return new BGRepoBinaryV7();
                case 8:
                    return new BGRepoBinaryV8();
                default:
                    throw new BGException("Invalid DB version: can not find a reader for database version $", version);
            }
        }

        private BGRepo.RepoWriterI GetWriter(int version) => GetReader(version) as BGRepo.RepoWriterI;

        private static byte[] ToJson(BGRepo repo)
        {
            var result = BGJson.ExportToString(repo,  new BGJson.ExportRequest
            {
                skipData = false,
                removeSensitive = false,
                format = BGJsonFormatEnum.CompactRowBased,
            });
            return Encoding.UTF8.GetBytes(result);
        }

        private static BGRepo FromJson(byte[] data, int version)
        {
            var dataAsString = Encoding.UTF8.GetString(data);
            if (dataAsString[0] != '{')
                throw new Exception($"Can not read database: 1) unsupported version {version} for binary serialization\n" +
                                    "2) illegal json content, the first char is not {");
            if (dataAsString.IndexOf("ProducedBy", 0, 100, StringComparison.Ordinal) == -1) 
                throw new Exception($"Can not read database: content seems to be in json format, but required ProducedBy attribute is not found");
            var repo = new BGJsonCompactReader(dataAsString, new BGJsonCompactRowBased{ThrowIfError = true}, false).Repo;
            return repo;
        }
    }
}