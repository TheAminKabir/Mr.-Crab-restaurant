using UnityEngine;

namespace KrustyRush
{
    public sealed class EconomyManager : MonoBehaviour
    {
        public SupplyPackSO[] packs;
        public InventoryManager inventory;
        [SerializeField] int startingMoney=25;
        [SerializeField] int lostMoney=5, lostScore=50, basePoints=100;
        [SerializeField] int[] tips={0,1,3}, qualityPoints={0,15,30}, qualitySatisfaction={0,5,10};
        [SerializeField] int[] speedPoints={-20,10,20,30}, satisfaction={45,65,80,90};
        [SerializeField] float late=.20f, medium=.50f, fast=.75f;
        int totalSatisfaction;

        public int Money { get; private set; }
        public int Revenue { get; private set; }
        public int Expenses { get; private set; }
        public int Served { get; private set; }
        public int Lost { get; private set; }
        public int Score { get; private set; }
        int openingBalance;
        public int NetChange => Money-openingBalance;
        public float Satisfaction => Served+Lost==0 ? 0 : (float)totalSatisfaction/(Served+Lost);
        public event System.Action Changed;

        void Awake() => Money=openingBalance=GameProgress.Current.Cash ?? startingMoney;

        public int Cost(SupplyPackSO pack) => Mathf.CeilToInt(pack.cost*inventory.level.supplyCostMultiplier);
        public bool Unlocked(SupplyPackSO pack) => inventory.level.levelNumber>=pack.unlockLevel;

        public bool Buy(SupplyPackSO pack)
        {
            if (!pack || !Unlocked(pack) || System.Array.IndexOf(packs,pack)<0) return false;
            int price=Cost(pack);
            if (price<=0 || Money<price) return false;
            Money-=price;
            Expenses+=price;
            inventory.Restock(pack);
            Changed?.Invoke();
            return true;
        }

        internal void Miss()
        {
            Lost++;
            Score-=lostScore;
            Money=Mathf.Max(0,Money-lostMoney);
            Changed?.Invoke();
        }

        public (int coins,int points,int rating) Calculate(RecipeSO recipe,CookingQuality quality,float ratio)
        {
            int band=ratio>fast ? 3 : ratio>medium ? 2 : ratio>late ? 1 : 0;
            int grade=(int)quality;
            return (recipe.price+(band==0 ? 0 : tips[grade]),
                basePoints+qualityPoints[grade]+speedPoints[band],
                Mathf.Clamp(satisfaction[band]+qualitySatisfaction[grade],0,100));
        }

        internal int Pay(OrderData order,RecipeSO recipe)
        {
            var sale=Calculate(recipe,order.Quality.Value,order.Customer.Ratio);
            Served++;
            Money+=sale.coins;
            Revenue+=sale.coins;
            Score+=sale.points;
            totalSatisfaction+=sale.rating;
            Changed?.Invoke();
            return sale.coins;
        }
    }
}
