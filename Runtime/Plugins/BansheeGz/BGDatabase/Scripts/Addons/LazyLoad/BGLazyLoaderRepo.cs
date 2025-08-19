/*
<copyright file="BGLazyLoaderRepo.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase
{
    /// <summary>
    /// Lazy loader for entire database
    /// </summary>
    public partial class BGLazyLoaderRepo : BGLazyLoaderRepoI
    {
        private readonly Action readAction;

        public BGLazyLoaderRepo(Action readAction)
        {
            this.readAction = readAction;
        }

        /// <inheritdoc />
        public void Load()
        {
            readAction();
        }
    }
}