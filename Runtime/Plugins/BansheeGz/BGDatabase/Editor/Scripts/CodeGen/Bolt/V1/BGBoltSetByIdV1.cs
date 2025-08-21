/*
<copyright file="BGBoltSetByIdV1.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGBoltSetByIdV1 : BGBoltSetterV1
    {
        protected override BGBoltLocatorV1 Locator => new BGBoltLocatorV1.LocateById();


        public BGBoltSetByIdV1(BuildContext context) : base(context, "SetById")
        {
        }
    }
}