using UnityEngine;
using UnityEngine.UI;
using static KrustyRush.CounterUI;

namespace KrustyRush
{
    public sealed class ServiceHUD : MonoBehaviour
    {
        public KitchenController kitchen;
        public Transform canvas, player, shelf, register;
        Text cash, score, served, rating, message, result;
        readonly Text[] counts=new Text[7];
        readonly Image[] plates=new Image[3];
        Image held, coin;
        Vector3 coinFrom;
        float expires, coinStart, resultStart;
        EconomyManager Economy => kitchen.economy;
        OrderManager Orders => kitchen.orders;

        void Start()
        {
            cash=Label(canvas,"", -274,164,91,12,Gold);
            served=Label(canvas,"",-184,164,86,10,Paper);
            score=Label(canvas,"",237,164,83,10,Paper);
            rating=Label(canvas,"",163,164,62,10,Mint);
            message=Label(canvas,"",63,164,137,10,Gold);
            message.resizeTextForBestFit=true;
            message.resizeTextMinSize=7;
            message.resizeTextMaxSize=10;
            result=Label(canvas,"",0,0,100,14,Paper);
            var outline=result.gameObject.AddComponent<Outline>();
            outline.effectColor=Ink;
            result.gameObject.SetActive(false);
            for (int i=0;i<counts.Length;i++)
            {
                var item=kitchen.inventory.ingredients[i];
                float x=100+32*i;
                Picture(canvas,item.id,x,-148,16,16,Color.white,item.icon);
                counts[i]=Label(canvas,"",x,-165,31,11,Paper);
            }
            for (int i=0;i<3;i++)
                plates[i]=Picture(canvas,"Shelf order",0,0,15,15,Color.white);
            held=Picture(canvas,"Carried order",0,0,18,18,Color.white);
            coin=Picture(canvas,"Payment",0,0,10,10,Gold);
            Label(coin.transform,"$",0,0,10,9,Ink);
            coin.gameObject.SetActive(false);
            Economy.Changed+=Refresh;
            kitchen.inventory.Changed+=Refresh;
            Orders.TicketsChanged+=RefreshFood;
            kitchen.Paid+=PlayPayment;
            kitchen.Finished+=ShowQuality;
            kitchen.Feedback+=Notify;
            Refresh();
            RefreshFood();
        }

        void OnDestroy()
        {
            Economy.Changed-=Refresh;
            kitchen.inventory.Changed-=Refresh;
            Orders.TicketsChanged-=RefreshFood;
            kitchen.Paid-=PlayPayment;
            kitchen.Finished-=ShowQuality;
            kitchen.Feedback-=Notify;
        }

        void Refresh()
        {
            cash.text=Economy.Money+" COINS";
            served.text="SERVED  "+Economy.Served+"/"+kitchen.inventory.level.targetOrders;
            score.text="SCORE  "+Economy.Score;
            rating.text="JOY "+Mathf.RoundToInt(Economy.Satisfaction)+"%";
            for (int i=0;i<counts.Length;i++)
            {
                int count=kitchen.inventory.Count(kitchen.inventory.ingredients[i]);
                counts[i].text=count.ToString();
                counts[i].color=count>0 ? Paper : Coral;
            }
        }

        void RefreshFood()
        {
            if (expires<0) expires=0;
            int index=0;
            foreach (var order in Orders.Tickets)
            {
                if (order.Status!=OrderStatus.Ready) continue;
                var icon=plates[index];
                icon.gameObject.SetActive(true);
                icon.sprite=order.Customer.Icon;
                icon.rectTransform.anchoredPosition=(Vector2)shelf.position*16+new Vector2(16*(index-(kitchen.ReadyCount-1)*.5f),2);
                index++;
            }
            for (;index<3;index++) plates[index].gameObject.SetActive(false);
            held.gameObject.SetActive(Orders.Carrying);
            if (Orders.Carrying) held.sprite=Orders.Carried.Customer.Icon;
        }

        void PlayPayment(Vector3 origin,int amount)
        {
            coinFrom=origin;
            coinStart=Time.time;
            coin.gameObject.SetActive(true);
        }

        void ShowQuality(CookingQuality quality)
        {
            resultStart=Time.time;
            result.text=quality.ToString().ToUpperInvariant();
            result.color=quality==CookingQuality.Perfect ? Mint : quality==CookingQuality.Good ? Gold : Paper;
            result.gameObject.SetActive(true);
        }

        public void Notify(string text)
        {
            message.text=text;
            expires=Time.time+1.6f;
        }

        void LateUpdate()
        {
            if (result.gameObject.activeSelf)
            {
                float t=Time.time-resultStart;
                result.rectTransform.anchoredPosition=(Vector2)player.position*16+Vector2.up*(16+14*t);
                if (t>=.8f) result.gameObject.SetActive(false);
            }
            if (Orders.Carrying)
                held.rectTransform.anchoredPosition=(Vector2)player.position*16+new Vector2(0,23);
            if (coin.gameObject.activeSelf)
            {
                float t=(Time.time-coinStart)/.65f;
                coin.rectTransform.anchoredPosition=(Vector2)Vector3.Lerp(coinFrom,register.position,t)*16+
                    Vector2.up*(32*Mathf.Sin(Mathf.PI*t));
                if (t>=1) coin.gameObject.SetActive(false);
                if (t>=1) DinerAudio.Play(Cue.Coin);
            }
            if (expires<0 || Time.time<expires) return;
            expires=-1;
            message.text="";
            if (Orders.Carrying) message.text="DELIVER TO T"+Orders.Carried.SeatId;
            else if (kitchen.Active!=null) message.text="USE "+kitchen.Recipe(kitchen.Active).station.ToString().ToUpperInvariant();
            else if (kitchen.ReadyCount>0) message.text="COLLECT AT PICKUP";
        }
    }
}
