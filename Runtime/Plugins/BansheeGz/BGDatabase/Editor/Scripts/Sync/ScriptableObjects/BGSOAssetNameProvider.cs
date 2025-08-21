namespace Origine.BGDatabase.Editor
{
    /// <summary>
    /// interface to implement for custom asset name provider for scriptable objects
    /// </summary>
    public interface BGSOAssetNameProvider
    {
        /// <summary>
        /// returns the name without extension 
        /// </summary>
        string GetName(BGSOAssetGetNameRequest request);
    }
    public class BGSOAssetGetNameRequest
    {
        public BGEntity Entity;
    }
}