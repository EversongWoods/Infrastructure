/*
<copyright file="BGDBTextTagProcessor.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    /// <summary>
    /// abstract class for processing template special tags 
    /// </summary>
    public abstract class BGDBTextTagProcessor
    {
        public abstract string Tag { get; }

        public abstract void Process(BGDBTextProcessorContext context, string parameter);
    }
}