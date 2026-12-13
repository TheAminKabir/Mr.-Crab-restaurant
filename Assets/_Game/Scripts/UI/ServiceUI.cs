using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using static KrustyRush.CounterUI;

namespace KrustyRush
{
    [DefaultExecutionOrder(100)]
    public sealed class ServiceUI : MonoBehaviour
    {
        public KitchenController kitchen;
        public ServiceHUD hud;
        public PlayerController player;
        public PlayerInputReader input;
        RectTransform overlay, panel, marker;
        Text hint;
        int openedFrame;
        bool dirty;
        float hintUntil;
        string notice;
        public StationType? Current { get; private set; }

        void OnEnable()
        {
            kitchen.orders.TicketsChanged+=Refresh;
            kitchen.Finished+=Result;
            kitchen.economy.Changed+=Refresh;
        }

        void OnDisable()
        {
            kitchen.orders.TicketsChanged-=Refresh;
            kitchen.Finished-=Result;
            kitchen.economy.Changed-=Refresh;
        }

        void Refresh()
        {
            if (Current==StationType.Prep && kitchen.Draft==null) notice="";
            dirty=true;
        }

#if PHASE3_VALIDATION
        void Update()
        {
            if (Input.GetKeyDown(KeyCode.R))
                UnityEngine.SceneManagement.SceneManager.LoadScene("Restaurant");
        }
#endif

        public void Open(StationType station)
        {
            if (Current.HasValue || Time.timeScale==0) return;
            if (station==StationType.Fryer && !kitchen.economy.Unlocked(kitchen.economy.packs[1]))
            { hud.Notify("Fryer unlocks in shift 2"); return; }
            if (station==StationType.Soda && !kitchen.economy.Unlocked(kitchen.economy.packs[2]))
            { hud.Notify("Soda unlocks in shift 3"); return; }
            if (station==StationType.Prep)
            {
                if (!Phase.Recipes) { hud.Notify("PREP opens in M5"); return; }
                if (kitchen.Active!=null) { hud.Notify("Use "+kitchen.Recipe(kitchen.Active).station); return; }
            }
            else if (station!=StationType.Register)
            {
                if (!Phase.Cooking) { hud.Notify("Cooking opens in M6"); return; }
                if (station!=StationType.Pickup)
                {
                    string error=kitchen.StartCooking(station);
                    if (error!=null) { hud.Notify(error); return; }
                }
            }
            Current=station;
            openedFrame=Time.frameCount;
            player.Blocked=true;
            notice="";
            Render();
        }

        public void Close()
        {
            if (kitchen.Cooking) return;
            kitchen.ClearDraft();
            Current=null;
            player.Blocked=false;
            Hide();
        }

        void Hide()
        {
            if (overlay)
            {
                overlay.gameObject.SetActive(false);
                Destroy(overlay.gameObject);
            }
            overlay=null;
            marker=null;
        }

        void LateUpdate()
        {
            if (!Current.HasValue || Time.timeScale==0) return;
            if (kitchen.Cooking)
            {
                marker.anchoredPosition=new Vector2((kitchen.timing.Progress-.5f)*300,0);
                if (Time.frameCount!=openedFrame && input.InteractPressed) kitchen.StopCooking();
                return;
            }
            if (Current!=StationType.Register && Current!=StationType.Prep && Current!=StationType.Pickup)
            {
                Close();
                return;
            }
            if (dirty) Render();
            if (hint && Time.time>=hintUntil) hint.text="";
        }

        void Render()
        {
            Hide();
            dirty=false;
            overlay=Picture(hud.canvas,"Modal",0,0,640,360,new Color32(7,22,32,158)).rectTransform;
            if (Current==StationType.Register) Shop();
            else if (Current==StationType.Prep) Prep();
            else if (Current==StationType.Pickup) Pickup();
            else Timing();
        }

        void Frame(string title,int width,int height)
        {
            panel=Picture(overlay,title,0,0,width,height,Ink).rectTransform;
            Picture(panel,"Accent",0,height/2-2,width,4,Mint);
            panel.gameObject.AddComponent<PopIn>();
            Label(panel,title,0,height/2-21,width-84,14,Paper);
            if (!kitchen.Cooking)
                ButtonText(panel,"X",width/2-19,height/2-21,24,Close);
        }

        void Hint(string text)
        {
            notice=text;
            hintUntil=Time.time+1.6f;
            if (hint) hint.text=text;
        }

        void Shop()
        {
            var economy=kitchen.economy;
            Frame("SUPPLIES     /     "+economy.Money+" COINS",400,220);
            int y=45;
            foreach (var pack in economy.packs)
            {
                int price=economy.Cost(pack);
                bool unlocked=economy.Unlocked(pack);
                bool affordable=economy.Money>=price;
                Picture(panel,"Pack",0,y,370,42,Slate);
                Picture(panel,"Food",-163,y,26,26,Color.white,pack.icon);
                string contents=string.Join("   ",pack.items.Select(q=>q.ingredient.name+" +"+q.count));
                Label(panel,pack.food+"  /  "+price+" coins",-39,y+8,205,11,Gold);
                Label(panel,contents,-39,y-7,205,10,Paper);
                string buy=unlocked ? "BUY" : "LOCKED";
                if (unlocked && !affordable) buy="NOT ENOUGH MONEY";
                ButtonText(panel,buy,118,y,126,()=>
                {
                    if (economy.Buy(pack)) Hint(pack.food+" pack added");
                },unlocked && affordable);
                y-=48;
            }
            hint=Label(panel,notice,0,-89,360,10,Mint);
        }

