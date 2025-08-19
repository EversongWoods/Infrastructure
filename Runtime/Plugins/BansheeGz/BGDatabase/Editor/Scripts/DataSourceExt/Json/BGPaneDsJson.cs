/*
<copyright file="BGPaneDsJson.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System.IO;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    [DS(DataSourceType = typeof(BGDsJson))]
    public partial class BGPaneDsJson : BGPaneDsFileBased
    {
        public override string FileDialogTitle => "Choose Json file";

        public override string FileExtension => "json";

        public override string DefaultExtension => FileExtension;


        protected override void AdditionalGui()
        {
            BGEditorUtility.Horizontal(() =>
            {
                BGEditorUtility.Label("Export/import database structure without data:");
                if (BGEditorUtility.Button("Export"))
                {
                    BGEditorUtility.ExitIf(!string.IsNullOrEmpty(DataSource.Error), DataSource.Error);
                    BGEditorUtility.CatchException(() =>
                    {
                        BGJson.Export(BGRepo.I, DataSource.RealPath, true);
                        BGEditorUtility.ExitOk("Exported ok.");
                    });
                }

                if (BGEditorUtility.Button("Import"))
                {
                    BGEditorUtility.ExitIf(!string.IsNullOrEmpty(DataSource.Error), DataSource.Error);
                    BGEditorUtility.ExitIf(!File.Exists(DataSource.RealPath), "File does not exist!");
                    BGEditorUtility.Confirm("WARNING!! Current database data will be lost! Are you sure?", () =>
                    {
                        BGEditorUtility.CatchException(() =>
                        {
                            BGJson.Import(new BGLogger(), BGRepo.I, DataSource.RealPath, true);
                            BGEditorUtility.ExitOk("Imported ok.");
                        });
                    });
                }

                GUILayout.FlexibleSpace();
            });
        }
    }
}