/*
<copyright file="BGBehaviorSetByIndexV1.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGBehaviorSetByIndexV1 : BGBehaviorSetterV1
    {
        protected override BGBehaviorLocatorV1 Locator => new BGBehaviorLocatorV1.LocateByIndex();


        public BGBehaviorSetByIndexV1(BuildContext context) : base(context)
        {
        }
    }
}