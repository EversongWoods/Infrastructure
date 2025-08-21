/*
<copyright file="BGMergerEntity.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase
{
    /// <summary>
    /// Merger for merging entities
    /// </summary>
    public partial class BGMergerEntity : BGMergerA
    {
        private readonly BGMergeSettingsEntity settings;

        private readonly List<BGEntity> Missing = new List<BGEntity>();
        private readonly List<BGEntity> Orphaned = new List<BGEntity>();
        private readonly Dictionary<BGEntity, BGEntity> Other2Mine = new Dictionary<BGEntity, BGEntity>();
        private readonly BGIdDictionary<BGEntity> Id2EntityMine = new BGIdDictionary<BGEntity>();
        private readonly BGIdDictionary<BGEntity> Id2EntityOther = new BGIdDictionary<BGEntity>();

        public BGMergerEntity(BGLogger logger, BGRepo @from, BGRepo to, BGMergeSettingsEntity settings) : base(logger, from, to) => this.settings = settings;

        /// <summary>
        /// merge 'from' repo as source and 'to' repo as destination 
        /// </summary>
        public MergeResult Merge()
        {
            MergeResult result = null;
            Section("Merging Entities", () =>
            {
                To.Events.Batch(() =>
                {
                    var mode = settings?.Mode ?? BGMergeModeEnum.Transfer;
                    switch (mode)
                    {
                        case BGMergeModeEnum.Transfer:
                            result = Transfer();
                            break;
                        case BGMergeModeEnum.Merge:
                            result = Combine();
                            break;
                        default:
                            throw new ArgumentOutOfRangeException();
                    }
                });
            });
            return result;
        }

        //=================================================================================================================
        //                      Transfer
        //=================================================================================================================
        //this operation does not merge but simply transfer all data 
        private MergeResultTransfer Transfer()
        {
            To.Clear();
            To.BinaryFormatVersion = From.BinaryFormatVersion;

            //switch every meta to new repo
            From.ForEachMeta(meta => meta.SwitchTo(To));

            //switch every meta to new repo
            From.ForEachView(view => view.SwitchTo(To));

            From.Clear();
            AppendLine("$ meta transferred.", To.CountMeta);
            return new MergeResultTransfer { MetaCount = To.CountMeta };
        }

        //=================================================================================================================
        //                      Merge
        //=================================================================================================================
        //this operation merges 2 repos
        private MergeResultCombine Combine()
        {
            var eventsOn = To.Events.On;
            var atomicEvents = To.Events.UseAtomicEventsInBatchMode;

            ClearTempLists();
            var result = new MergeResultCombine();

            var controller = BGMergerEntityController.Create(settings, logger);
            //used by QA
            if (controller != null) result.Controller = controller.Controller;

            if (controller?.OnBeforeMerge(From, To) == true) return result;

            From.ForEachMeta(metaFrom =>
            {
                SubSection(() =>
                {
                    var metaId = metaFrom.Id;

                    if (!settings.IsMetaIncluded(metaId))
                    {
                        AppendLine("Meta is not included in settings. Skipping..");
                        return;
                    }

                    var metaTo = To.GetMeta(metaId);
                    if (metaTo == null)
                    {
                        AppendLine("Meta is not found in destination Repo. Skipping..");
                        return;
                    }

                    //get settings
                    var isAddingMissing = settings.IsAddingMissing(metaId);
                    var isRemovingOrphaned = settings.IsRemovingOrphaned(metaId);
                    var isUpdatingMatching = settings.IsUpdatingMatching(metaId);

                    //===============================  prepare data
                    // ClearTempLists();

                    //hash every entity by it's id
                    metaTo.ForEachEntity(myObject => Id2EntityMine[myObject.Id] = myObject);
                    metaFrom.ForEachEntity(otherObject => Id2EntityOther[otherObject.Id] = otherObject);

                    //======= sort it out
                    foreach (var pair in Id2EntityMine)
                    {
                        if (Id2EntityOther.TryGetValue(pair.Key, out var otherEntity)) Other2Mine[otherEntity] = pair.Value;
                        else Orphaned.Add(pair.Value);
                    }

                    foreach (var pair in Id2EntityOther)
                        if (!Id2EntityMine.ContainsKey(pair.Key))
                            Missing.Add(pair.Value);


                    //==================================== take actions
                    if (isAddingMissing)
                    {
                        Predicate<BGField> fieldsFilter = null;
                        if (settings.AddMissingFieldFilter != null) fieldsFilter = fieldTo => settings.AddMissingFieldFilter(fieldTo);
                        var fields = new BGMergerEntityCopyHandlerMissing(metaFrom, metaTo, fieldsFilter, controller);

                        var addedCount = 0;
                        foreach (var e in Missing)
                        {
                            var fromEntity = e;
                            if (controller?.OnBeforeAdd(fromEntity) == true) continue;
                            
                            if (addedCount == 0 && eventsOn && !atomicEvents) To.Events.EnsureBatch().AddMetaWithAddedEntities(metaTo.Id);
                            addedCount++;
                            // var toEntity = metaTo.NewEntity(fromEntity.Id);
                            // fields.CopyValues(fromEntity, toEntity)
                            metaTo.NewEntity(new BGMetaEntity.NewEntityContext(fromEntity.Id, toEntity => fields.CopyValues(fromEntity, toEntity)));
                        }

                        result.AddedCount += addedCount;
                        result.AddedSkippedCount += Missing.Count - addedCount;
                        AppendLine("$ missing entities added. $ skipped. ", addedCount, Missing.Count - addedCount);
                    }
                    else AppendLine("$ missing entities found. No action was taken", Missing.Count);

                    if (isRemovingOrphaned)
                    {
                        var removedCount = 0;
                        foreach (var entity in Orphaned)
                        {
                            if (controller?.OnBeforeDelete(entity) == true) continue;

                            if(removedCount==0 && eventsOn && !atomicEvents) To.Events.EnsureBatch().AddMetaWithDeletedEntities(metaTo.Id);
                            removedCount++;
                            entity.Delete();
                        }

                        result.RemovedCount += removedCount;
                        result.RemovedSkippedCount += Orphaned.Count - removedCount;
                        AppendLine("$ orphaned entities removed. $ skipped.", removedCount, Orphaned.Count - removedCount);
                    }
                    else AppendLine("$ orphaned entities found. No action was taken", Orphaned.Count);

                    if (isUpdatingMatching)
                    {
                        var fields = new BGMergerEntityCopyHandlerMatching(metaFrom, metaTo, fieldFrom => settings.IsFieldIncluded(fieldFrom), controller, atomicEvents && eventsOn);

                        var updatedCount = 0;
                        var updatedFieldsCount = 0;
                        var fieldUpdateCancelled = 0;
                        foreach (var pair in Other2Mine)
                        {
                            var fromEntity = pair.Key;
                            var toEntity = pair.Value;

                            if (controller?.OnBeforeUpdate(fromEntity, toEntity) == true) continue;

                            if(updatedCount==0  && eventsOn && !atomicEvents) To.Events.EnsureBatch().AddMetaWithUpdatedEntities(metaTo.Id);
                            updatedCount++;
                            var tuple = fields.CopyValues(fromEntity, toEntity);
                            updatedFieldsCount += tuple.Item1;
                            fieldUpdateCancelled += tuple.Item2;
                        }

                        result.UpdatedCount += updatedCount;
                        result.UpdatedSkippedCount += Other2Mine.Count - updatedCount;
                        result.UpdatedFieldsCount += updatedFieldsCount;
                        result.UpdatedFieldsSkippedCount += fieldUpdateCancelled;

                        AppendLine("$ matching entities updated. $ skipped. $ field update operations was cancelled.", updatedCount,
                            Other2Mine.Count - updatedCount, fieldUpdateCancelled);
                    }
                    else AppendLine("$ matching entities found. No action was taken", Other2Mine.Count);

                    ClearTempLists();
                }, "Processing $ meta.", metaFrom.Name);
            });

            controller?.OnAfterMerge(From, To);

            AppendLine("$ metas processed.", From.CountMeta);
            return result;
        }

        //=================================================================================================================
        //                      Helper methods
        //=================================================================================================================

        private void ClearTempLists()
        {
            Missing.Clear();
            Orphaned.Clear();
            Other2Mine.Clear();
            Id2EntityMine.Clear();
            Id2EntityOther.Clear();
        }
        //=================================================================================================================
        //                      Nested classes
        //=================================================================================================================

        /// <summary>
        /// abstract data container for merge statistics 
        /// </summary>
        public abstract class MergeResult
        {
        }

        /// <summary>
        /// data container for merge statistics with mode=Transfer 
        /// </summary>
        public class MergeResultTransfer : MergeResult
        {
            public int MetaCount;
        }

        /// <summary>
        /// data container for merge statistics with mode=Merge
        /// </summary>
        public class MergeResultCombine : MergeResult
        {
            public int AddedCount;
            public int AddedSkippedCount;
            public int RemovedCount;
            public int RemovedSkippedCount;
            public int UpdatedCount;
            public int UpdatedSkippedCount;
            public int UpdatedFieldsCount;

            public int UpdatedFieldsSkippedCount;

            //used by QA classes
            public object Controller;
        }

        /// <summary>
        /// result of parsing some data
        /// </summary>
        public interface ParseResultI
        {
            bool HasEntitySheet(BGId metaId);
            bool HasFieldInEntitySheet(BGId metaId, BGId fieldId);
        }
    }
}