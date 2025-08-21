using NPOI.SS.UserModel;

namespace Origine.BGDatabase.Editor
{
    public interface BGExcelRowFilter
    {
        bool ShouldTheRowBeExcluded(BGExcelRowFilterRequest context);
    }

    public class BGExcelRowFilterRequest
    {
        private static readonly BGExcelRowFilterRequest Instance = new BGExcelRowFilterRequest();
        public string SheetName;
        public BGMetaEntity Meta;
        public IRow Row;

        public static BGExcelRowFilterRequest GetInstance(string sheetName, BGMetaEntity meta, IRow row)
        {
            Instance.SheetName = sheetName;
            Instance.Meta = meta;
            Instance.Row = row;
            return Instance;
        }
        private BGExcelRowFilterRequest()
        {
        }
    }
}