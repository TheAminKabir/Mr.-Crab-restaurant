using UnityEngine;

namespace KrustyRush
{
    [RequireComponent(typeof(Rigidbody2D), typeof(PlayerInputReader))]
    public sealed class PlayerController : MonoBehaviour
    {
        [SerializeField] float speed = 3.5f;
        [SerializeField] SpriteRenderer visual;
        PlayerInputReader input;
        Rigidbody2D body;

        public Vector2 Facing { get; private set; } = Vector2.down;

        void Awake()
        {
            input = GetComponent<PlayerInputReader>();
            body = GetComponent<Rigidbody2D>();
        }

        void FixedUpdate()
        {
            Vector2 direction = input.Movement;
            if (direction != Vector2.zero)
                Facing = direction;
            body.linearVelocity = direction * speed;
        }

        void LateUpdate()
        {
            Vector3 position = transform.position;
            position.x = Mathf.Round(position.x * 16) / 16;
            position.y = Mathf.Round(position.y * 16) / 16;
            visual.transform.position = position;
            visual.sortingOrder = 180 - Mathf.RoundToInt(position.y * 16) + 12;
            visual.flipX = Facing.x < 0;
        }
    }
}
