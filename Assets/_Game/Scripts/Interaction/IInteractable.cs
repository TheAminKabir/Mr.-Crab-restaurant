using UnityEngine;

namespace KrustyRush
{
    public interface IInteractable
    {
        Vector2 InteractionPoint { get; }
        string Prompt { get; }
        bool CanInteract { get; }
        void Interact();
    }
}
