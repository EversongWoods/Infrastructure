/*
<copyright file="BGPlasticSCMStateDb2.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGPlasticSCMStateDb2 : BGPlasticSCMStateDbA
    {
        public enum CustomServerAddressEnum : byte
        {
            Branch,
            Changeset,
            Label
        }

        public int ChangeSet;
        public string ServerPath;
        public string Branch;

        public CustomServerAddressEnum CustomServerAddress;
        public string CustomBranch;
        public string CustomChangeSet;
        public string CustomLabel;
        public bool ServerAddressOverride;

        public bool ServerPathOverride;
        public string CustomServerPath;


        public BGPlasticSCMStateDb2(BGPlasticSCMState state) : base(state)
        {
        }

        public string RealServerPath => ServerPathOverride ? CustomServerPath : ServerPath;

        public override void Reset()
        {
            base.Reset();
            ChangeSet = -1;
            ServerPath = null;
            Branch = null;
        }

        public override void Update()
        {
            BGPlasticSCMStateProcessorA processor;
            if (!ServerAddressOverride) processor = new BGPlasticSCMStateProcessorSameBranch(this);
            else
            {
                switch (CustomServerAddress)
                {
                    case CustomServerAddressEnum.Branch:
                        processor = new BGPlasticSCMStateProcessorBranch(this);
                        break;
                    case CustomServerAddressEnum.Changeset:
                        processor = new BGPlasticSCMStateProcessorCs(this);
                        break;
                    case CustomServerAddressEnum.Label:
                        processor = new BGPlasticSCMStateProcessorLabel(this);
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }

            processor.Process();
        }
    }
}