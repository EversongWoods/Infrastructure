using Cysharp.Threading.Tasks;

namespace Origine.ResourceSystem.Storage
{
    public static class StorageExtensions
    {
        public static async UniTask<byte[]> ReadFileOrDefaultAsync(
            this ResourceStorageManager manager,
            string path,
            bool useCache = true)
        {
            var result = await manager.ReadFileAsync(path, useCache);
            return result.Success ? result.Data : null;
        }

        public static async UniTask<bool> WriteFileIfNotExistsAsync(
            this ResourceStorageManager manager,
            string path,
            byte[] data,
            bool updateCache = true)
        {
            if (await manager.FileExistsAsync(path))
                return false;

            var result = await manager.WriteFileAsync(path, data, updateCache);
            return result.Success;
        }
    }
}
