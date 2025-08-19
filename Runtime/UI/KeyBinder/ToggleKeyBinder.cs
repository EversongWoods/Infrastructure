using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Origine
{
    [RequireComponent(typeof(Toggle))]
    public class ToggleKeyBinder : InputKeyBinder<Toggle>
    {
        protected override void Execte(InputAction.CallbackContext ctx)
        {
            component.onValueChanged.Invoke(component.isOn);
        }
    }
}
