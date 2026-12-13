using UnityEngine;

namespace KrustyRush
{
    public sealed class CustomerSpawner : MonoBehaviour
    {
        [SerializeField] CustomerController prefab;
        [SerializeField] Transform customersRuntime;
        [SerializeField] LevelConfigSO config;
        [SerializeField] SeatManager seats;
        [SerializeField] OrderManager orders;
        [SerializeField] float[] patienceFactors = { 1.15f, 1f, .85f };
        int nextId = 1;
        float nextSpawn;
        public int ActiveCount { get; private set; }
        public void Configure(LevelConfigSO level) => config=level;
#if PHASE3_VALIDATION
        internal CustomerController TestPrefab => prefab;
#endif

        void Start()
        {
#if M2_VALIDATION
            // The standalone seating demo stops before order acceptance.
            orders = null;
#endif
            nextSpawn = Time.time + config.firstDelay;
        }

        void Update()
        {
            if (Time.deltaTime <= 0) return;
            if (Time.time < nextSpawn || ActiveCount >= config.maxActiveCustomers) return;
            int seat = seats.Reserve(nextId);
            if (seat == 0) return;

            int type = Random.Range(0,patienceFactors.Length);
            var customer = Instantiate(prefab,customersRuntime);
            DinerAudio.Play(Cue.Door);
            customer.Initialize(nextId++, seats, seat, orders, type, config.ChooseFood(),
                config.basePatience * patienceFactors[type]);
            customer.Exited += OnExit;
            ActiveCount++;
            nextSpawn = Time.time + config.spawnInterval;
        }

        void OnExit() => ActiveCount--;
    }
}
