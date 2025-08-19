namespace Origine.LiteDB
{
	/// <summary>
	/// Datafile open options (for FileDiskService)
	/// </summary>
	public class FileOptions
    {
        public bool Journal { get; set; }
        public long InitialSize { get; set; }
        public long LimitSize { get; set; }
        public bool Async { get; set; }
        public bool Flush { get; set; } = false;

        public FileOptions()
        {
            Journal = true;
            InitialSize = 0;
            LimitSize = long.MaxValue;
            Flush = false;
        }
    }


}
