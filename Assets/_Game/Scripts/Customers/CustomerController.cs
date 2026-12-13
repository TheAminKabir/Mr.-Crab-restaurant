using UnityEngine;

namespace KrustyRush
{
    public enum CustomerState { Entering, WalkingToSeat, WaitingForOrder, WaitingForFood, LeavingAngry }

    public sealed class CustomerController : MonoBehaviour, IInteractable
    {
        [SerializeField] float walkSpeed = 3f;
        [SerializeField] CustomerView view;
        SeatManager seats;
        OrderManager orders;
        CircleCollider2D interaction;
        Transform route;
        int waypoint;

        public event System.Action Exited;
        public int Id { get; private set; }
        public int Seat { get; private set; }
        public int Archetype { get; private set; }
        public Food Meal { get; private set; }
        public CustomerState State { get; private set; }
        public float Patience { get; private set; }
        public float Duration { get; private set; }
        public float Ratio => Patience / Duration;
        public bool Waiting => State == CustomerState.WaitingForOrder || State == CustomerState.WaitingForFood;

        public Sprite Icon => view.Icon;
        public Vector2 InteractionPoint => transform.TransformPoint(interaction.offset);
        public string Prompt => "Take Order";
        public bool CanInteract => orders && State == CustomerState.WaitingForOrder;

        public void Interact()
        {
            if (CanInteract) orders.Accept(this);
        }

        internal void MarkAccepted()
        {
            State = CustomerState.WaitingForFood;
            interaction.enabled = false;
        }

        public void Initialize(int id, SeatManager manager, int seat, OrderManager orderManager, int type, Food food, float duration)
        {
            orders = orderManager;
            interaction = GetComponent<CircleCollider2D>();
            Id = id;
            Seat = seat;
            seats = manager;
            route = seats.Route(seat);
            transform.position = route.GetChild(0).position;
            Archetype = type;
            Meal = food;
            Duration = Patience = duration;
            view.Setup(type,food);
        }

        void Update()
        {
            if (Time.deltaTime <= 0) return;
            if (Waiting)
            {
                Patience = Mathf.Max(0,Patience-Time.deltaTime);
                if (Patience == 0) Leave();
                return;
            }

            if (State == CustomerState.Entering)
            {
                State = CustomerState.WalkingToSeat;
                waypoint = 1;
            }
            Vector3 destination = route.GetChild(waypoint).position;
            transform.position = Vector3.MoveTowards(transform.position,destination,walkSpeed*Time.deltaTime);
            if (transform.position != destination) return;
            if (State == CustomerState.LeavingAngry)
            {
                if (waypoint == 0)
                {
                    Exited?.Invoke();
                    Destroy(gameObject);
                }
                else waypoint--;
            }
            else if (waypoint == route.childCount-1)
            {
                State = CustomerState.WaitingForOrder;
                if (orders)
                {
                    orders.CreatePending(this);
                    interaction.enabled = true;
                }
            }
            else waypoint++;
        }

        void Leave()
        {
            State = CustomerState.LeavingAngry;
            seats.Release(Seat,Id);
            interaction.enabled = false;
            if (orders) orders.Cancel(Id);
            waypoint = route.childCount-2;
        }

        void LateUpdate() => view.Refresh(this);
    }
}
