using System.Reflection;
using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public static class BGLastControlIdProvider
    {
        private static FieldInfo currentIdFieldInfo;
        private static bool loadTried;

        public static bool Supported
        {
            get
            {
                if (currentIdFieldInfo != null) return true;
                if (loadTried) return false;
                loadTried = true;
                currentIdFieldInfo = typeof(EditorGUIUtility).GetField("s_LastControlID", BindingFlags.Static | BindingFlags.NonPublic);
                return currentIdFieldInfo != null;
            }
        }
        public  static int LastControlId => (int)currentIdFieldInfo.GetValue(null);

    }
}