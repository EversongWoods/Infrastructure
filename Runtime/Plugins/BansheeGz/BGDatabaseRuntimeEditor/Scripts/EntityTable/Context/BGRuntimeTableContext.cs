using UnityEngine;

namespace Origine.BGDatabase
{
    public class BGRuntimeTableContext
    {
        public BGRuntimeEntitiesTableContext context;
        
        public GUIStyle DefaultPopupControlStyle => context.guiCustomization.GetPopupStyle(BGRuntimeStyle.Editor_textField);
        public GUIStyle DefaultPopupLabelStyle => context.guiCustomization.GetPopupStyle(BGRuntimeStyle.Editor_label);
        public GUIStyle DefaultPopupButtonStyle => context.guiCustomization.GetPopupStyle(BGRuntimeStyle.Button);

        public GUIStyle GetPopupStyle(GUIStyle style) => context.guiCustomization.GetPopupStyle(style);

    }
}