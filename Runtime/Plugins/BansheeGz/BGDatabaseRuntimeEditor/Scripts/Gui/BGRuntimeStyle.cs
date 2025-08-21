/*
<copyright file="BGRuntimeStyle.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase
{
    public class BGRuntimeStyle
    {
        public static GUIStyle Get(ref GUIStyle style, Func<GUIStyle> getter, bool noTexture = false)
        {
            if (style == null || (!noTexture && style.normal.background == null)) style = getter();
            return style;
        }

        
        private static GUIStyle windowTitle;

        public static GUIStyle WindowTitle
        {
            get
            {
                return Get(ref windowTitle, () => new GUIStyle
                {
                    padding = new RectOffset(4, 4, 4, 4),
                    border = new RectOffset(4, 4, 4, 4),
                    fontStyle = FontStyle.Bold,
                    normal =
                    {
                        background = BGBinaryRuntimeResources.BGWindowHeader.Texture,
                        textColor = new Color32(255, 255, 255, 255)
                    },
                });
            }
        }
        private static GUIStyle tableName;

        public static GUIStyle TableName
        {
            get
            {
                return Get(ref tableName, () => new GUIStyle
                {
                    padding = new RectOffset(14, 20, 2, 2),
                    border = new RectOffset(8, 8, 8, 8),
                    // fixedWidth = 200,
                    fixedHeight = 18,
                    fontStyle = FontStyle.Bold,
                    normal =
                    {
                        background = BGBinaryRuntimeResources.BGTableName.Texture,
                        textColor = new Color32(102, 144, 165, 255)
                    },
                });
            }
        }
        private static GUIStyle box;
        public static GUIStyle Box
        {
            get
            {
                return Get(ref box, () => new GUIStyle
                {
                    border = new RectOffset(8, 8, 8, 8),
                    normal =
                    {
                        background = BGBinaryRuntimeResources.BGBox.Texture,
                    },
                });
            }
        }
        private static GUIStyle button;

        public static GUIStyle Button
        {
            get
            {
                return Get(ref button, () => new GUIStyle
                {
                    border = new RectOffset(4, 4, 4, 4),
                    padding = new RectOffset(2, 2, 2, 2),
                    margin = new RectOffset(1, 1, 1, 1),

                    alignment = TextAnchor.MiddleCenter,
                    clipping = TextClipping.Clip,
                    normal =
                    {
                        background = BGBinaryRuntimeResources.BGButton.Texture,
                        textColor = new Color32(37, 54, 60, 255),
                    },
                    active =
                    {
                        background = BGBinaryRuntimeResources.BGButtonPressed.Texture,
                        textColor = new Color32(37, 54, 60, 255),
                    },
                });
            }
        }
        
        private static GUIStyle editor_label;

        public static GUIStyle Editor_label
        {
            get
            {
                return Get(ref editor_label, () => new GUIStyle
                {
                    border = new RectOffset(0, 0, 0, 0),
                    padding = new RectOffset(2, 2, 1, 2),
                    margin = new RectOffset(4, 4, 2, 2),
                    overflow = new RectOffset(0, 0, 0, 0),
                    font = new GUIStyle("label").font,
                    clipping = TextClipping.Clip,
                    richText = false,
                    normal = 
                    {
                        textColor = Color.white,
                    },
                });
            }
        }

        private static GUIStyle cellHeader;

        public static GUIStyle CellHeader
        {
            get
            {
                return Get(ref cellHeader, () => new GUIStyle
                {
                    fontSize = 12,
                    padding = new RectOffset(4, 4, 4, 4),
                    border = new RectOffset(8, 8, 8, 8),
                    alignment = TextAnchor.MiddleCenter,
                    clipping = TextClipping.Clip,
                    normal =
                    {
                        textColor = Color.white,
                        background = BGBinaryRuntimeResources.BGHeader.Texture
                    }
                });
            }
        }

        private static GUIStyle cellHeaderLTB;
        public static GUIStyle CellHeaderLTB
        {
            get
            {
                return Get(ref cellHeaderLTB, () => new GUIStyle
                {
                    fontSize = 12,
                    padding = new RectOffset(4, 4, 4, 4),
                    border = new RectOffset(8, 8, 8, 8),
                    alignment = TextAnchor.MiddleCenter,
                    clipping = TextClipping.Clip,
                    normal =
                    {
                        textColor = Color.white,
                        background = BGBinaryRuntimeResources.BGHeaderLTB.Texture
                    }
                });
            }
        }
        
        private static GUIStyle cell;
        public static GUIStyle Cell
        {
            get
            {
                return Get(ref cell, () => new GUIStyle
                {
                    padding = new RectOffset(4, 4, 4, 4),
                    border = new RectOffset(8, 8, 8, 8),
                    clipping = TextClipping.Clip,
                    richText = false,
                    normal =
                    {
                        background = BGBinaryRuntimeResources.BGCell.Texture
                    },
                    active =
                    {
                        background = BGBinaryRuntimeResources.BGCellActive.Texture
                    },
                    focused =
                    {
                        background = BGBinaryRuntimeResources.BGCellActive.Texture
                    }
                });
            }
        }
        private static GUIStyle cellLB;

        public static GUIStyle CellLB
        {
            get
            {
                return Get(ref cellLB, () => new GUIStyle
                {
                    padding = new RectOffset(4, 4, 4, 4),
                    border = new RectOffset(8, 8, 8, 8),
                    clipping = TextClipping.Clip,
                    richText = false,
                    normal =
                    {
                        background = BGBinaryRuntimeResources.BGCellLB.Texture
                    },
                    active =
                    {
                        background = BGBinaryRuntimeResources.BGCellActive.Texture
                    },
                    focused =
                    {
                        background = BGBinaryRuntimeResources.BGCellActive.Texture
                    }
                });
            }
        }
        
        private static GUIStyle editor_textField;

        public static GUIStyle Editor_textField
        {
            get
            {
                return Get(ref editor_textField, () => new GUIStyle
                {
                    border = new RectOffset(3, 3, 3, 3),
                    padding = new RectOffset(3, 3, 1, 2),
                    margin = new RectOffset(4, 4, 2, 2),
                    overflow = new RectOffset(0, 0, 0, 0),
                    clipping = TextClipping.Clip,
                    imagePosition = ImagePosition.TextOnly,
                    richText = false,
                    active =
                    {
                        textColor = new Color(0f, 0f, 0f, 1f),
                    },
                    focused =
                    {
                        textColor = new Color(0f, 0f, 0f, 1f),
                        background = BGBinaryRuntimeResources.EditorTextFieldFocused.Texture,
                    },
                    hover =
                    {
                        textColor = new Color(0f, 0f, 0f, 1f),
                    },
                    normal =
                    {
                        textColor = new Color(0f, 0f, 0f, 1f),
                        background = BGBinaryRuntimeResources.EditorTextFieldNormal.Texture,
                    },
                    onActive =
                    {
                        textColor = new Color(0f, 0f, 0f, 1f),
                    },
                    onFocused =
                    {
                        textColor = new Color(0f, 0f, 0f, 1f),
                    },
                    onHover =
                    {
                        textColor = new Color(0f, 0f, 0f, 1f),
                    },
                    onNormal =
                    {
                        textColor = new Color(0f, 0f, 0f, 1f),
                    },
                });
            }
        }

        private static GUIStyle cellHeaderDesc;
        public static GUIStyle CellHeaderDesc
        {
            get
            {
                return Get(ref cellHeaderDesc, () => new GUIStyle
                {
                    fontSize = 11,
                    padding = new RectOffset(4, 4, 4, 4),
                    border = new RectOffset(8, 16, 8, 8),
                    alignment = TextAnchor.MiddleCenter,
                    normal =
                    {
                        textColor = Color.white,
                        background = BGBinaryRuntimeResources.BGHeaderDesc.Texture
                    }
                });
            }
        }
        private static GUIStyle cellHeaderAsc;

        public static GUIStyle CellHeaderAsc
        {
            get
            {
                return Get(ref cellHeaderAsc, () => new GUIStyle
                {
                    fontSize = 11,
                    padding = new RectOffset(4, 4, 4, 4),
                    border = new RectOffset(8, 16, 8, 8),
                    alignment = TextAnchor.MiddleCenter,
                    normal =
                    {
                        textColor = Color.white,
                        background = BGBinaryRuntimeResources.BGHeaderAsc.Texture
                    }
                });
            }
        }
        private static GUIStyle cellButton;
        public static GUIStyle CellButton
        {
            get
            {
                return Get(ref cellButton, () => new GUIStyle
                {
                    padding = new RectOffset(8, 4, 4, 4),
                    border = new RectOffset(8, 8, 8, 8),
                    clipping = TextClipping.Clip,
                    wordWrap = true,
                    normal =
                    {
                        background = BGBinaryRuntimeResources.BGCellButton.Texture,
                        textColor = new Color32(4, 86, 107, 255)
                    },
                    active =
                    {
                        background = BGBinaryRuntimeResources.BGCellButtonPressed.Texture,
                        textColor = new Color32(117, 189, 206, 255)
                    },
                });
            }
        }

        private static GUIStyle cellButtonLB;

        public static GUIStyle CellButtonLB
        {
            get
            {
                return Get(ref cellButtonLB, () => new GUIStyle
                {
                    padding = new RectOffset(8, 4, 4, 4),
                    border = new RectOffset(8, 8, 8, 8),
                    clipping = TextClipping.Clip,
                    wordWrap = true,
                    normal =
                    {
                        background = BGBinaryRuntimeResources.BGCellButtonLB.Texture,
                        textColor = new Color32(4, 86, 107, 255)
                    },
                    active =
                    {
                        background = BGBinaryRuntimeResources.BGCellButtonPressedLB.Texture,
                        textColor = new Color32(117, 189, 206, 255)
                    },
                });
            }
        }
        private static GUIStyle cellToggle;

        public static GUIStyle CellToggle
        {
            get
            {
                return Get(ref cellToggle, () => new GUIStyle
                {
                    padding = new RectOffset(0, 22, 0, 0),
                    border = new RectOffset(4, 22, 19, 2),
                    alignment = TextAnchor.MiddleRight,
                    normal =
                    {
                        background = BGBinaryRuntimeResources.BGCellToggle.Texture
                    },
                    onNormal =
                    {
                        background = BGBinaryRuntimeResources.BGCellToggleOn.Texture
                    },
                });
            }
        }
        
        private static GUIStyle cellToggleLB;

        public static GUIStyle CellToggleLB
        {
            get
            {
                return Get(ref cellToggleLB, () => new GUIStyle
                {
                    padding = new RectOffset(0, 22, 0, 0),
                    border = new RectOffset(4, 22, 19, 2),
                    alignment = TextAnchor.MiddleRight,
                    normal =
                    {
                        background = BGBinaryRuntimeResources.BGCellToggleLB.Texture
                    },
                    onNormal =
                    {
                        background = BGBinaryRuntimeResources.BGCellToggleOnLB.Texture
                    },
                });
            }
        }

        private static GUIStyle buttonBackground;

        public static GUIStyle ButtonBackground
        {
            get
            {
                return Get(ref buttonBackground, () => new GUIStyle
                {
                    border = new RectOffset(8, 8, 8, 8),
                    padding = new RectOffset(4, 4, 4, 4),
                    normal =
                    {
                        background = BGBinaryRuntimeResources.BGButtonBackground.Texture,
                    },
                });
            }
        }

        private static GUIStyle buttonBackgroundLB;

        public static GUIStyle ButtonBackgroundLB
        {
            get
            {
                return Get(ref buttonBackgroundLB, () => new GUIStyle
                {
                    border = new RectOffset(8, 8, 8, 8),
                    padding = new RectOffset(4, 4, 4, 4),
                    normal =
                    {
                        background = BGBinaryRuntimeResources.BGButtonBackgroundLB.Texture,
                    },
                });
            }
        }
        private static GUIStyle buttonDelete;

        public static GUIStyle ButtonDelete
        {
            get
            {
                return Get(ref buttonDelete, () => new GUIStyle
                {
                    // border = new RectOffset(4, 4, 4, 4),
                    border = new RectOffset(2, 2, 16, 4),
                    // fixedWidth = 21,
                    // fixedHeight = 21,
                    normal =
                    {
                        background = BGBinaryRuntimeResources.BGButtonDelete.Texture
                    },
                    active =
                    {
                        background = BGBinaryRuntimeResources.BGButtonDeletePressed.Texture
                    }
                });
            }
        }
        private static GUIStyle buttonAdd;

        public static GUIStyle ButtonAdd
        {
            get
            {
                return Get(ref buttonAdd, () => new GUIStyle
                {
                    border = new RectOffset(4, 4, 4, 4),
                    fixedWidth = BGRuntimeUtility.MinHeight,
                    fixedHeight = BGRuntimeUtility.MinHeight,
                    normal =
                    {
                        background = BGBinaryRuntimeResources.BGButtonAdd.Texture
                    },
                    active =
                    {
                        background = BGBinaryRuntimeResources.BGButtonAddPressed.Texture
                    }
                });
            }
        }

    }
}