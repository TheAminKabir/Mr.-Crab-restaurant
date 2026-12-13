using UnityEngine;

namespace KrustyRush
{
    [CreateAssetMenu(menuName="Krusty Rush/Supply Pack")]
    public sealed class SupplyPackSO : ScriptableObject
    {
        public Food food;
        public Sprite icon;
        [Min(1)] public int cost;
        [Range(1,3)] public int unlockLevel;
        public Quantity[] items;
    }
}
