using System;
using UnityEngine;

namespace Origine.BGDatabase
{
    [Serializable]
    public class BGGUICustomization
    {
        public const int DefaultFontSize = 13;
        
        [Header("Window")]
        [Tooltip("Increase/decrease window title height")]
        [Range(-BGRuntimeUtility.MinHeight, 50)]
        public int titleHeightExtra;

        [Tooltip("Increase/decrease window title font size (default=13)")]
        [Range(-DefaultFontSize, 50)]
        public int titleFontSizeExtra;

        
        [Header("Table toolbar")]
        [Tooltip("Increase/decrease table toolbar height")]
        [Range(-BGRuntimeUtility.MinHeight, 50)]
        public int tableToolbarHeightExtra;

        [Tooltip("Increase/decrease table toolbar font size (default=13)")]
        [Range(-DefaultFontSize, 50)]
        public int tableToolbarFontSizeExtra;

        [Header("Table header")]
        [Tooltip("Increase/decrease table header height")]
        [Range(-BGRuntimeUtility.MinHeight, 50)]
        public int tableHeaderHeightExtra;

        [Tooltip("Increase/decrease table header font size (default=13)")]
        [Range(-DefaultFontSize, 50)]
        public int tableHeaderFontSizeExtra;

        [Header("Table row")]
        [Tooltip("Increase/decrease cell height")]
        [Range(-BGRuntimeUtility.MinHeight, 50)]
        public int cellsHeightExtra;

        [Tooltip("Increase/decrease cell font size (default=13)")]
        [Range(-DefaultFontSize, 50)]
        public int cellsFontSizeExtra;

        [Header("Popup window")]
        [Range(-DefaultFontSize, 50)]
        public int popupFontSizeExtra;

        public GUIStyle GetCellStyle(GUIStyle cellStyle)
        {
            if (cellsFontSizeExtra == 0) return cellStyle;
            return new GUIStyle(cellStyle) {fontSize = DefaultFontSize + cellsFontSizeExtra};
        }

        public int WindowTitleHeight => BGRuntimeUtility.MinHeight + titleHeightExtra;
        public int TableHeaderHeight => BGRuntimeUtility.MinHeight + tableHeaderHeightExtra;
        public int ToolbarHeaderHeight => BGRuntimeUtility.MinHeight + tableToolbarHeightExtra;

        public GUIStyle GetPopupStyle(GUIStyle style)
        {
            if (popupFontSizeExtra == 0) return style;
            return new GUIStyle(style) {fontSize = DefaultFontSize + popupFontSizeExtra}; 
                
        }
        public GUIStyle GetToolbarStyle(GUIStyle cellStyle)
        {
            if (tableToolbarFontSizeExtra == 0) return cellStyle;
            return new GUIStyle(cellStyle) {fontSize = DefaultFontSize + tableToolbarFontSizeExtra};
        }

    }
}