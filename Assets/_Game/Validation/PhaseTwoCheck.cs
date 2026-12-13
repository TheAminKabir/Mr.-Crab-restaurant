#if M2_VALIDATION || M3_VALIDATION
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

namespace KrustyRush
{
    public sealed class PhaseTwoCheck : MonoBehaviour
    {
#if M3_VALIDATION
        const string Stage = "M3";
#else
        const string Stage = "M2";
#endif
        int passed;
        int total;
        SeatManager seats;
        CustomerSpawner spawner;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void StartChecks()
        {
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-validate"+Stage) >= 0)
                new GameObject("PhaseTwoCheck").AddComponent<PhaseTwoCheck>();
        }

        void Check(string name,bool ok)
        {
            total++;
            if (ok) passed++;
            Debug.Log((ok ? "PASS " : "FAIL ")+name);
        }

        CustomerController At(int seat)
        {
            foreach(var customer in FindObjectsByType<CustomerController>(FindObjectsSortMode.None))
                if(customer.Id == seats.Owner(seat)) return customer;
            return null;
        }

        void Capture(string name)
        {
            var camera = Camera.main;
            var target = RenderTexture.GetTemporary(camera.pixelWidth,camera.pixelHeight,24);
            var prior = RenderTexture.active;
            camera.targetTexture = target;
            camera.Render();
            RenderTexture.active = target;
            var image = new Texture2D(target.width,target.height,TextureFormat.RGB24,false);
            image.ReadPixels(new Rect(0,0,target.width,target.height),0,0);
            image.Apply();
            camera.targetTexture = null;
            RenderTexture.active = prior;
            RenderTexture.ReleaseTemporary(target);
            File.WriteAllBytes(Path.Combine(Application.dataPath,"..",name+".png"),image.EncodeToPNG());
            Destroy(image);
        }

#if M3_VALIDATION
        OrderManager orders;
        OrderData middle;
        Transform panel;

        IEnumerator TestOrders()
        {
            orders=FindFirstObjectByType<OrderManager>();
            panel=FindFirstObjectByType<TicketPanelUI>().transform;
            var input=FindFirstObjectByType<PlayerInputReader>();
            var body=input.GetComponent<Rigidbody2D>();
            var prompt=FindFirstObjectByType<InteractionPrompt>().GetComponent<Text>();
            input.enabled=false;
            Check("pending orders hidden",orders.Tickets.Count==0 && !panel.GetChild(0).gameObject.activeSelf);
            int count=0;
            foreach(int seat in new[]{3,1,2})
            {
                var customer=At(seat);
                var order=orders.ForCustomer(customer.Id);
                Check("pending T"+seat,order.Status==OrderStatus.WaitingForAcceptance && order.Recipe==customer.Meal);
                body.position=customer.InteractionPoint;
                yield return new WaitForFixedUpdate();
                // PlayerInteractor resolves the prompt in LateUpdate after physics.
                float deadline=Time.realtimeSinceStartup+2;
                do
                {
                    yield return null;
                }
                while (!prompt.text.Contains("Take Order") && Time.realtimeSinceStartup<deadline);
                Check("customer prompt T"+seat,prompt.text.Contains("Take Order"));
                float patience=customer.Patience;
                input.ReadControls(false,false,false,false,true);
                yield return null;
                yield return null;
                input.ReadControls(false,false,false,false,false);
                customer.Interact();
                Check("single acceptance T"+seat,orders.Tickets.Count==count+1 &&
                    orders.Tickets[count]==order && order.CustomerId==customer.Id &&
                    order.SeatId==seat && order.Status==OrderStatus.Accepted);
                Check("patience continues T"+seat,customer.State==CustomerState.WaitingForFood &&
                    !customer.transform.Find("Visual/Bubble").gameObject.activeSelf && customer.Patience<patience);
                var slot=panel.GetChild(count++);
                Check("HUD T"+seat,slot.gameObject.activeSelf && slot.Find("Order").GetComponent<Text>().text=="T"+seat+"   Accepted"
                    && slot.Find("Food").GetComponent<Image>().sprite==customer.Icon
                    && Mathf.Abs(slot.Find("Track/Patience").GetComponent<Image>().fillAmount-customer.Ratio)<.05f);
            }
            middle=orders.Tickets[1];
            yield return null;
            Capture("M3-tickets");
        }

