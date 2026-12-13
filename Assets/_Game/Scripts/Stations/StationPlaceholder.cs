using UnityEngine;

namespace KrustyRush
{
    public sealed class StationPlaceholder : MonoBehaviour, IInteractable
    {
        [SerializeField] string actionName;
        [SerializeField] SpriteRenderer station;
        public StationType kind;
        public ServiceUI service;
        float highlightUntil;

        public Vector2 InteractionPoint => transform.position;
        public string Prompt => actionName;
        public bool CanInteract => isActiveAndEnabled;

        public void Interact()
        {
            if (service) service.Open(kind);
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
