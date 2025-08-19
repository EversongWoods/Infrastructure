using System.Collections.Generic;

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace Origine
{
    public static class UIExtensions
    {
        /// <summary>
        /// 设置图像大小，限制最大尺寸
        /// </summary>
        /// <param name="icon"></param>
        /// <param name="MaxSize"></param>
        public static void SetSizeWithMaxLimit(this Image icon, float MaxSize)
        {
            icon.SetNativeSize();
            var sd = icon.rectTransform.sizeDelta;
            var x = sd.x;
            var y = sd.y;
            if (sd.x > MaxSize && sd.x >= sd.y)
            {
                y = MaxSize / x * y;
                x = MaxSize;
            }
            else if (sd.y > MaxSize && sd.y >= sd.x)
            {
                x = MaxSize / y * x;
                y = MaxSize;
            }
            icon.rectTransform.sizeDelta = new Vector2(x, y);
        }

        /// <summary>
        /// 动态设置文本，如果文本为空不激活组件
        /// </summary>
        /// <param name="text"></param>
        /// <param name="title"></param>
        public static void SetTextDynimac(this Text text, string title)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                text.SetActive(false);
                return;
            }

            text.text = title;
            text.SetActive(true);
        }  
    }
}