using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public interface BGFieldManagerUnityAssetI
    {
        Object LoadAsset(BGField field, BGAssetLoaderManagerA loaderManager, BGAssetLoaderA loader, string path);
    }
}