using UnityEngine;
using System;

namespace KrustyRush
{
    [RequireComponent(typeof(PlayerController))]
    public sealed class PlayerInteractor : MonoBehaviour
    {
        [SerializeField] float radius = 1.25f;
        [SerializeField] LayerMask interactionLayer;
        readonly Collider2D[] nearby = new Collider2D[12];
        PlayerInputReader input;
        PlayerController player;
        IInteractable current;

        public event Action<string> PromptChanged;
        public event Action<string> Activated;

        void Awake()
        {
            input = GetComponent<PlayerInputReader>();
            player = GetComponent<PlayerController>();
        }

        void LateUpdate()
        {
            IInteractable next = FindNearest();
            if (next != current)
            {
                current = next;
                PromptChanged?.Invoke(current?.Prompt);
            }
            if (current != null && input.InteractPressed)
            {
                current.Interact();
                Activated?.Invoke(current.Prompt);
            }
        }

        IInteractable FindNearest()
        {
            Vector2 origin = transform.position;
            var filter = new ContactFilter2D { useTriggers = true };
            filter.SetLayerMask(interactionLayer);
            int count = Physics2D.OverlapCircle(origin, radius, filter, nearby);
            IInteractable nearest = null;
            float bestDistance = radius;
            float bestAlignment = -2f;
            for (int i = 0; i < count; i++)
            {
                if (!nearby[i].TryGetComponent(out IInteractable target) || !target.CanInteract)
                    continue;

                Vector2 delta = target.InteractionPoint - origin;
                float distance = delta.magnitude;
                float alignment = Vector2.Dot(player.Facing, delta.normalized);
                if (distance > radius || distance > bestDistance + 0.01f)
                    continue;
                if (Mathf.Abs(distance - bestDistance) <= 0.01f && alignment <= bestAlignment)
                    continue;

                bestDistance = distance;
                bestAlignment = alignment;
                nearest = target;
            }
            return nearest;
        }
    }
}
