using UnityEngine;

namespace KrustyRush
{
    public sealed class PopIn : MonoBehaviour
    {
        public float delay;
        float age;
        void Awake() => transform.localScale=Vector3.one*.01f;
        void Update()
        {
            age+=Time.unscaledDeltaTime;
            float t=Mathf.Clamp01((age-delay)/.24f)-1;
            float scale=1+2.35f*t*t*t+1.35f*t*t;
            transform.localScale=Vector3.one*Mathf.Max(.01f,scale);
            if(t>=0) enabled=false;
        }
    }
}
