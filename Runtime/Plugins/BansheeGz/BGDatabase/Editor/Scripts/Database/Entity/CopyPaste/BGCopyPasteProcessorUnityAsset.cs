using System;

namespace Origine.BGDatabase.Editor
{
    public class BGCopyPasteProcessorUnityAsset : BGCopyPasteProcessorDefault
    {
        public override bool IsSupported(BGField field) => 
            IsSubclassOfGeneric(typeof(BGFieldUnityAssetA<>), field.GetType())
            || field is BGFieldUnityObjectList;
        
        public override void Paste(BGField toField, BGEntity entity)
        {
            if (fromField.GetType() != toField.GetType()) ThrowIncompatible(toField);
            ThrowIfSystem(toField);
            var fromWithLoaderI = (BGAssetLoaderA.WithLoaderI)fromField;
            var toWithLoaderI = (BGAssetLoaderA.WithLoaderI)toField;
            if (fromWithLoaderI.AssetLoader.GetType() != toWithLoaderI.AssetLoader.GetType()) ThrowIncompatible(toField);

            if (fromField is BGFieldUnityObject fromFieldCasted)
            {
                var toFieldCasted = (BGFieldUnityObject)toField;
                CheckAssetType(fromFieldCasted.AssetType, toFieldCasted.AssetType, toFieldCasted.AllowSubclasses, toField);
            }
            else if (fromField is BGFieldUnityObjectList fromFieldCasted2)
            {
                var toFieldCasted = (BGFieldUnityObjectList)toField;
                CheckAssetType(fromFieldCasted2.AssetType, toFieldCasted.AssetType, toFieldCasted.AllowSubclasses, toField);
            }
            PasteInternal(toField, entity);
        }

        private static void CheckAssetType(Type fromType,Type toType, bool toAllowSubclasses, BGField toField)
        {
            if (toType == null) return;
            if (fromType == null) ThrowIncompatible(toField);
            if (fromType == toType) return;
            if (!toAllowSubclasses || !fromType.IsSubclassOf(toType)) ThrowIncompatible(toField);
        }
    }
}