using UnityEngine;

namespace KrustyRush
{
    public sealed class CustomerView : MonoBehaviour
    {
        [SerializeField] SpriteRenderer actor, foodIcon, bar;
        [SerializeField] GameObject bubble, meter;
        [SerializeField] Sprite[] guests, meals;
        public Sprite Icon => foodIcon.sprite;

        public void Setup(int type, Food meal)
        {
            actor.sprite = guests[type];
            foodIcon.sprite = meals[(int)meal];
        }

        public static Color PatienceColor(float ratio)
        {
            if (ratio > .6f) return new Color32(59,223,148,255);
            if (ratio >= .25f) return new Color32(255,195,53,255);
            return new Color32(255,74,87,255);
        }

        public void Refresh(CustomerController customer)
        {
            Vector3 p = customer.transform.position;
            int y = Mathf.RoundToInt(p.y*16);
            transform.position = new Vector3(Mathf.Round(p.x*16)/16,y/16f,0);
            float phase=Time.time*(customer.Waiting ? 3f : 12f)+customer.Id;
            float bounce=customer.Waiting ? Mathf.Sin(phase)*.5f : Mathf.Abs(Mathf.Sin(phase))*2;
            actor.transform.localPosition=Vector3.up*(Mathf.Round(bounce)/16);
            bubble.transform.localPosition=Vector3.up*((36+Mathf.Round(Mathf.Sin(phase)))/16);
            actor.sortingOrder = 192-y;
            bubble.SetActive(customer.State == CustomerState.WaitingForOrder);
            meter.SetActive(customer.Waiting);
            if (!customer.Waiting) return;
            int length = Mathf.CeilToInt(28*customer.Ratio);
            bar.transform.localScale = new Vector3(length,3,1);
            bar.transform.localPosition = new Vector3((length-28)/32f,0,0);
            bar.color = PatienceColor(customer.Ratio);
        }
    }
}
