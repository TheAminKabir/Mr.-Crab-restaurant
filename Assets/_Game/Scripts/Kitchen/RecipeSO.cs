using UnityEngine;

namespace KrustyRush
{
    public enum StationType { Register, Prep, Grill, Fryer, Soda, Pickup }

    [CreateAssetMenu(menuName="Krusty Rush/Recipe")]
    public sealed class RecipeSO : ScriptableObject
    {
        public Food food;
        public string displayName;
        public Sprite icon;
        public StationType station;
        public Quantity[] items;
        [Min(.1f)] public float duration;
        [Min(1)] public int price;
        [Range(1,3)] public int unlockLevel;
    }
}
