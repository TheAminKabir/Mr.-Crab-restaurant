using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace KrustyRush
{
    public sealed class InteractionPrompt : MonoBehaviour
    {
        [SerializeField] PlayerInteractor player;
        [SerializeField] Text label;
        public Image background;

        void OnEnable()
        {
            if (background) background.enabled=false;
            player.PromptChanged += Show;
            player.Activated += Confirm;
        }

        void OnDisable()
        {
            player.PromptChanged -= Show;
            player.Activated -= Confirm;
            StopAllCoroutines();
        }

        void Show(string action)
        {
            if (background) background.enabled=action!=null;
            StopAllCoroutines();
            label.text = action == null ? "" : Prefix + action;
        }

        string Prefix => TouchControls.Mobile ? "TAP     " : "E  /  SPACE     ";

        void Confirm(string action)
        {
            if (action.StartsWith("Deliver")) return;
            StopAllCoroutines();
            StartCoroutine(Feedback(action));
        }

        IEnumerator Feedback(string action)
        {
            label.text = "OK    /    " + action;
            yield return new WaitForSeconds(0.55f);
            label.text = Prefix + action;
        }
    }
}
