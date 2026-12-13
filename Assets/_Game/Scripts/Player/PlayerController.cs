using UnityEngine;

namespace KrustyRush
{
    [RequireComponent(typeof(Rigidbody2D), typeof(PlayerInputReader))]
    public sealed class PlayerController : MonoBehaviour
    {
        [SerializeField] float speed = 6.5f;
        bool blocked;
        int closedFrame=-1;
        public bool Blocked
        {
            get => blocked;
            set
            {
                if (blocked && !value) closedFrame=Time.frameCount;
                blocked=value;
            }
        }
        public bool CanInteract => !blocked && closedFrame!=Time.frameCount;
        [SerializeField] SpriteRenderer visual;
        PlayerInputReader input;
        Rigidbody2D body;
        float stride;

        public Vector2 Facing { get; private set; } = Vector2.down;

        void Awake()
        {
            input = GetComponent<PlayerInputReader>();
            body = GetComponent<Rigidbody2D>();
        }

        void FixedUpdate()
        {
            Vector2 direction = Blocked ? Vector2.zero : input.Movement;
            if (direction != Vector2.zero)
                Facing = direction;
            body.linearVelocity = direction * speed;
        }

        void LateUpdate()
        {
            Vector3 position = transform.position;
            bool walking=body.linearVelocity.sqrMagnitude>.04f;
            if (walking) stride+=Time.deltaTime*16;
            position.y+=walking ? Mathf.Abs(Mathf.Sin(stride))*.115f : 0;
            visual.transform.localRotation=Quaternion.Euler(0,0,walking ? Mathf.Sin(stride)*5 : 0);
            position.x = Mathf.Round(position.x * 16) / 16;
            position.y = Mathf.Round(position.y * 16) / 16;
            visual.transform.position = position;
            visual.sortingOrder = 180 - Mathf.RoundToInt(position.y * 16) + 12;
            visual.flipX = Facing.x < 0;
        }
    }
}
