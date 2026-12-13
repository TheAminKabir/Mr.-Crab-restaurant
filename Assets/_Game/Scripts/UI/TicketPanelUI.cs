using UnityEngine;
using UnityEngine.UI;

namespace KrustyRush
{
    public sealed class TicketPanelUI : MonoBehaviour
    {
        [System.Serializable]
        sealed class Slot
        {
            public GameObject panel;
            public Text title;
            public Image icon;
            public Image remaining;
        }

        [SerializeField] OrderManager orders;
        [SerializeField] Slot[] slots;

        void OnEnable()
        {
            orders.TicketsChanged += Refresh;
            Refresh();
        }

        void OnDisable() => orders.TicketsChanged -= Refresh;

        void Refresh()
        {
            for (int i=0; i<slots.Length; i++)
            {
                var slot = slots[i];
                bool occupied = i < orders.Tickets.Count;
                slot.panel.SetActive(occupied);
                if (!occupied) continue;
                var order = orders.Tickets[i];
                string state = order.Status==OrderStatus.IngredientsSelected ? "Prepped" : order.Status.ToString();
                slot.title.text = $"T{order.SeatId}   {state}";
                slot.icon.sprite = order.Customer.Icon;
            }
        }

        void LateUpdate()
        {
            for (int i=0; i<orders.Tickets.Count; i++)
            {
                float ratio = orders.Tickets[i].Customer.Ratio;
                slots[i].remaining.fillAmount = ratio;
                slots[i].remaining.color = CustomerView.PatienceColor(ratio);
            }
        }
    }
}
