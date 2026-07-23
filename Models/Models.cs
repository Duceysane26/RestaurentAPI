namespace ResturantA.Models
{

        public class Response
        {
            public bool Status { get; set; }
            public string Message { get; set; }
            public object Data { get; set; }
        }

    public class User
    {
        public int UserId { get; set; }
        public string? FullName { get; set; }
        public string Username { get; set; }
        public string? Password { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public int RoleId { get; set; }
        public string? RoleName { get; set; }
        public bool IsActive { get; set; }
    }

    public class Category
        {
            public int CategoryId { get; set; }
            public string CategoryName { get; set; }
            public string Description { get; set; }
            public bool IsActive { get; set; }
        }

    public class MenuItem
    {
        public int MenuItemId { get; set; }
        public int CategoryId { get; set; }
        public string? CategoryName { get; set; }  // ? ku dar
        public string ItemName { get; set; }
        public string? Description { get; set; }   // ? ku dar
        public decimal Price { get; set; }
        public bool IsAvailable { get; set; }
    }

    public class RestaurantTable
        {
            public int TableId { get; set; }
            public int TableNumber { get; set; }
            public int Capacity { get; set; }
            public string Location { get; set; }
            public string Status { get; set; }
        }

        public class Order
        {
            public int OrderId { get; set; }
            public int TableId { get; set; }
            public int WaiterId { get; set; }
            public string? Status { get; set; }
            public string Notes { get; set; }
            public string? OrderDate { get; set; }
            public List<OrderDetail>? Items { get; set; }
        }

        public class OrderDetail
        {
            public int OrderDetailId { get; set; }
            public int OrderId { get; set; }
            public int MenuItemId { get; set; }
            public string ?ItemName { get; set; }
            public int Quantity { get; set; }
            public decimal UnitPrice { get; set; }
            public decimal SubTotal { get; set; }
            public string Notes { get; set; }
        }

        public class Bill
        {
            public int BillId { get; set; }
            public int OrderId { get; set; }
            public int CashierId { get; set; }
            public decimal SubTotal { get; set; }
            public decimal TaxRate { get; set; }
            public decimal TaxAmount { get; set; }
            public decimal DiscountAmount { get; set; }
            public decimal TotalAmount { get; set; }
            public string PaymentMethod { get; set; }
            public bool IsPaid { get; set; }
        }
    }


