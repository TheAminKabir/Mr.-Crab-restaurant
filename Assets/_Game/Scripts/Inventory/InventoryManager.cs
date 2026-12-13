using System.Collections.Generic;
using UnityEngine;

namespace KrustyRush
{
    public sealed class InventoryManager : MonoBehaviour
    {
        public IngredientSO[] ingredients;
        public LevelConfigSO level;
        readonly Dictionary<IngredientSO,int> stock = new Dictionary<IngredientSO,int>();
        public event System.Action Changed;

        void Awake()
        {
            int[] saved=GameProgress.Current.Stock;
            for(int i=0;i<ingredients.Length;i++)
            {
                var item=ingredients[i];
                int bonus = level.levelNumber >= item.unlockLevel && Phase.Recipes ? item.unlockBonus : 0;
                stock.Add(item,saved==null ? item.startingCount+bonus : saved[i]);
            }
        }

        public int Count(IngredientSO item) => stock[item];

        public int[] Snapshot() => System.Array.ConvertAll(ingredients,Count);

        public void Restore(int[] saved)
        {
            if (saved.Length != ingredients.Length || System.Array.Exists(saved,n => n < 0))
                throw new System.ArgumentException("Invalid inventory snapshot");
            for (int i=0; i<ingredients.Length; i++) stock[ingredients[i]]=saved[i];
            Changed?.Invoke();
        }

        public bool Has(Quantity[] items)
        {
            for (int i=0; i<items.Length; i++)
            {
                var item=items[i];
                if (item.count<=0 || !stock.TryGetValue(item.ingredient,out int available)) return false;
                for (int j=0; j<i; j++)
                    if (items[j].ingredient==item.ingredient) available-=items[j].count;
                if (available < item.count) return false;
            }
            return true;
        }

        public bool TryConsume(Quantity[] items)
        {
            if (!Has(items)) return false;
            foreach (var item in items) stock[item.ingredient]-=item.count;
            Changed?.Invoke();
            return true;
        }

        internal void Restock(SupplyPackSO pack)
        {
            foreach (var item in pack.items) stock[item.ingredient]+=item.count;
            Changed?.Invoke();
        }
    }
}
