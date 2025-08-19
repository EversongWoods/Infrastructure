/*
<copyright file="BGAddonManagerPartition.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System.IO;

namespace Origine.BGDatabase.Editor
{
    public class BGAddonManagerPartition : BGAddonManagerA
    {
        public override BGView GetView()
        {
            return new BGPanePartition();
        }

        public static void SaveRepo(BGAddonPartition addonPartitioning, string basicPath, BGRepoSavingContext context)
        {
            var model = addonPartitioning.Save(basicPath);

            model.ForEach((path, bytes) =>
            {
                var pathWithExt = Path.ChangeExtension(path, "bytes");
                context.Add(new BGRepoSavingContext.SavingResource(pathWithExt, bytes));
                // File.WriteAllBytes(path, bytes);
                // AssetDatabase.ImportAsset(path);
            });
            // if (BGRepo.DefaultRepoCustomLoaderModel != null) BGRepo.DefaultRepoCustomLoaderModel.MainDatabaseResource.Content = result;
        }
    }
}