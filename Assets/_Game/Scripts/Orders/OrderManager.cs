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
            tickets.Add(order);
            TicketsChanged?.Invoke();
        }

        internal void Cancel(int id)
        {
            var order = ForCustomer(id);
            if (order == null || order.Status == OrderStatus.Delivered) return;
            byCustomer.Remove(id);
            order.Status = OrderStatus.Cancelled;
            if (tickets.Remove(order)) TicketsChanged?.Invoke();
        }
    }
}
