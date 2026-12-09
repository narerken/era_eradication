using UnityEngine;
using UnityEngine.EventSystems;

namespace Eradication.Input
{
    public enum OnScreenButtonKind { Jump, Fire }

    public class OnScreenButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [Tooltip("Which MobileInput action this on-screen button drives. Existing Jump " +
                 "buttons in scenes default to Jump so no scene re-wiring was needed when " +
                 "Fire was added.")]
        [SerializeField] private OnScreenButtonKind kind = OnScreenButtonKind.Jump;

        public void OnPointerDown(PointerEventData e)
        {
            if (kind == OnScreenButtonKind.Jump) MobileInput.SetJumpHeld(true);
            else MobileInput.PulseFire();
        }

        public void OnPointerUp(PointerEventData e)
        {
            if (kind == OnScreenButtonKind.Jump) MobileInput.SetJumpHeld(false);
        }

        private void OnDisable()
        {
            if (kind == OnScreenButtonKind.Jump) MobileInput.SetJumpHeld(false);
        }

        public void OnClickPulse()
        {
            if (kind == OnScreenButtonKind.Jump) MobileInput.PulseJump();
            else MobileInput.PulseFire();
        }
    }
}
