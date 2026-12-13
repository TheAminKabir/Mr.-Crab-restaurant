using UnityEngine;

namespace KrustyRush
{
    public struct ShiftStats
    {
        public int served, lost, score, revenue, expenses, net, stars;
        public float satisfaction;

        public ShiftStats(EconomyManager economy,int target)
        {
            served=economy.Served;
            lost=economy.Lost;
            score=economy.Score;
            revenue=economy.Revenue;
            expenses=economy.Expenses;
            net=economy.NetChange;
            satisfaction=economy.Satisfaction;
            stars=Stars(served,target,lost,score,satisfaction);
        }

        public static int Stars(int count,int target,int misses,int points,float rating)
        {
            if (count<target) return 0;
            if (rating>=85 && misses==0 && points>=150*target) return 3;
            return rating>=70 && points>=120*target ? 2 : 1;
        }

        public ShiftStats Including(ShiftStats other)
        {
            int a=served+lost, b=other.served+other.lost;
            return new ShiftStats {
                served=served+other.served, lost=lost+other.lost, score=score+other.score,
                revenue=revenue+other.revenue, expenses=expenses+other.expenses,
                net=net+other.net, stars=stars+other.stars,
                satisfaction=(satisfaction*a+other.satisfaction*b)/Mathf.Max(1,a+b)
            };
        }
    }

    // Only completed shifts are committed. A retry reloads the same opening balance.
    public sealed class GameProgress
    {
        public static GameProgress Current { get; private set; } = new GameProgress();
        public int Index { get; private set; }
        public int? Cash { get; private set; }
        public int[] Stock { get; private set; }
        public ShiftStats Previous { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Reset() => Current=new GameProgress();

        public void Advance(ShiftStats stats,EconomyManager economy)
        {
            var inventory=economy.inventory;
            var saved=inventory.Snapshot();
            int next=Index+2;
            for(int i=0;i<saved.Length;i++)
                if(inventory.ingredients[i].unlockLevel==next)
                    saved[i]+=inventory.ingredients[i].unlockBonus;
            Previous=Previous.Including(stats);
            Stock=saved;
            Cash=economy.Money;
            Index++;
        }
    }
}
