namespace MilkTeaWebsite.Models
{
    public class CartItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ImagePath { get; set; }
        public string Size { get; set; }
        public string SugarLevel { get; set; }
        public string IceLevel { get; set; }
        public string Topping { get; set; }
        public int Price { get; set; }
        public int Quantity { get; set; }

        public int Subtotal
        {
            get { return Price * Quantity; }
        }
    }
}
