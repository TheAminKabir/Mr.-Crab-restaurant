using System;
using UnityEngine;

namespace KrustyRush
{
    public sealed class KitchenController : MonoBehaviour
    {
        public RecipeSO[] recipes;
        public OrderManager orders;
        public InventoryManager inventory;
        public EconomyManager economy;
        public CookingTimingController timing = new CookingTimingController();

        public OrderData Draft { get; private set; }
        public OrderData Active { get; private set; }
        public bool Cooking => Active!=null && Active.Status==OrderStatus.Cooking;
        public event Action<string> Feedback;
        public event Action<Vector3,int> Paid;
        public event Action<CookingQuality> Finished;

        public RecipeSO Recipe(OrderData order) => recipes[(int)order.Recipe];

        void OnEnable()
        {
            orders.Cancelled+=Cancel;
            orders.Delivered+=Serve;
            orders.WrongCustomer+=Reject;
        }

        void OnDisable()
        {
            orders.Cancelled-=Cancel;
            orders.Delivered-=Serve;
            orders.WrongCustomer-=Reject;
        }

        void Reject() => Feedback?.Invoke("Wrong Customer!");

        void Serve(OrderData order)
        {
            int amount=economy.Pay(order,Recipe(order));
            Paid?.Invoke(order.Customer.transform.position,amount);
            Feedback?.Invoke("T"+order.SeatId+" served   +"+amount+" coins");
        }

        void Cancel(OrderData order)
        {
            if (Draft==order) ClearDraft();
            if (Active==order) Active=null;
            if (Phase.Cooking)
            {
                economy.Miss();
                Feedback?.Invoke("T"+order.SeatId+" left");
            }
        }

        public void ClearDraft()
        {
            Draft?.SelectedIngredients.Clear();
            Draft=null;
        }

        public bool Select(OrderData order)
        {
            if (!Phase.Recipes || Active!=null || order==null || order.Status!=OrderStatus.Accepted
                || orders.ForCustomer(order.CustomerId)!=order || Recipe(order).unlockLevel>inventory.level.levelNumber)
                return false;
            ClearDraft();
            Draft=order;
            return true;
        }

        public int Selected(IngredientSO item)
        {
            if (Draft!=null && Draft.SelectedIngredients.TryGetValue(item.id,out int count)) return count;
            return 0;
        }

        public bool Add(IngredientSO item)
        {
            if (Draft==null) return false;
            foreach (var need in Recipe(Draft).items)
            {
                if (need.ingredient!=item) continue;
                int count=Selected(item);
                if (count>=need.count || count>=inventory.Count(item)) return false;
                Draft.SelectedIngredients[item.id]=count+1;
                DinerAudio.Play(Cue.Pick);
                return true;
            }
            return false;
        }

        public bool CanConfirm()
        {
            if (Draft==null || Draft.Status!=OrderStatus.Accepted || Active!=null) return false;
            var items=Recipe(Draft).items;
            if (!inventory.Has(items)) return false;
            foreach (var need in items)
                if (Selected(need.ingredient)!=need.count) return false;
            return true;
        }

        public bool Confirm()
        {
            if (!CanConfirm()) return false;
            Active=Draft;
            Draft=null;
            return orders.Transition(Active,OrderStatus.Accepted,OrderStatus.IngredientsSelected);
        }

        public int ReadyCount
        {
            get
            {
                int count=0;
                foreach (var ticket in orders.Tickets)
                    if (ticket.Status==OrderStatus.Ready) count++;
                return count;
            }
        }

        public string StartCooking(StationType station)
        {
            if (!Phase.Cooking || Active==null) return "Prepare an order at PREP";
            if (Cooking) return "Already cooking";
            var recipe=Recipe(Active);
            if (station!=recipe.station) return "Use "+recipe.station.ToString().ToUpperInvariant();
            if (ReadyCount>=3) return "Shelf full";
            if (!inventory.TryConsume(recipe.items)) return "Out of stock";
            timing.Begin(recipe,inventory.level);
            DinerAudio.Play(Cue.Fire);
            orders.Transition(Active,OrderStatus.IngredientsSelected,OrderStatus.Cooking);
            return null;
        }

        void Update()
        {
            if (Cooking && timing.Advance(Time.deltaTime)) Complete(CookingQuality.Normal);
        }

        public void StopCooking()
        {
            if (Cooking && Time.timeScale>0) Complete(timing.Grade(timing.Progress));
        }

        void Complete(CookingQuality quality)
        {
            var order=Active;
            Active=null;
            order.Quality=quality;
            DinerAudio.Play(quality==CookingQuality.Perfect ? Cue.Perfect :
                quality==CookingQuality.Good ? Cue.Good : Cue.Normal);
            orders.Transition(order,OrderStatus.Cooking,OrderStatus.Ready);
            Finished?.Invoke(quality);
        }
    }
}
