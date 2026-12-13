#if PHASE3_VALIDATION
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace KrustyRush
{
    public sealed class PhaseThreeCheck : MonoBehaviour
    {
        ServiceUI ui;
        KitchenController kitchen;
        OrderManager orders;
        InventoryManager inventory;
        EconomyManager economy;
        CustomerSpawner spawner;
        SeatManager seats;
        Rigidbody2D body;
        PlayerInputReader input;
        int passed, total;
        string Stage => "M"+Phase.Number;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-validateM"+Phase.Number)>=0)
                new GameObject("Service checks").AddComponent<PhaseThreeCheck>();
        }

        void Check(string name,bool ok)
        {
            total++;
            if (ok) passed++;
            Debug.Log((ok?"PASS ":"FAIL ")+name);
        }

        void Capture(string name)
        {
            Canvas.ForceUpdateCanvases();
            var view=Camera.main;
            var target=RenderTexture.GetTemporary(view.pixelWidth,view.pixelHeight,24);
            var prior=RenderTexture.active;
            view.targetTexture=target;
            view.Render();
            RenderTexture.active=target;
            var image=new Texture2D(target.width,target.height,TextureFormat.RGB24,false);
            image.ReadPixels(new Rect(0,0,target.width,target.height),0,0);
            image.Apply();
            view.targetTexture=null;
            RenderTexture.active=prior;
            RenderTexture.ReleaseTemporary(target);
            File.WriteAllBytes(Path.Combine(Application.dataPath,"..",Stage+"-"+name+".png"),image.EncodeToPNG());
            Destroy(image);
        }

        IEnumerator Press()
        {
            input.ReadControls(false,false,false,false,true);
            yield return null;
            input.ReadControls(false,false,false,false,false);
            yield return null;
        }

        IEnumerator Interact(Vector2 point)
        {
            body.position=point;
            Physics2D.SyncTransforms();
            yield return new WaitForFixedUpdate();
            yield return null;
            yield return Press();
        }

        StationPlaceholder Station(StationType kind) =>
            FindObjectsByType<StationPlaceholder>(FindObjectsSortMode.None).First(s=>s.kind==kind);

        Button ButtonNamed(string name) =>
            ui.hud.canvas.GetComponentsInChildren<Button>().FirstOrDefault(b=>b.name==name);

        IEnumerator Click(string name)
        {
            yield return null;
            Canvas.ForceUpdateCanvases();
            var button=ButtonNamed(name);
            if (!button || !button.interactable)
            {
                Check("enabled "+name,false);
                yield break;
            }
            var pointer=new PointerEventData(EventSystem.current) {
                position=Camera.main.WorldToScreenPoint(button.transform.position)
            };
            var hits=new List<RaycastResult>();
            EventSystem.current.RaycastAll(pointer,hits);
            bool reached=hits.Count>0 && hits[0].gameObject==button.gameObject;
            Check("click target "+name,reached);
            if (reached) ExecuteEvents.Execute(button.gameObject,pointer,ExecuteEvents.pointerClickHandler);
            yield return null;
        }

        IEnumerator Walk(int x,int y)
        {
            var target=new Vector2((x-320)/16f,(180-y)/16f);
            float deadline=Time.time+5;
            while (Time.time<deadline)
            {
                Vector2 delta=target-body.position;
                if (delta.magnitude<.15f) break;
                input.ReadControls(delta.x<-.09f,delta.x>.09f,delta.y>.09f,delta.y<-.09f,false);
                yield return new WaitForFixedUpdate();
            }
            input.ReadControls(false,false,false,false,false);
            yield return new WaitForFixedUpdate();
            Check("walk to "+x+","+y,Vector2.Distance(target,body.position)<.3f);
        }

        IEnumerator Shop()
        {
            Check("initial stock and money",economy.Money==25 && inventory.Snapshot().Take(3).All(n=>n==2));
            var original=inventory.level;
            var testLevel=Instantiate(original);
            inventory.level=testLevel;
            testLevel.supplyCostMultiplier=1.2f;
            Check("level four rounding",economy.packs.Select(economy.Cost).SequenceEqual(new[]{22,15,11}));
            testLevel.levelNumber=1;
            Check("locked pack",!economy.Buy(economy.packs[1]) && economy.Money==25);
            inventory.level=original;
            Destroy(testLevel);
            var snap=inventory.Snapshot();
            var bun=inventory.ingredients[0];
            Check("atomic shortfall",!inventory.TryConsume(new[]{
                new Quantity{ingredient=bun,count=1},new Quantity{ingredient=bun,count=2}
            }) && inventory.Count(bun)==2);
            Check("consume",inventory.TryConsume(kitchen.recipes[0].items) && inventory.Count(bun)==1);
            inventory.Restore(snap);
            Check("snapshot",inventory.Snapshot().SequenceEqual(snap));
            yield return Interact(Station(StationType.Register).InteractionPoint);
            Check("register modal",ui.Current==StationType.Register && ui.player.Blocked);
            Vector2 start=body.position;
            input.ReadControls(false,true,false,false,false);
            yield return new WaitForSeconds(.1f);
            input.ReadControls(false,false,false,false,false);
            Check("modal movement lock",Vector2.Distance(body.position,start)<.01f);
            Capture("shop");
            yield return Click("BUY");
            Check("pack and expense",economy.Money==7 && economy.Expenses==18 && inventory.Snapshot().Take(3).All(n=>n==5));
            Check("insufficient funds",!economy.Buy(economy.packs[0]) && economy.Money==7 && inventory.Count(bun)==5);
            Check("disabled buy",ButtonNamed("NOT ENOUGH MONEY") && !ButtonNamed("NOT ENOUGH MONEY").interactable);
            Check("cash HUD",ui.hud.canvas.GetComponentsInChildren<Text>().Any(t=>t.text=="7 COINS"));
            yield return Click("X");
            Check("modal released",!ui.Current.HasValue && !ui.player.Blocked);
        }

        IEnumerator Prep()
        {
            Time.timeScale=4;
            yield return new WaitUntil(()=>orders.ForCustomer(seats.Owner(1))!=null);
            Time.timeScale=1;
            var ticket=orders.ForCustomer(seats.Owner(1));
            Check("pending cannot prepare",!kitchen.Select(ticket));
            yield return Interact(ticket.Customer.InteractionPoint);
            Check("accept from table",ticket.Status==OrderStatus.Accepted);
            float start=Time.time;
            yield return Walk(170,160);
            yield return Walk(170,274);
            yield return Walk(404,274);
            yield return Walk(404,96);
            yield return Walk(440,96);
            Debug.Log("T1 to PREP game seconds: "+(Time.time-start));
            yield return Press();
            Check("prep panel",ui.Current==StationType.Prep);
            yield return Click("T1");
            var recipe=kitchen.Recipe(ticket);
            var wrong=inventory.ingredients.First(i=>!recipe.items.Any(q=>q.ingredient==i));
            Check("wrong ingredient",!kitchen.Add(wrong) && ticket.SelectedIngredients.Count==0);
            var snap=inventory.Snapshot();
            var shortfall=(int[])snap.Clone();
            shortfall[System.Array.IndexOf(inventory.ingredients,recipe.items[0].ingredient)]=0;
            inventory.Restore(shortfall);
            Check("shortfall prevents confirm",!kitchen.CanConfirm() && !kitchen.Add(recipe.items[0].ingredient));
            inventory.Restore(snap);
            yield return Click(recipe.items[0].ingredient.name);
            yield return Click("Clear Selection");
            Check("clear selection",ticket.SelectedIngredients.Count==0 && !ButtonNamed("Confirm Ingredients").interactable);
            foreach(var item in recipe.items)
                for(int i=0;i<item.count;i++) yield return Click(item.ingredient.name);
            Capture("prep");
            yield return Click("Confirm Ingredients");
            Check("confirm keeps inventory",ticket.Status==OrderStatus.IngredientsSelected &&
                inventory.Snapshot().SequenceEqual(snap) && !ui.Current.HasValue);
            Check("single prep",kitchen.Active==ticket && !kitchen.Select(ticket));
        }

        IEnumerator Serve()
        {
            var ticket=kitchen.Active;
            if (ticket==null) { Check("missing active order",false); yield break; }
            var recipe=kitchen.Recipe(ticket);
            var item=recipe.items[0];
            int stock=inventory.Count(item.ingredient);
            var wrong=recipe.station==StationType.Grill ? StationType.Fryer : StationType.Grill;
            yield return Interact(Station(wrong).InteractionPoint);
            Check("wrong appliance",!kitchen.Cooking && inventory.Count(item.ingredient)==stock);
            yield return Interact(Station(recipe.station).InteractionPoint);
            Check("deduct once",kitchen.Cooking && kitchen.StartCooking(recipe.station)!=null &&
                inventory.Count(item.ingredient)==stock-item.count);
            Time.timeScale=0;
            float freeze=kitchen.timing.Progress;
            yield return new WaitForSecondsRealtime(.18f);
            Check("pause timing",freeze==kitchen.timing.Progress);
            Capture("timing");
            Time.timeScale=.5f;
            yield return new WaitUntil(()=>kitchen.timing.Progress>=.75f || !kitchen.Cooking);
            yield return Press();
            Time.timeScale=1;
            Check("perfect stop",ticket.Quality==CookingQuality.Perfect && ticket.Status==OrderStatus.Ready);
            Capture("quality");
            yield return Interact(Station(StationType.Pickup).InteractionPoint);
            Capture("shelf");
            yield return Click("PICK UP");
            Check("one carried",orders.Carried==ticket && !orders.PickUp(ticket));
            yield return new WaitUntil(()=>orders.ForCustomer(seats.Owner(2))!=null);
            yield return Interact(orders.ForCustomer(seats.Owner(2)).Customer.InteractionPoint);
            Check("wrong recipient keeps dish",orders.Carried==ticket && economy.Revenue==0);
            Capture("carry");
            int before=economy.Money;
            yield return Interact(ticket.Customer.InteractionPoint);
            Check("served",ticket.Status==OrderStatus.Delivered && !orders.Carrying && seats.Owner(1)==0 &&
                ticket.Customer.State==CustomerState.LeavingHappy);
            Check("single payment",!orders.TryDeliver(ticket.Customer) && economy.Served==1 &&
                economy.Money==before+economy.Revenue && economy.Revenue==recipe.price+3);
            Capture("paid");
            Check("late boundary",economy.Calculate(kitchen.recipes[0],CookingQuality.Perfect,.2f)==(15,110,55));
            Check("fast perfect",economy.Calculate(kitchen.recipes[0],CookingQuality.Perfect,.8f)==(18,160,100));
            Check("good and normal",kitchen.timing.Grade(.65f)==CookingQuality.Good &&
                kitchen.timing.Grade(.2f)==CookingQuality.Normal);
        }

        IEnumerator Cancellations()
        {
            spawner.enabled=false;
            foreach(var guest in FindObjectsByType<CustomerController>(FindObjectsSortMode.None))
            {
                if (guest.State==CustomerState.LeavingHappy) continue;
                yield return new WaitUntil(()=>guest.Waiting);
                guest.Leave(false);
            }
            int[] supplies=Enumerable.Repeat(30,7).ToArray();
            inventory.Restore(supplies);
            Time.timeScale=5;
            for (int i=0;i<5;i++)
            {
                int id=100+i;
                int seat=seats.Reserve(id);
                var guest=Instantiate(spawner.TestPrefab);
                guest.Initialize(id,seats,seat,orders,0,(Food)(i%3),40);
                yield return new WaitUntil(()=>guest.Waiting);
                guest.Interact();
                var order=orders.ForCustomer(id);
                var recipe=kitchen.Recipe(order);
                kitchen.Select(order);
                foreach(var q in recipe.items)
                    for (int n=0;n<q.count;n++) kitchen.Add(q.ingredient);
                if (i>=1) kitchen.Confirm();
                int before=inventory.Count(recipe.items[0].ingredient);
                if (i>=2) ui.Open(recipe.station);
                if (i>=3)
                {
                    yield return new WaitUntil(()=>!kitchen.Cooking);
                    Check("timeout produces Normal "+recipe.food,order.Quality==CookingQuality.Normal);
                }
                if (i==4) orders.PickUp(order);
                var state=order.Status;
                int lost=economy.Lost;
                int money=economy.Money;
                guest.Leave(false);
                guest.Leave(false);
                yield return null;
                Check("cancel from "+state+" case "+i,orders.ForCustomer(id)==null && kitchen.Active==null &&
                    kitchen.Draft==null && !orders.Carrying && kitchen.ReadyCount==0 && !ui.Current.HasValue &&
                    economy.Lost==lost+1 && economy.Money==Mathf.Max(0,money-5) &&
                    inventory.Count(recipe.items[0].ingredient)==before-(i>=2 ? recipe.items[0].count : 0));
            }
        }

        IEnumerator Start()
        {
            Application.targetFrameRate=60;
            ui=FindFirstObjectByType<ServiceUI>();
            kitchen=ui.kitchen;
            inventory=kitchen.inventory;
            economy=kitchen.economy;
            orders=kitchen.orders;
            spawner=FindFirstObjectByType<CustomerSpawner>();
            seats=FindFirstObjectByType<SeatManager>();
            body=ui.player.GetComponent<Rigidbody2D>();
            input=ui.input;
            input.enabled=false;
            yield return new WaitForSeconds(.35f);
            yield return Shop();
            if (Phase.Recipes) yield return Prep();
            if (Phase.Cooking)
            {
                yield return Serve();
                yield return Cancellations();
            }
            Debug.Log(Stage+" RESULTS "+passed+"/"+total);
            Application.Quit(passed==total ? 0 : 1);
        }
    }
}
#endif
