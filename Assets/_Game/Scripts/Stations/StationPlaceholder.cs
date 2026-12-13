using UnityEngine;

namespace KrustyRush
{
    public sealed class StationPlaceholder : MonoBehaviour, IInteractable
    {
        [SerializeField] string actionName;
        [SerializeField] SpriteRenderer station;
        float highlightUntil;

        public Vector2 InteractionPoint => transform.position;
        public string Prompt => actionName;
        public bool CanInteract => isActiveAndEnabled;

        public void Interact()
        {
            highlightUntil = Time.time + 0.45f;
            station.color = new Color(0.52f, 1f, 0.75f);
        }

        void Update()
        {
            if (highlightUntil > 0 && Time.time >= highlightUntil)
            {
                highlightUntil = 0;
                station.color = Color.white;
            }
        }
    }
}
