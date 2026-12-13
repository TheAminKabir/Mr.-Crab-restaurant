using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace KrustyRush
{
    public sealed class ButtonFeel : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        float goal=1;
        public void OnPointerEnter(PointerEventData e) => Aim(1.035f);
        public void OnPointerExit(PointerEventData e) => Aim(1);
        public void OnPointerDown(PointerEventData e) => Aim(.94f);
        public void OnPointerUp(PointerEventData e) => Aim(1);
        void Aim(float scale)
        {
            if(!GetComponent<Button>().IsInteractable()) return;
            goal=scale;
        }
        void Update()
        {
            if(Mathf.Approximately(transform.localScale.x,goal)) return;
            transform.localScale=Vector3.MoveTowards(transform.localScale,Vector3.one*goal,Time.unscaledDeltaTime*3);
        }
    }
}
