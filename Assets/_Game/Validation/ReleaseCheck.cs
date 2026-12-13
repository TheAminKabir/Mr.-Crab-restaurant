#if SERVICE_TESTS
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace KrustyRush
{
    public sealed class ReleaseCheck : MonoBehaviour
    {
        int count, errors;
        LevelController level;
        bool menus;
        KitchenController Kitchen => level.service.kitchen;
        OrderManager Orders => Kitchen.orders;
        EconomyManager Economy => Kitchen.economy;
        InventoryManager Stock => Kitchen.inventory;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-checkRun")<0) return;
            var runner=new GameObject("Release check");
            DontDestroyOnLoad(runner);
            runner.AddComponent<ReleaseCheck>();
        }

        void Check(string test,bool ok)
        {
            count++;
            if (!ok) errors++;
            Debug.Log((ok?"PASS ":"FAIL ")+test);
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
            var frame=new Texture2D(target.width,target.height,TextureFormat.RGB24,false);
            frame.ReadPixels(new Rect(0,0,target.width,target.height),0,0);
            frame.Apply();
            view.targetTexture=null;
            RenderTexture.active=prior;
            RenderTexture.ReleaseTemporary(target);
            File.WriteAllBytes(Path.Combine(Application.dataPath,"..",name+".png"),frame.EncodeToPNG());
            Destroy(frame);
        }

        void Click(string name)
        {
            var button=FindObjectsByType<Button>(FindObjectsSortMode.None).FirstOrDefault(b=>b.name==name && b.IsInteractable());
            if (!button) { Check("button "+name,false); return; }
            Canvas.ForceUpdateCanvases();
            var pointer=new PointerEventData(EventSystem.current) {
                position=Camera.main.WorldToScreenPoint(button.transform.position)
            };
            var hits=new List<RaycastResult>();
            EventSystem.current.RaycastAll(pointer,hits);
            bool hit=hits.Count>0 && hits[0].gameObject==button.gameObject;
            Check("raycast "+name,hit);
            if (!hit) Debug.Log("Top hit "+(hits.Count>0 ? hits[0].gameObject.name : "none"));
            ExecuteEvents.Execute(button.gameObject,pointer,ExecuteEvents.pointerClickHandler);
        }

        IEnumerator Load(int number)
        {
            yield return null;
            yield return new WaitForSecondsRealtime(.42f);
            level=FindFirstObjectByType<LevelController>();
            Check("loaded shift "+number,level && level.Config.levelNumber==number && level.State==ShiftState.Playing);
            Check("target and clock",level.Config.targetOrders==number+2 && level.Config.timeLimit==50+number*10);
        }

        IEnumerator Menu()
        {
            Capture("Harbor");
            Check("start menu",FindFirstObjectByType<MainMenuUI>()!=null);
            Click("SETTINGS");
            yield return new WaitForSecondsRealtime(.35f);
            Click("MUSIC     ON");
            yield return new WaitForSecondsRealtime(.35f);
            Click("SFX     ON");
            yield return new WaitForSecondsRealtime(.35f);
            Check("independent audio toggles",!DinerAudio.Music && !DinerAudio.Effects);
            Click("MUSIC     OFF");
            yield return new WaitForSecondsRealtime(.35f);
            Click("SFX     OFF");
            yield return new WaitForSecondsRealtime(.35f);
            Click("BACK");
            yield return null;
            Click("PLAY");
        }

        IEnumerator TryTouch()
        {
            var pad=GameObject.Find("Joystick");
            var use=GameObject.Find("Interact");
            Check("touch visibility",level.screen.TouchEnabled==(bool)pad && (bool)pad==(bool)use);
            if (!pad) yield break;
            var pointer=new PointerEventData(EventSystem.current) {pointerId=1};
            pointer.position=Camera.main.WorldToScreenPoint(pad.transform.position+Vector3.right);
            var results=new List<RaycastResult>();
            EventSystem.current.RaycastAll(pointer,results);
            if(results.Count>0) pointer.pointerPressRaycast=results[0];
            Check("stick raycast",results.Count>0 && results[0].gameObject==pad);
            var start=level.service.player.transform.position;
            ExecuteEvents.Execute(pad,pointer,ExecuteEvents.pointerDownHandler);
            yield return new WaitForSecondsRealtime(.22f);
            ExecuteEvents.Execute(pad,pointer,ExecuteEvents.pointerUpHandler);
            Check("touch moved and released",level.service.player.transform.position.x>start.x && level.service.input.Stick==Vector2.zero);
            level.service.player.GetComponent<Rigidbody2D>().position=start;
            yield return new WaitForSecondsRealtime(.15f);
            ExecuteEvents.Execute(use,pointer,ExecuteEvents.pointerDownHandler);
            yield return new WaitForSecondsRealtime(.32f);
            Check("tap opens supplies",level.service.Current==StationType.Register);
            ExecuteEvents.Execute(use,pointer,ExecuteEvents.pointerUpHandler);
            level.service.Close();
        }

        IEnumerator RetryAndPause()
        {
            Check("initial stock",Economy.Money==25 && Stock.Snapshot().SequenceEqual(new[]{2,2,2,0,0,0,0}));
            Check("locks",!Economy.Buy(Economy.packs[1]) && !Economy.Buy(Economy.packs[2]));
            yield return TryTouch();
            yield return new WaitUntil(()=>FindObjectsByType<CustomerController>(FindObjectsSortMode.None).Any(c=>c.Waiting));
            var guest=FindFirstObjectByType<CustomerController>();
            yield return null;
            Capture("Dining");
            Click("Pause");
            float remaining=level.Remaining, patience=guest.Patience;
            yield return new WaitForSecondsRealtime(.4f);
            Check("pause freezes customer and clock",Time.timeScale==0 && remaining==level.Remaining && patience==guest.Patience);
            Capture("Pause");
            Click("RESUME");
            yield return new WaitForSecondsRealtime(.21f);
            Check("resume",Time.timeScale==1 && remaining>level.Remaining);
            Economy.Buy(Economy.packs[0]);
            level.Pause();
            yield return new WaitForSecondsRealtime(.33f);
            Click("RESTART LEVEL");
            yield return new WaitForSecondsRealtime(.33f);
            Click("CANCEL");
            yield return new WaitForSecondsRealtime(.33f);
            Check("restart confirmation",level.State==ShiftState.Paused && Economy.Money==7);
            Click("RESTART LEVEL");
            yield return new WaitForSecondsRealtime(.33f);
            Click("RESTART");
            yield return Load(1);
            Check("restart resets purchase",Economy.Money==25 && Stock.Count(Stock.ingredients[0])==2);
            Time.timeScale=16;
            yield return new WaitUntil(()=>level.State!=ShiftState.Playing);
            yield return new WaitForSecondsRealtime(.45f);
            Check("failure and no stars",level.State==ShiftState.Failed && level.Stats.stars==0 && level.Stats.lost>=1);
            Capture("Failure");
            Click("RETRY");
            yield return Load(1);
            Check("failed attempt restored",Economy.Money==25 && Economy.Lost==0 && Orders.Tickets.Count==0);
        }

        IEnumerator RunShift(int number)
        {
            int target=level.Config.targetOrders;
            if (number==4) Check("final shift modifiers",level.Config.improvedGrill &&
                Economy.packs.Select(Economy.Cost).SequenceEqual(new[]{22,15,11}));
            for (int i=0;i<target;i++)
            {
                Time.timeScale=10;
                CustomerController guest=null;
                while(level.State==ShiftState.Playing && !guest)
                {
                    guest=FindObjectsByType<CustomerController>(FindObjectsSortMode.None)
                        .FirstOrDefault(c=>c.State==CustomerState.WaitingForOrder);
                    yield return null;
                }
                if (!guest || level.State!=ShiftState.Playing) break;
                Time.timeScale=1;
                guest.Interact();
                var order=Orders.ForCustomer(guest.Id);
                var recipe=Kitchen.Recipe(order);
                Check("unlocked food "+recipe.food,recipe.unlockLevel<=number);
                if (!Stock.Has(recipe.items)) Check("restock "+recipe.food,Economy.Buy(Economy.packs[(int)recipe.food]));
                Kitchen.Select(order);
                foreach(var q in recipe.items)
                    for(int n=0;n<q.count;n++) Kitchen.Add(q.ingredient);
                Check("confirmed T"+guest.Seat,Kitchen.Confirm());
                level.service.Open(recipe.station);
                if(number==1 && i==0)
                {
                    yield return new WaitForSecondsRealtime(.37f);
                    float current=Kitchen.timing.Progress;
                    level.Pause();
                    yield return new WaitForSecondsRealtime(.22f);
                    Check("pause cooking",current==Kitchen.timing.Progress && Kitchen.Cooking);
                    level.Resume();
                }
                if(number==4 && i==0)
                {
                    yield return new WaitForSecondsRealtime(.35f);
                    Capture("Cooking");
                }
                while(Kitchen.Cooking && Kitchen.timing.Progress<.74f && level.State==ShiftState.Playing) yield return null;
                Kitchen.StopCooking();
                Check("dish ready",Orders.PickUp(order));
                guest.Interact();
                Check("completed sale "+(i+1),Economy.Served==i+1 && order.Status==OrderStatus.Delivered);
                yield return null;
            }
            yield return new WaitForSecondsRealtime(.5f);
            Check("immediate shift result "+number,level.Stats.served==target && level.Remaining>0 && Time.timeScale==0);
            Capture("Shift"+number);
        }

        IEnumerator Start()
        {
            Application.targetFrameRate=60;
            menus=SceneManager.GetActiveScene().name=="MainMenu";
            yield return new WaitForSecondsRealtime(.85f);
            if (menus) yield return Menu();
            yield return Load(1);
            Check("star thresholds",ShiftStats.Stars(3,3,0,450,85)==3 && ShiftStats.Stars(3,3,1,450,85)==2 &&
                ShiftStats.Stars(3,3,0,359,100)==1 && ShiftStats.Stars(2,3,0,999,100)==0);
            yield return RetryAndPause();
            for(int number=1;number<=4;number++)
            {
                yield return RunShift(number);
                if (level.State==ShiftState.Failed) break;
                if (number==4) break;
                var stock=Stock.Snapshot();
                int cash=Economy.Money;
                for(int i=0;i<stock.Length;i++)
                    if(Stock.ingredients[i].unlockLevel==number+1) stock[i]+=Stock.ingredients[i].unlockBonus;
                Click("NEXT LEVEL");
                yield return Load(number+1);
                Check("opening stock and unlock bonus",stock.SequenceEqual(Stock.Snapshot()) && cash==Economy.Money);
                if(number==1)
                {
                    Economy.Buy(Economy.packs[0]);
                    level.Pause();
                    level.Retry();
                    yield return Load(2);
                    Check("retry cannot duplicate unlock",stock.SequenceEqual(Stock.Snapshot()) && cash==Economy.Money &&
                        GameProgress.Current.Previous.served==3);
                }
            }
            Check("four shifts and 18 orders",level.State==ShiftState.Complete && level.Total.served==18 &&
                level.Total.stars>=4 && level.Total.stars<=12 && level.Total.net==Economy.Money-25);
            if (level.State==ShiftState.Complete)
            {
                Click("PLAY AGAIN");
                yield return Load(1);
                Check("new run",GameProgress.Current.Previous.served==0 && Economy.Money==25 && Stock.Count(Stock.ingredients[3])==0);
                level.Pause();
                yield return new WaitForSecondsRealtime(.36f);
                Click("MAIN MENU");
                yield return new WaitForSecondsRealtime(.55f);
                Check("back to menu",SceneManager.GetActiveScene().name=="MainMenu" && Time.timeScale==1);
            }
            Debug.Log("SERVICE RESULTS "+(count-errors)+"/"+count);
            Application.Quit(errors==0 ? 0 : 1);
        }
    }
}
#endif
