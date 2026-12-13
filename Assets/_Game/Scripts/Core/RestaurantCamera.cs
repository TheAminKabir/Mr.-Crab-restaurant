using UnityEngine;

namespace KrustyRush
{
    [RequireComponent(typeof(Camera))]
    public sealed class RestaurantCamera : MonoBehaviour
    {
        Camera view;
        int width;
        int height;
        Rect safe;

        void Awake()
        {
            view = GetComponent<Camera>();
            Fit();
        }

        void Update()
        {
            if (Screen.width != width || Screen.height != height || Screen.safeArea!=safe)
                Fit();
        }

        void Fit()
        {
            width = Screen.width;
            height = Screen.height;
            if (width <= 0 || height <= 0) return;

            safe=Screen.safeArea;
            var area=safe.width>0 && safe.height>0 ? safe : new Rect(0,0,width,height);
            float scale=Mathf.Min(area.width/640f,area.height/360f);
            view.rect=new Rect((area.center.x-320*scale)/width,(area.center.y-180*scale)/height,
                640*scale/width,360*scale/height);
            view.aspect = 640f / 360f;
        }
    }
}
