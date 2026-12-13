using UnityEngine;

namespace KrustyRush
{
    public sealed class HarborEffects : MonoBehaviour
    {
        public Sprite bubble;
        public KitchenController kitchen;
        readonly SpriteRenderer[] motes=new SpriteRenderer[26];
        readonly SpriteRenderer[] sparks=new SpriteRenderer[12];
        float burst=-10;
        Vector3 source;
        Transform player;

        void Start()
        {
            player=FindFirstObjectByType<PlayerController>().transform;
            for(int i=0;i<motes.Length;i++) motes[i]=Particle("Foam",i<20 ? 1 : 350);
            for(int i=0;i<sparks.Length;i++) sparks[i]=Particle("Spark",380);
            kitchen.Finished+=Celebrate;
            kitchen.Paid+=Payment;
        }

        SpriteRenderer Particle(string label,int order)
        {
            var sprite=new GameObject(label).AddComponent<SpriteRenderer>();
            sprite.transform.SetParent(transform);
            sprite.sprite=bubble;
            sprite.sortingOrder=order;
            return sprite;
        }

        void OnDestroy()
        {
            kitchen.Finished-=Celebrate;
            kitchen.Paid-=Payment;
        }
        void Celebrate(CookingQuality quality)
        {
            burst=Time.time;
            source=player.position;
            foreach(var p in sparks) p.color=quality==CookingQuality.Perfect ? CounterUI.Gold : CounterUI.Mint;
        }
        void Payment(Vector3 position,int coins) => Celebrate(CookingQuality.Perfect);

        void Update()
        {
            float t=Time.time;
            for(int i=0;i<motes.Length;i++)
            {
                var p=motes[i];
                bool steam=i>=20;
                float age=Mathf.Repeat(i*.319f+t*(steam ? .65f : .23f),1);
                float x=steam ? 560+(i%3-1)*6 : 74+(i*59)%208;
                float y=steam ? (i<23 ? 62 : 151) : 69;
                p.transform.position=new Vector3(x-320+Mathf.Sin(t*3+i)*2,180-y+age*21,0)/16;
                p.transform.localScale=Vector3.one*(.13f+.17f*age);
                p.color=new Color(1,1,1,Mathf.Sin(age*Mathf.PI)*(steam ? .56f:.92f));
            }
            float elapsed=t-burst;
            for(int i=0;i<sparks.Length;i++)
            {
                var p=sparks[i];
                p.enabled=elapsed<.55f;
                if (!p.enabled) continue;
                float angle=i*Mathf.PI/6;
                p.transform.position=source+new Vector3(Mathf.Cos(angle),Mathf.Sin(angle),0)*elapsed*3+
                    Vector3.up*(1+elapsed*2-elapsed*elapsed*4);
                p.transform.localScale=Vector3.one*(.42f-.7f*elapsed);
            }
        }
    }
}
