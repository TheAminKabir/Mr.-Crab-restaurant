using System.Collections.Generic;
using UnityEngine;

namespace KrustyRush
{
    public sealed class OrderManager : MonoBehaviour
    {
        readonly Dictionary<int,OrderData> byCustomer = new Dictionary<int,OrderData>();
        readonly List<OrderData> tickets = new List<OrderData>(3);
        int nextId = 1;

        public event System.Action TicketsChanged;
        public event System.Action<OrderData> Cancelled;
        public event System.Action<OrderData> Delivered;
        public event System.Action WrongCustomer;
        public OrderData Carried { get; private set; }
        public bool Carrying => Carried != null;
        public IReadOnlyList<OrderData> Tickets => tickets;

        public OrderData ForCustomer(int id) => byCustomer.TryGetValue(id,out var order) ? order : null;

        internal void CreatePending(CustomerController customer)
        {
            if (customer.State != CustomerState.WaitingForOrder || byCustomer.ContainsKey(customer.Id)) return;
            byCustomer.Add(customer.Id,new OrderData(nextId++,customer,Time.time));
        }

        internal void Accept(CustomerController customer)
        {
            var order = ForCustomer(customer.Id);
            if (order == null || order.Customer != customer || order.Status != OrderStatus.WaitingForAcceptance
                || customer.State != CustomerState.WaitingForOrder || tickets.Count >= 3) return;
            order.Status = OrderStatus.Accepted;
            customer.MarkAccepted();
            DinerAudio.Play(Cue.Order);
            tickets.Add(order);
            TicketsChanged?.Invoke();
        }

        internal void Cancel(int id)
        {
            var order = ForCustomer(id);
            if (order == null || order.Status == OrderStatus.Delivered) return;
            byCustomer.Remove(id);
            order.Status = OrderStatus.Cancelled;
            DinerAudio.Play(Cue.Angry);
            if (Carried==order) Carried=null;
            Cancelled?.Invoke(order);
            if (tickets.Remove(order)) TicketsChanged?.Invoke();
        }

        internal bool Transition(OrderData order, OrderStatus from, OrderStatus to)
        {
            if (order==null || order.Status!=from || ForCustomer(order.CustomerId)!=order) return false;
            order.Status=to;
            TicketsChanged?.Invoke();
            return true;
        }

        public bool PickUp(OrderData order)
        {
            if (Carrying || order==null || order.Status!=OrderStatus.Ready || !tickets.Contains(order)) return false;
            Carried=order;
            DinerAudio.Play(Cue.Pickup);
            return Transition(order,OrderStatus.Ready,OrderStatus.Carried);
        }

        internal bool TryDeliver(CustomerController customer)
        {
            var order=Carried;
            if (order==null || order.Status!=OrderStatus.Carried) return false;
            if (customer!=order.Customer || ForCustomer(customer.Id)!=order || customer.State!=CustomerState.WaitingForFood)
            {
                WrongCustomer?.Invoke();
                return false;
            }
            Carried=null;
            order.Status=OrderStatus.Delivered;
            order.DeliveryTime=Time.time;
            byCustomer.Remove(customer.Id);
            tickets.Remove(order);
            customer.Leave(true);
            DinerAudio.Play(Cue.Delivery);
            Delivered?.Invoke(order);
            TicketsChanged?.Invoke();
            return true;
        }
    }
}
