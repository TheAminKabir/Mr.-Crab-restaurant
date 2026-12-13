using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

namespace KrustyRush
{
    internal static class CounterUI
    {
        public static readonly Color Ink = new Color32(16,39,54,255);
        public static readonly Color Slate = new Color32(39,77,92,255);
        public static readonly Color Mint = new Color32(105,230,193,255);
        public static readonly Color Gold = new Color32(255,200,95,255);
        public static readonly Color Coral = new Color32(255,135,118,255);
        public static readonly Color Paper = new Color32(255,247,219,255);

        public static RectTransform Box(Transform parent,string name,float x,float y,float width,float height)
        {
            var rect=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent,false);
            rect.sizeDelta=new Vector2(width,height);
            rect.anchoredPosition=new Vector2(x,y);
            return rect;
        }

        public static Image Picture(Transform parent,string name,float x,float y,float w,float h,Color color,Sprite icon=null)
        {
            var image=Box(parent,name,x,y,w,h).gameObject.AddComponent<Image>();
            image.sprite=icon;
            image.color=color;
            image.raycastTarget=false;
            return image;
        }

        public static Text Label(Transform parent,string text,float x,float y,float w,int size,Color color)
        {
            var label=Box(parent,"Label",x,y,w,size+6).gameObject.AddComponent<Text>();
            label.raycastTarget=false;
            label.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.fontSize=size;
            label.fontStyle=FontStyle.Bold;
            label.alignment=TextAnchor.MiddleCenter;
            label.color=color;
            label.text=text;
            return label;
        }

        public static Button ActionButton(Transform parent,string name,float x,float y,int w,int h,
            Color fill,UnityAction action,bool enabled=true)
        {
            var image=Picture(parent,name,x,y,w,h,enabled ? fill : Slate);
            image.raycastTarget=true;
            var button=image.gameObject.AddComponent<Button>();
            button.targetGraphic=image;
            button.navigation=new Navigation { mode=Navigation.Mode.None };
            button.interactable=enabled;
            button.gameObject.AddComponent<ButtonFeel>();
            button.onClick.AddListener(()=>DinerAudio.Play(Cue.Click));
            button.onClick.AddListener(action);
            return button;
        }

        public static void ButtonText(Transform parent,string text,float x,float y,int width,
            UnityAction action,bool enabled=true)
        {
            var button=ActionButton(parent,text,x,y,width,24,Mint,action,enabled);
            Label(button.transform,text,0,0,width,10,enabled ? Ink : Paper);
        }
    }
}
