
namespace Origine.LiteDB
{
    public partial class UltraLiteEngine
    {
        /// <summary>
        /// Get/Set User version internal database
        /// </summary>
        public ushort UserVersion
        {
            get
            {

                var header = _pager.GetPage<HeaderPage>(0);

                return header.UserVersion;
            
            }
            set
            {
                Transaction(null, false, (col) =>
                {
                    var header = _pager.GetPage<HeaderPage>(0);

                    header.UserVersion = value;

                    _pager.SetDirty(header);

                    return true;
                });
            }
        }
    }
}