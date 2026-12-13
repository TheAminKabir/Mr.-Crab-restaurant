using UnityEngine;

namespace KrustyRush
{
    [RequireComponent(typeof(Camera))]
    public sealed class RestaurantCamera : MonoBehaviour
    {
        Camera view;
        int width;
        int height;

        void Awake()
        {
            view = GetComponent<Camera>();
            Fit();
        }

        void Update()
        {
            if (Screen.width != width || Screen.height != height)
                Fit();
        }

        void Fit()
        {
            width = Screen.width;
            height = Screen.height;
            if (width <= 0 || height <= 0) return;

            float ratio = (width / (float)height) / (640f / 360f);
            float w = Mathf.Min(1, 1 / ratio);
            float h = Mathf.Min(1, ratio);
            view.rect = new Rect((1 - w) / 2, (1 - h) / 2, w, h);
            view.aspect = 640f / 360f;
        }
    }
}
