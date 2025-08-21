/*
<copyright file="BGPlasticSCMPageResult.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGPlasticSCMPageResult : BGMerge3PageResult
    {
        public BGPlasticSCMPageResult(BGMerge3Wizard wizard) : base(wizard)
        {
            
        }

        protected override void MyGui()
        {
            base.MyGui();
            /*
            if (BGEditorUtility.Button("Resolve Plastic SCM conflicts"))
            {
                
            }
        */
        }
    }
}