        void Prep()
        {
            Frame("PREP ORDER",480,250);
            var accepted=kitchen.orders.Tickets.Where(o=>o.Status==OrderStatus.Accepted).ToArray();
            if (accepted.Length==0) Label(panel,"Take an order at a table first",0,60,350,13,Gold);
            for (int i=0;i<accepted.Length;i++)
            {
                var order=accepted[i];
                bool chosen=kitchen.Draft==order;
                var tab=ActionButton(panel,"T"+order.SeatId,(i-(accepted.Length-1)*.5f)*146,66,138,29,
                    chosen ? Gold : Slate,()=>{ kitchen.Select(order); Hint(""); Refresh(); });
                Picture(tab.transform,"Food",-53,0,20,20,Color.white,order.Customer.Icon);
                Label(tab.transform,"T"+order.SeatId+"  "+kitchen.Recipe(order).displayName,11,0,111,10,chosen ? Ink : Paper);
            }

            if (kitchen.Draft!=null)
            {
                var needs=kitchen.Recipe(kitchen.Draft).items;
                for (int i=0;i<needs.Length;i++)
                {
                    var q=needs[i];
                    int selected=kitchen.Selected(q.ingredient);
                    Color color=selected==q.count ? Mint : Paper;
                    if (kitchen.inventory.Count(q.ingredient)<q.count) color=Coral;
                    Label(panel,q.ingredient.name+"  "+selected+"/"+q.count,(i-(needs.Length-1)*.5f)*108,28,106,12,color);
                }
            }
            else if (accepted.Length>0) Label(panel,"Select a ticket",0,28,200,11,Gold);

            var ingredients=kitchen.inventory.ingredients;
            for (int i=0;i<ingredients.Length;i++)
            {
                var item=ingredients[i];
                int left=kitchen.inventory.Count(item)-kitchen.Selected(item);
                var tile=ActionButton(panel,item.name,(i-3)*64,-16,59,48,Slate,()=>
                {
                    if (!kitchen.Add(item)) { Hint("Wrong ingredient or slot full"); return; }
                    Hint("");
                    Refresh();
                },left>0 && kitchen.Draft!=null);
                Picture(tile.transform,"Ingredient",0,8,19,19,Color.white,item.icon);
                Label(tile.transform,item.name+" "+left,0,-12,58,9,left>0 ? Paper : Coral);
            }
            hint=Label(panel,notice,0,-57,390,10,Coral);
            if (kitchen.Draft!=null && !kitchen.inventory.Has(kitchen.Recipe(kitchen.Draft).items))
            {
                hint.text="Out of stock  /  Buy supplies at REGISTER";
                hintUntil=float.PositiveInfinity;
            }
            ButtonText(panel,"Clear Selection",-99,-94,154,()=>
            {
                kitchen.Draft?.SelectedIngredients.Clear();
                Hint("");
                Refresh();
            },kitchen.Draft!=null);
            ButtonText(panel,"Confirm Ingredients",85,-94,188,()=>
            {
                if (!kitchen.Confirm()) return;
                hud.Notify(Phase.Cooking ? "Use "+kitchen.Recipe(kitchen.Active).station : "Ingredients confirmed");
                Close();
            },kitchen.CanConfirm());
        }

        void Timing()
        {
            Frame(kitchen.Recipe(kitchen.Active).displayName,360,112);
            var timing=kitchen.timing;
            Picture(panel,"Bar",0,0,300,14,Slate);
            float center=300*(timing.center-.5f);
            Picture(panel,"Good",center,0,300*timing.goodWidth,14,Gold);
            Picture(panel,"Perfect",center,0,300*timing.perfectWidth,14,Mint);
            marker=Picture(panel,"Marker",-150,0,4,22,Paper).rectTransform;
            ButtonText(panel,TouchControls.Mobile ? "STOP!" : "E  /  SPACE     STOP!",0,-32,150,kitchen.StopCooking);
        }

        void Result(CookingQuality quality)
        {
            Close();
            hud.Notify(quality+"!   Collect at PICKUP");
        }

        void Pickup()
        {
            Frame("PICKUP SHELF",360,180);
            if (kitchen.ReadyCount==0) Label(panel,"No orders ready",0,-6,240,12,Gold);
            int y=26;
            foreach (var order in kitchen.orders.Tickets)
            {
                if (order.Status!=OrderStatus.Ready) continue;
                Picture(panel,"Meal",-139,y,24,24,Color.white,order.Customer.Icon);
                Label(panel,"T"+order.SeatId+"   "+kitchen.Recipe(order).displayName,-47,y,150,12,Paper);
                ButtonText(panel,"PICK UP",97,y,108,()=>
                {
                    if (!kitchen.orders.PickUp(order)) return;
                    hud.Notify("Deliver to T"+order.SeatId);
                    Close();
                },!kitchen.orders.Carrying);
                y-=39;
            }
        }
    }
}
