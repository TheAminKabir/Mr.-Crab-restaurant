using UnityEngine;

namespace KrustyRush
{
    [CreateAssetMenu(menuName="Krusty Rush/Ingredient")]
    public sealed class IngredientSO : ScriptableObject
    {
        public string id;
        public Sprite icon;
        [Min(0)] public int startingCount;
        [Min(0)] public int unlockBonus;
        [Range(1,3)] public int unlockLevel;
    }

    [System.Serializable]
    public struct Quantity
    {
        public IngredientSO ingredient;
        [Min(1)] public int count;
    }
}
