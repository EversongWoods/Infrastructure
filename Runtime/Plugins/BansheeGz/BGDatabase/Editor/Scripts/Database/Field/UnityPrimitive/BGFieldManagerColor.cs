/*
<copyright file="BGFieldManagerColor.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerColor : BGFieldManagerA
    {
        public override void Edit(BGEntityViewContext context, BGField field, BGEntity entity, BGFieldViewContext fieldContext)
        {
            var typed = (BGFieldColor)field;
            var value = typed[entity.Index];

            ShowEditor(fieldContext, value, color =>
            {
                typed[entity.Index] = color;
                context.SetLastUpdatedFieldId(field.Id);
            });
        }

        public static void ShowEditor(BGFieldViewContext fieldContext, Color value, Action<Color> setter)
        {
            GUILayout.Label("", fieldContext.Last ? BGStyle.Cell : BGStyle.CellLB, fieldContext.Options);
            var rect = GUILayoutUtility.GetLastRect();
            var position = new Rect(rect.x + 2, rect.y + 2, rect.width - 4, rect.height - 4);

            EditorGUI.BeginChangeCheck();
            var newValue = EditorGUI.ColorField(position, value);
            if (EditorGUI.EndChangeCheck()) setter(newValue);
        }

/*
        public static readonly ColorIcon Icon = new ColorIcon();

        protected override Vector2 PopupSize
        {
            get { return new Vector2(300, 100); }
        }

        //(had no luck with EditorGuiLayout.ColorField inlined)
        protected override void PopupGui(BGEntity entity, BGField field)
        {
            var fieldTyped = (BGFieldColor) field;
            Editor(entityContext,field, fieldTyped[entity.Index], color => fieldTyped[entity.Index] = color);
        }

        protected override bool Button(BGField field, BGEntity entity, BGFieldViewContext fieldContext)
        {
            return Show(((BGFieldColor) field)[entity.Index], fieldContext);
        }

        public static void Editor(BGEntityViewContext entityContext, BGField field, Color value, Action<Color> setter)
        {
            var newValue = EditorGUILayout.ColorField("Color", value);
            if (value != newValue)
            {
                entityContext.SetLastUpdatedFieldId(field.Id);
                setter(newValue);
            }
        }
        
        public static bool Show(Color value, BGFieldViewContext fieldContext)
        {
            Icon.Color = value;
            var buttonPressed = GUILayout.Button("", fieldContext.Last ? BGStyle.CellButton : BGStyle.CellButtonLB, fieldContext.Options);
            Icon.Gui();
            return buttonPressed;
        }

        //helper class for displaying color icon 
        public class ColorIcon
        {
            private Texture2D colorTexture;
            private Texture2D separatorTexture;
            private Texture2D alphaTexture;
            private Color lastValue;
            public Color Color
            {
                set
                {
                    if (Event.current.type != EventType.Repaint) return;

                    lastValue = value;
                    //this is called once
                    SetUpTexture(ref separatorTexture, Color.black, false);
                    SetUpTexture(ref alphaTexture, Color.white, false);
                    
                    //this is called every time color is changed
                    SetUpTexture(ref colorTexture, new Color(value.r, value.g, value.b, 1), true);
                }
            }

            private static void SetUpTexture(ref Texture2D texture, Color color, bool setColor)
            {
                var textureExists = texture != null;
                if (!setColor && textureExists) return;
                if (!textureExists) texture = new Texture2D(1, 1, TextureFormat.ARGB32, false);
                texture.SetPixel(0, 0, new Color(color.r, color.g, color.b, color.a));
                texture.Apply(false);
            }

            public void Gui()
            {
                if (Event.current.type != EventType.Repaint) return;

                var lastRect = GUILayoutUtility.GetLastRect();
                
                //color
                const int xOffset = 16;
                const int yOffset = 8;
                var colorRect = new Rect
                {
                    x = lastRect.x + xOffset / 2f,
                    y = lastRect.y + yOffset / 2f,
                    width = lastRect.width - xOffset,
                    height = lastRect.height - yOffset - 3
                };
                GUI.DrawTextureWithTexCoords(colorRect, colorTexture, new Rect(0, 0, 1, 1));
                
                //separator
                var separatorRect = new Rect(colorRect){y=colorRect.yMax, height = 3};
                GUI.DrawTextureWithTexCoords(separatorRect, separatorTexture, new Rect(0, 0, 1, 1));
                
                //alpha
                var alphaRect = new Rect(separatorRect){y=separatorRect.yMax - 2, height = 2, width = separatorRect.width * lastValue.a};
                GUI.DrawTextureWithTexCoords(alphaRect, alphaTexture, new Rect(0, 0, 1, 1));
                
            }
        }
*/
    }
}