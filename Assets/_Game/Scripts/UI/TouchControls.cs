using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static KrustyRush.CounterUI;

namespace KrustyRush
{
    public sealed class TouchControls : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        ServiceUI ui;
        PlayerInteractor interactor;
        RectTransform knob;
        Image pad;
        int? pointer;
        CanvasGroup visibility;
        static Sprite disc;
        public static bool Mobile { get; } = Application.isMobilePlatform
#if SERVICE_TESTS
            || System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-touchPreview")>=0
#endif
            ;

        static Sprite Disc()
        {
            if (disc) return disc;
            var tex=new Texture2D(72,72,TextureFormat.RGBA32,false){filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};
            for(int y=0;y<72;y++)
            for(int x=0;x<72;x++)
            {
                float d=new Vector2(x-35.5f,y-35.5f).magnitude;
                float shade=d>33 ? .45f : d>30 ? 1f : .89f+y*.0015f;
                tex.SetPixel(x,y,new Color(shade,shade,shade,Mathf.Clamp01(36-d)));
            }
            tex.Apply(false,true);
            return disc=Sprite.Create(tex,new Rect(0,0,72,72),Vector2.one*.5f,100,0,SpriteMeshType.FullRect);
        }

        public static void Create(Transform parent,ServiceUI service)
        {
            foreach(bool stick in new[]{true,false})
            {
                var image=Picture(parent,stick ? "Joystick":"Interact",stick ? -270:264,-86,stick?72:64,stick?72:64,Ink);
                image.raycastTarget=true;
                image.sprite=Disc();
                var control=image.gameObject.AddComponent<TouchControls>();
                control.visibility=image.gameObject.AddComponent<CanvasGroup>();
                control.pad=image;
                control.ui=service;
                control.interactor=service.player.GetComponent<PlayerInteractor>();
                if (stick)
                {
                    image.color=new Color(.06f,.15f,.23f,.47f);
                    foreach(int s in new[]{-1,1})
                    {
                        Picture(image.transform,"Tick",s*28,0,5,2,Paper);
                        Picture(image.transform,"Tick",0,s*28,2,5,Paper);
                    }
                    control.knob=Picture(image.transform,"Knob",0,0,29,29,Mint,Disc()).rectTransform;
                }
                else Label(image.transform,"USE",0,0,60,14,Ink);
            }
        }

        void LateUpdate()
        {
            bool enabledNow=!ui.Current.HasValue && Time.timeScale>0;
            if (!enabledNow) ResetTouch();
            visibility.alpha=enabledNow ? 1 : 0;
            pad.raycastTarget=enabledNow;
            if(knob) return;
            pad.color=interactor.InRange ? Gold : new Color(.8f,.94f,.95f,.48f);
        }

        public void OnPointerDown(PointerEventData e)
        {
            if(pointer.HasValue || ui.Current.HasValue || Time.timeScale==0) return;
            pointer=e.pointerId;
            if(knob) OnDrag(e);
            else ui.input.Tap();
        }

        public void OnDrag(PointerEventData e)
        {
            if(!knob || pointer!=e.pointerId) return;
            if(RectTransformUtility.ScreenPointToLocalPointInRectangle(pad.rectTransform,e.position,e.pressEventCamera,out var pos))
            {
                ui.input.Stick=Vector2.ClampMagnitude(pos/24,1);
                knob.anchoredPosition=ui.input.Stick*21;
            }
        }

        void ResetTouch()
        {
            pointer=null;
            if (!knob) return;
            if (ui && ui.input) ui.input.Stick=Vector2.zero;
            knob.anchoredPosition=Vector2.zero;
        }

        public void OnPointerUp(PointerEventData e)
        {
            if(pointer==e.pointerId) ResetTouch();
        }

        void OnDisable() => ResetTouch();
        void OnApplicationFocus(bool focused) { if(!focused) ResetTouch(); }
    }
}
