/*
<copyright file="BGBoltSetByNameV1.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGBoltSetByNameV1 : BGBoltSetterV1
    {
        protected override BGBoltLocatorV1 Locator => new BGBoltLocatorV1.LocateByName();


        public BGBoltSetByNameV1(BuildContext context) : base(context, "SetByName")
        {
        }
    }
}