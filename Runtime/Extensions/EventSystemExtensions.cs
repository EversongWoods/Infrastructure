using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

namespace Origine
{
    public static class EventSystemExtensions
    {
        private static readonly List<RaycastResult> results = new();

        public static bool IsPointerOverUIObject(this EventSystem eventSystem)
        {
            if (eventSystem == null)
                return false;

            var module = eventSystem.currentInputModule as InputSystemUIInputModule;
            if (module == null)
                return false;

            var pos = module.point.action.ReadValue<Vector2>();
            var eventDataCurrentPosition = new PointerEventData(EventSystem.current);
            eventDataCurrentPosition.position = new Vector2(pos.x, pos.y);

            results.Clear();
            EventSystem.current.RaycastAll(eventDataCurrentPosition, results);
            return results.FindIndex(r => r.gameObject.layer == 5) == 0;
        }
    }
}
