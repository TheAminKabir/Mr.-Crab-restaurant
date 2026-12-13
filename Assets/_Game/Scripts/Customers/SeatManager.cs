using UnityEngine;

namespace KrustyRush
{
    public sealed class SeatManager : MonoBehaviour
    {
        [SerializeField] Transform[] routes;
        readonly int[] owners = new int[3];

        public int Owner(int seat) => owners[seat-1];

        public int Reserve(int customer)
        {
            if (customer <= 0 || System.Array.IndexOf(owners,customer) >= 0) return 0;
            int index = System.Array.IndexOf(owners,0);
            if (index < 0) return 0;
            owners[index] = customer;
            return index + 1;
        }

        public Transform Route(int seat) => routes[seat-1];

        public void Release(int seat, int customer)
        {
            if (Owner(seat) == customer) owners[seat-1] = 0;
        }
    }
}
