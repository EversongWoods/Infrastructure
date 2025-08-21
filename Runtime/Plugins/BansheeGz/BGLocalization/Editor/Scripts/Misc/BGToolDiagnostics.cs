/*
<copyright file="BGToolDiagnostics.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGToolDiagnostics //: BGEntityTool
    {
        /*private bool verboseLog;
        private string log;

        public override string Title
        {
            get { return "Localization addon diagnostics"; }
        }

        public override string Description
        {
            get { return "This utility scans database and fixes all the issues which can be auto-fixed"; }
        }

        protected override Vector2 Size
        {
            get { return new Vector2(400, 300); }
        }

        protected override bool RequireWindow
        {
            get { return true; }
        }

        public override void Ui()
        {
            BGEditorUtility.Toggle("Verbose log", verboseLog, b => verboseLog = b);
            BGEditorUtility.Label("Last run log:");
            EditorGUILayout.TextArea(log, BGStyle.Editor_textArea, GUILayout.Height(140));
        }

        public override void DoIt()
        {
            BGEditorUtility.ExitIf(BGRepoWindow.Active && BGRepoWindow.Instance.RepoChanged, "Please save database before running this tool");
            BGEditorUtility.ExitIf(!BGRepo.I.Addons.Has<BGAddonLocalization>(), "Localization addon is not active");

            //parse structure
            BGEditorUtility.CatchException(() =>
            {
                var summaryBuilder = new StringBuilder();
                var detailsBuilder = verboseLog ? new StringBuilder() : null;


                var metaId2Localization = new Dictionary<BGId, BGMetaLocalization>();
                var localizationMetaId2FieldList = new Dictionary<BGId, List<BGField>>();
                BGRepo.I.ForEachMeta(meta =>
                {
                    if (meta is BGMetaLocalization) metaId2Localization.Add(meta.Id, (BGMetaLocalization) meta);
                    else
                    {
                        if (meta is BGMetaLocalizationSingleValue) return;

                        meta.ForEachField(field =>
                        {
                            if (!(field is BGFieldLocalizedI)) return;

                            var localizedField = field as BGFieldLocalizedI;
                            var toMetaId = localizedField.ToId;

                            List<BGField> list;
                            if (!localizationMetaId2FieldList.TryGetValue(toMetaId, out list))
                            {
                                list = new List<BGField>();
                                localizationMetaId2FieldList.Add(toMetaId, list);
                            }

                            list.Add(field);
                        });
                    }
                });

                //load all locales
                if (metaId2Localization.Count > 0)
                {
                    //ensure all locales are loaded
                    foreach (var pair in metaId2Localization)
                    {
                        var meta = pair.Value;
                        meta.ForEachField(field =>
                        {
                            var locField = (BGFieldLocaleI) field;
                            //this call ensures locale is loaded
                            var delegateField = locField.FieldDelegate;
                        }, locField => locField is BGFieldLocaleI);
                        break;
                    }


                    var hasProblems = false;
                    BGRepo.I.Transaction(() =>
                    {
                        //parse data
                        foreach (var pair in localizationMetaId2FieldList)
                        {
                            var metaId = pair.Key;
                            var fieldsList = pair.Value;

                            BGMetaLocalization meta;
                            if (!metaId2Localization.TryGetValue(metaId, out meta))
                            {
                                Add(summaryBuilder, "Error: can not find meta with id $", metaId);
                                continue;
                            }

                            var entityIds = new HashSet<BGId>();
                            meta.ForEachEntity(entity => entityIds.Add(entity.Id));
                            var numberOfDuplicates = 0;
                            var numberOfMissing = 0;

                            var entityId2Entity = new Dictionary<BGId, BGEntity>();

                            foreach (var field in fieldsList)
                            {
                                var storageI = (BGStorageI<BGId>) field;
                                field.Meta.ForEachEntity(entity =>
                                {
                                    var entityId = storageI.GetStoredValue(entity.Index);

                                    if (!entityIds.Remove(entityId))
                                    {
                                        var newEntity = meta.NewEntity();
                                        newEntity.Name = field.Meta.Name + "." + entity.Name + "." + field.Name;
                                        storageI.SetStoredValue(entity.Index, newEntity.Id);

                                        BGEntity duplicate;
                                        if (entityId2Entity.TryGetValue(entityId, out duplicate))
                                        {
                                            //duplicate
                                            meta.ForEachField(locField =>
                                            {
                                                locField.CopyValue(locField, duplicate.Id, duplicate.Index, newEntity.Id);
                                            }, locField => locField is BGFieldLocaleI);

                                            numberOfDuplicates++;
                                            Add(detailsBuilder, "Duplicate reference for entity " + entity.FullName + "." + field.Name + " to " + meta.Name + " meta resolved");
                                        }
                                        else
                                        {
                                            //missing entity
                                            numberOfMissing++;
                                            Add(detailsBuilder, "Missing reference for entity " + entity.FullName + "." + field.Name + " to " + meta.Name + " meta resolved");
                                        }
                                    }
                                    else entityId2Entity[entityId] = meta[entityId];
                                });
                            }

                            var hasMissing = numberOfMissing > 0;
                            if (hasMissing)
                            {
                                Add(summaryBuilder, "$ missing rows were found for meta $. Fixed", numberOfMissing, meta.Name);
                            }

                            var hasDuplicates = numberOfDuplicates > 0;
                            if (hasDuplicates)
                            {
                                Add(summaryBuilder, "$ duplicates were found for meta $. Fixed", numberOfDuplicates, meta.Name);
                            }

                            var orphanedCount = entityIds.Count;
                            var hasOrphaned = orphanedCount > 0;
                            if (hasOrphaned)
                            {
                                foreach (var notUsedId in entityIds)
                                {
                                    var entity = meta[notUsedId];
                                    Add(detailsBuilder, "Orphaned row $ were deleted", entity.FullName);
                                    entity.Delete();
                                }

                                Add(summaryBuilder, "$ orphaned rows were found for meta $. Deleted", orphanedCount, meta.Name);
                            }

                            hasProblems = hasProblems || hasMissing || hasDuplicates || hasOrphaned;
                        }
                    });

                    if (hasProblems)
                    {
                        var localizationAddon = BGRepo.I.Addons.Get<BGAddonLocalization>();
                        localizationAddon.ForEachLoadedLocale((locale, repo) =>
                        {
                            localizationAddon.SyncEntities(locale, repo);
                        });
                        log = "SUMMARY:\n" + summaryBuilder;
                        if (detailsBuilder != null) log += "\nDETAILS:\n" + detailsBuilder;
                    }
                    else log = "No issues found.";
                }
                else log = "No BGMetaLocalization metas found.";
            });
        }

        private static void Add(StringBuilder builder, string message, params object[] args)
        {
            if (builder == null) return;
            builder.AppendLine(BGUtil.Format(message, args));
        }*/
    }
}