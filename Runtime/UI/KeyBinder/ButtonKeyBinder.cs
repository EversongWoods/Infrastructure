using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Origine
{
    [RequireComponent(typeof(Button))]
    public class ButtonKeyBinder : InputKeyBinder<Button>
    {
        protected override void Execte(InputAction.CallbackContext ctx)
        {
            component?.onClick.Invoke();
        }
    }
}