        void CheckCancellation(int id)
        {
            Check("cancelled order removed",middle.Status==OrderStatus.Cancelled && orders.ForCustomer(id)==null);
            var next=orders.ForCustomer(At(1).Id);
            Check("new order on reused seat",next.OrderId!=middle.OrderId && next.Status==OrderStatus.WaitingForAcceptance);
            Check("remaining tickets compacted",orders.Tickets.Count>0 && orders.Tickets.Count<3 && orders.Tickets[0].SeatId==3
                && !panel.GetChild(orders.Tickets.Count).gameObject.activeSelf);
        }
#endif

        IEnumerator Start()
        {
            Application.targetFrameRate=60;
            Time.timeScale=4;
            seats=FindFirstObjectByType<SeatManager>();
            spawner=FindFirstObjectByType<CustomerSpawner>();
            yield return new WaitForSeconds(1);
            Check("initial delay",spawner.ActiveCount==0);
            yield return new WaitUntil(()=>At(1)!=null);
            float first=Time.time;
            var original=At(1);
            int oldId=original.Id;
            Check("entry delay at least two seconds",first>=2);
            Check("entrance and reservation",original.transform.position==seats.Route(1).GetChild(0).position);
            yield return new WaitForSeconds(1);
            Check("walking without patience loss",!original.Waiting && original.Patience==original.Duration);
            yield return new WaitUntil(()=>At(2)!=null);
            Check("spawn interval",Mathf.Abs(Time.time-first-9)<.4f);
            yield return new WaitUntil(()=>At(3)!=null && At(3).Waiting);
            yield return null;
            Check("cap and exclusive reservations",spawner.ActiveCount==3 && seats.Reserve(999)==0);
            for (int i=1;i<=3;i++)
            {
                var c=At(i);
                Check("seat "+i,c.Waiting && c.transform.position==seats.Route(i).GetChild(4).position);
                Check("bubble and meter "+i,c.transform.Find("Visual/Bubble").gameObject.activeSelf &&
                    c.transform.Find("Visual/Patience").gameObject.activeSelf);
                float factor=new[]{1.15f,1f,.85f}[c.Archetype];
                Check("patience "+i,Mathf.Approximately(c.Duration,35*factor) && c.Patience<c.Duration);
            }
            Check("color boundaries",CustomerView.PatienceColor(.60f)==CustomerView.PatienceColor(.25f)
                && CustomerView.PatienceColor(.61f)!=CustomerView.PatienceColor(.60f)
                && CustomerView.PatienceColor(.24f)!=CustomerView.PatienceColor(.25f));
            float before=original.Patience;
            Time.timeScale=0;
            yield return new WaitForSecondsRealtime(.2f);
            Check("pause",before==original.Patience && spawner.ActiveCount==3);
            Capture(Stage+"-seats");
            Time.timeScale=1;
#if M3_VALIDATION
            yield return TestOrders();
#endif
            Time.timeScale=5;
            yield return new WaitUntil(()=>original.State==CustomerState.LeavingAngry);
            Check("release at departure",seats.Owner(1)==0 && original.Patience==0);
#if M3_VALIDATION
            Check("middle ticket removed at departure",orders.Tickets.Count==2 && orders.Tickets[0].SeatId==3 &&
                orders.Tickets[1].SeatId==2 && panel.GetChild(1).Find("Order").GetComponent<Text>().text=="T2   Accepted");
#endif
            yield return new WaitUntil(()=>!original || original.transform.position.x==seats.Route(1).GetChild(0).position.x);
            Check("reverse route reaches entrance lane",original && original.transform.position.y>seats.Route(1).GetChild(4).position.y);
            yield return new WaitUntil(()=>!original);
            Check("reverse route exit",spawner.ActiveCount<=3);
            yield return new WaitUntil(()=>At(1)!=null && At(1).Waiting);
            int replacement=At(1).Id;
            seats.Release(1,oldId);
            Check("stale release cannot eject replacement",replacement!=oldId && seats.Owner(1)==replacement);
#if M3_VALIDATION
            CheckCancellation(oldId);
#endif
            Debug.Log(Stage+" RESULTS "+passed+"/"+total);
            Application.Quit(passed==total ? 0 : 1);
        }
    }
}
#endif
