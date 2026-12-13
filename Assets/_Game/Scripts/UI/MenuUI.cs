using UnityEngine;
using UnityEngine.Events;
using static KrustyRush.CounterUI;

namespace KrustyRush
{
    internal static class MenuUI
    {
        public static RectTransform Scrim(Transform canvas)
        {
            var scrim=Picture(canvas,"Curtain",0,0,640,360,new Color32(5,18,37,190));
            scrim.raycastTarget=true;
            return scrim.rectTransform;
        }

        public static RectTransform Card(Transform parent,string title,int w,int h)
        {
            var card=Box(parent,title,0,0,w,h);
            Picture(card,"Shadow",0,-4,w+6,h+6,new Color32(7,22,44,255));
            Picture(card,"Brass",0,0,w+4,h+4,Gold);
            Picture(card,"Panel",0,0,w,h,Ink);
            Picture(card,"Inlay",0,h/2-3,w-6,2,Slate);
            foreach(int x in new[]{-1,1})
                foreach(int y in new[]{-1,1}) Picture(card,"Stud",x*(w/2-8),y*(h/2-8),4,4,Gold);
            Label(card,title,0,h/2-29,w-24,18,Paper);
            card.gameObject.AddComponent<PopIn>();
            return card;
        }

        public static void Choice(Transform parent,string title,float x,float y,int width,Color color,UnityAction action)
        {
            var button=ActionButton(parent,title,x,y,width,30,color,action);
            var shadow=Picture(button.transform,"Edge",0,-17,width,4,new Color32(8,28,47,255));
            shadow.transform.SetAsFirstSibling();
            Picture(button.transform,"Light",0,13,width-4,2,new Color(1,1,1,.48f));
            Picture(button.transform,"Rim",0,-13,width-2,3,new Color(0,.1f,.2f,.19f));
            Label(button.transform,title,0,0,width-4,12,Ink);
        }

        public static void Settings(Transform card,UnityAction refresh,UnityAction back)
        {
            Choice(card,"MUSIC     "+(DinerAudio.Music ? "ON":"OFF"),0,22,202,Mint,()=>
            {
                DinerAudio.SetMusic(!DinerAudio.Music);
                refresh();
            });
            Choice(card,"SFX     "+(DinerAudio.Effects ? "ON":"OFF"),0,-17,202,Mint,()=>
            {
                DinerAudio.Effects=!DinerAudio.Effects;
                refresh();
            });
            Choice(card,"BACK",0,-64,202,Gold,back);
        }
    }
}
