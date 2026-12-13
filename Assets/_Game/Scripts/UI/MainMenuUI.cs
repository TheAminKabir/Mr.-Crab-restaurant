using UnityEngine;
using UnityEngine.SceneManagement;
using static KrustyRush.CounterUI;

namespace KrustyRush
{
    public sealed class MainMenuUI : MonoBehaviour
    {
        public Sprite harbor, logo, bubble;
        RectTransform curtain, sign, buttons;
        readonly RectTransform[] bubbles=new RectTransform[24];
        bool loading;

        void Awake() => Time.timeScale=1;

        void Start()
        {
            Picture(transform,"Harbor",0,0,640,360,Color.white,harbor);
            for(int i=0;i<bubbles.Length;i++)
            {
                int size=4+i%5*2;
                bubbles[i]=Picture(transform,"Bubble",0,0,size,size,new Color(1,1,1,.6f),bubble).rectTransform;
            }
            sign=Picture(transform,"Krusty Rush",-184,65,228,108,Color.white,logo).rectTransform;
            sign.gameObject.AddComponent<PopIn>();
            buttons=Box(transform,"Menu",-184,-57,190,126);
            MenuUI.Choice(buttons,"PLAY",0,38,151,Gold,Begin);
            MenuUI.Choice(buttons,"SETTINGS",0,-1,151,Mint,Settings);
            MenuUI.Choice(buttons,"QUIT",0,-40,151,Paper,()=>Application.Quit());
            buttons.gameObject.AddComponent<PopIn>().delay=.1f;
        }

        void Update()
        {
            float t=Time.unscaledTime;
            sign.anchoredPosition=new Vector2(-184,68+Mathf.Sin(t*1.8f)*3);
            sign.localRotation=Quaternion.Euler(0,0,-4+Mathf.Sin(t*1.3f));
            for(int i=0;i<bubbles.Length;i++)
            {
                float y=Mathf.Repeat(i*57+t*(8+i%6*3),390)-195;
                float x=(i*173)%640-320+7*Mathf.Sin(t+i);
                bubbles[i].anchoredPosition=new Vector2(x,y);
            }
            if (Input.GetKeyDown(KeyCode.Escape) && curtain) Dismiss();
            if (!curtain && Input.GetKeyDown(KeyCode.Return)) Begin();
        }

        void Begin()
        {
            if (loading) return;
            loading=true;
            Play();
        }

        public static void Play()
        {
            GameProgress.Reset();
            SceneManager.LoadScene("Restaurant");
        }

        void Dismiss()
        {
            if (curtain) Destroy(curtain.gameObject);
            curtain=null;
        }

        void Settings()
        {
            Dismiss();
            curtain=MenuUI.Scrim(transform);
            MenuUI.Settings(MenuUI.Card(curtain,"SETTINGS",270,211),Settings,Dismiss);
        }
    }
}
