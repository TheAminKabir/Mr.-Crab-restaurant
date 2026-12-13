using UnityEngine;


namespace KrustyRush
{
    public sealed class PlayerInputReader : MonoBehaviour
    {
        public Vector2 Movement { get; private set; }
        public bool InteractPressed { get; private set; }
        public Vector2 Stick { get; set; }
        bool tap;
        public void Tap() => tap=true;

        void Update()
        {
            if (Time.timeScale==0)
            {
                tap=false;
                InteractPressed=false;
                Movement=Vector2.zero;
                return;
            }
            bool left = Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow);
            bool right = Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow);
            bool up = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow);
            bool down = Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow);
            ReadControls(left, right, up, down, tap || Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Space));
            if (Stick.sqrMagnitude>.01f) Movement=Stick;
            tap=false;
        }

        internal void ReadControls(bool left, bool right, bool up, bool down, bool interact)
        {
            InteractPressed = interact;
            Movement = new Vector2((right ? 1 : 0) - (left ? 1 : 0),
                                   (up ? 1 : 0) - (down ? 1 : 0)).normalized;
        }
    }
}

