using UnityEngine;
using UnityEngine.UI;
using static KrustyRush.CounterUI;

namespace KrustyRush
{
    public sealed class ShiftUI : MonoBehaviour
    {
        public LevelController level;
        public Sprite star;
        public bool Ready { get; private set; }
        RectTransform panel, play;
        Text clock;
        int previous=-1;
        public bool TouchEnabled { get; private set; }

        void Start()
        {
            play=Box(transform,"In shift",0,0,640,360);
            Label(play,"SHIFT  "+level.Config.levelNumber,-101,164,68,11,Mint);
            clock=Label(play,"",-35,164,62,14,Paper);
            var pause=ActionButton(play,"Pause",298,164,31,24,Gold,level.Pause);
            foreach (int side in new[]{-1,1}) Picture(pause.transform,"Bar",side*3,0,3,11,Ink);
            TouchEnabled=TouchControls.Mobile;
            if (TouchEnabled) TouchControls.Create(play,level.service);
            Ready=true;
            Update();
        }

        void Update()
        {
            if (!Ready || level.State!=ShiftState.Playing) return;
            int seconds=Mathf.CeilToInt(level.Remaining);
            if (seconds!=previous)
            {
                if (seconds<=10 && seconds>0) DinerAudio.Play(Cue.Tick);
                previous=seconds;
                clock.text=$"{seconds/60}:{seconds%60:00}";
            }
            if (seconds<=10) clock.color=Color.Lerp(Coral,Gold,Mathf.PingPong(Time.time*3,1));
        }

        public void HidePanel()
        {
            if (panel)
            {
                panel.gameObject.SetActive(false);
                Destroy(panel.gameObject);
            }
            play.gameObject.SetActive(true);
        }

        RectTransform Open(string title,int width,int height)
        {
            HidePanel();
            play.gameObject.SetActive(false);
            panel=MenuUI.Scrim(transform);
            return MenuUI.Card(panel,title,width,height);
        }

        public void ShowPause()
        {
            var card=Open("SHIFT PAUSED",260,236);
            MenuUI.Choice(card,"RESUME",0,40,198,Gold,level.Resume);
            MenuUI.Choice(card,"RESTART LEVEL",0,1,198,Mint,ConfirmRestart);
            MenuUI.Choice(card,"SETTINGS",0,-38,198,Mint,Settings);
            MenuUI.Choice(card,"MAIN MENU",0,-77,198,Paper,level.ReturnToMenu);
        }

        void ConfirmRestart()
        {
            var card=Open("RESTART THIS SHIFT?",314,155);
            Label(card,"Progress in this shift will be lost.",0,2,290,11,Paper);
            MenuUI.Choice(card,"CANCEL",-71,-40,127,Paper,ShowPause);
            MenuUI.Choice(card,"RESTART",71,-40,127,Coral,level.Retry);
        }

        void Settings() => MenuUI.Settings(Open("SETTINGS",270,211),Settings,ShowPause);

        public void ShowResults()
        {
            bool final=level.State==ShiftState.Complete;
            bool failed=level.State==ShiftState.Failed;
            var stats=final ? level.Total : level.Stats;
            string title=final ? "FINAL RESULTS" : "SHIFT "+level.Config.levelNumber+(failed ? "  FAILED" : "  COMPLETE");
            var card=Open(title,458,302);
            DinerAudio.Play(failed ? Cue.Fail : Cue.Win);
            if(!failed) StartCoroutine(Celebrate(card));
            if(final)
            {
                var grill=Box(card,"Golden Grill",110,85,42,36);
                foreach(int s in new[]{-1,1})
                {
                    Picture(grill,"Handle",s*17,4,7,3,Gold);
                    Picture(grill,"Leg",s*8,-8,3,10,Gold);
                }
                Picture(grill,"Base",0,-14,26,4,Gold);
                Picture(grill,"Bowl",0,1,26,9,Gold);
                Picture(grill,"Rim",0,6,30,3,Paper);
                for(int x=-8;x<=8;x+=4) Picture(grill,"Grate",x,1,2,4,Ink);
                Picture(grill,"Flame",0,13,9,9,Coral,star);
                grill.gameObject.AddComponent<PopIn>().delay=.5f;
            }
            for (int i=0;i<3;i++)
            {
                var badge=Picture(card,"Star",(i-1)*35,85,29,29,i<level.Stats.stars ? Gold : Slate,star);
                if (i<level.Stats.stars) badge.gameObject.AddComponent<PopIn>().delay=.14f+i*.12f;
            }
            Row(card,"Served",stats.served.ToString(),"Lost",stats.lost.ToString(),52);
            Row(card,"Revenue",stats.revenue.ToString(),"Supplies",stats.expenses.ToString(),29);
            Row(card,"Net change",stats.net.ToString(),"Rating",stats.satisfaction.ToString("0.#")+"%",6);
            Row(card,"Score",stats.score.ToString(),final ? "Total stars" : "Goal",
                final ? stats.stars+" / 12" : level.Config.targetOrders.ToString(),-17);
            string reward=failed ? "Time is up. Try this shift again." : level.Config.reward;
            Label(card,reward,0,-52,435,13,Gold);
            if (final)
                Label(card,"Shift 4    /    "+level.Stats.served+" served    /    "+level.Stats.score+" points",0,-75,400,10,Mint);
            if (!failed && !final)
            {
                MenuUI.Choice(card,"NEXT LEVEL",-138,-106,130,Gold,level.Next);
                MenuUI.Choice(card,"RETRY",0,-106,121,Mint,level.Retry);
                MenuUI.Choice(card,"MAIN MENU",138,-106,130,Paper,level.ReturnToMenu);
            }
            else
            {
                if (final) MenuUI.Choice(card,"PLAY AGAIN",-85,-106,152,Gold,MainMenuUI.Play);
                else MenuUI.Choice(card,"RETRY",-85,-106,152,Gold,level.Retry);
                MenuUI.Choice(card,"MAIN MENU",85,-106,152,Paper,level.ReturnToMenu);
            }
        }

        static System.Collections.IEnumerator Celebrate(RectTransform card)
        {
            var bits=new RectTransform[32];
            var colors=new[]{Gold,Mint,Coral,Paper};
            for(int i=0;i<bits.Length;i++)
                bits[i]=Picture(card,"Confetti",0,0,3,6,colors[(i+i/4)%4]).rectTransform;
            for(float t=0;t<1.6f && card;t+=Time.unscaledDeltaTime)
            {
                for(int i=0;i<bits.Length;i++)
                {
                    float a=Mathf.Max(0,t-(i%7)*.07f);
                    bits[i].anchoredPosition=new Vector2((i%2==0?1:-1)*(218+(i*29%126-70)*a),35+(i*37%160+220)*a-370*a*a);
                    bits[i].localRotation=Quaternion.Euler(0,0,i*38+a*490);
                    bits[i].localScale=Vector3.one*Mathf.Clamp01((1.15f-a)*4);
                }
                yield return null;
            }
            foreach(var bit in bits) if(bit) Destroy(bit.gameObject);
        }

        static void Row(Transform card,string a,string b,string c,string d,int y)
        {
            Picture(card,"Row",0,y,404,21,Slate);
            Label(card,a,-142,y,116,11,Paper);
            Label(card,b,-44,y,74,12,Mint);
            Label(card,c,61,y,106,11,Paper);
            Label(card,d,158,y,78,12,Mint);
        }
    }
}
