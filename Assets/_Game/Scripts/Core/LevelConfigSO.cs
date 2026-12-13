using UnityEngine;

namespace KrustyRush
{
    [CreateAssetMenu(menuName = "Krusty Rush/Level")]
    public sealed class LevelConfigSO : ScriptableObject
    {
        [Range(1,4)] public int levelNumber=3;
        [Min(1)] public int timeLimit=80, targetOrders=5;
        public string reward;
        [Min(.1f)] public float supplyCostMultiplier=1, timingSpeedMultiplier=1;
        public bool improvedGrill;
        [Min(0)] public float firstDelay = 2;
        [Min(.1f)] public float spawnInterval = 9;
        [Range(1,3)] public int maxActiveCustomers = 3;
        [Min(1)] public float basePatience = 35;
        public Vector3 recipeWeights = new Vector3(40,35,25);

        public Food ChooseFood()
        {
            float roll = Random.value * (recipeWeights.x + recipeWeights.y + recipeWeights.z);
            if (roll < recipeWeights.x) return Food.Burger;
            if (roll < recipeWeights.x + recipeWeights.y) return Food.Fries;
            if (recipeWeights.z > 0) return Food.Soda;
            return recipeWeights.y > 0 ? Food.Fries : Food.Burger;
        }
    }

    public enum Food { Burger, Fries, Soda }
}
