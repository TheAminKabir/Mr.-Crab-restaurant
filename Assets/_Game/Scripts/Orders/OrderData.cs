using System.Collections.Generic;

namespace KrustyRush
{
    public enum OrderStatus
    {
        WaitingForAcceptance, Accepted, IngredientsSelected, Cooking, Ready, Carried, Delivered, Cancelled
    }

    public enum CookingQuality { Normal, Good, Perfect }

    public sealed class OrderData
    {
        public int OrderId { get; }
        public int CustomerId { get; }
        public int SeatId { get; }
        public Food Recipe { get; }
        public OrderStatus Status { get; internal set; }
        public CookingQuality? Quality { get; internal set; }
        public Dictionary<string,int> SelectedIngredients { get; } = new Dictionary<string,int>();
        public float CreationTime { get; }
        public float? DeliveryTime { get; internal set; }
        public CustomerController Customer { get; }

        internal OrderData(int id, CustomerController customer, float time)
        {
            OrderId = id;
            Customer = customer;
            CustomerId = customer.Id;
            SeatId = customer.Seat;
            Recipe = customer.Meal;
            CreationTime = time;
            Status = OrderStatus.WaitingForAcceptance;
        }
    }
}
