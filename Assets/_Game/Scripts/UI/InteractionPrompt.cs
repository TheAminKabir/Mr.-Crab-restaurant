using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace KrustyRush
{
    public sealed class InteractionPrompt : MonoBehaviour
    {
        [SerializeField] PlayerInteractor player;
        [SerializeField] Text label;

        void OnEnable()
        {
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
            StopAllCoroutines();
            label.text = action == null ? "" : "E  /  SPACE     " + action;
        }

        void Confirm(string action)
        {
            StopAllCoroutines();
            StartCoroutine(Feedback(action));
        }

        IEnumerator Feedback(string action)
        {
            label.text = "OK    /    " + action;
            yield return new WaitForSeconds(0.55f);
            label.text = "E  /  SPACE     " + action;
        }
    }
}
