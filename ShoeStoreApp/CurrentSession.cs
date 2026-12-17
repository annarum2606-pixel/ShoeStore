using System.Collections.Generic;
using ShoeStoreLibrary.Models;

namespace ShoeStoreApp
{
    public class CartItem
    {
        public int StockItemId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal SizeValue { get; set; }
        public int Amount { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice => Amount * UnitPrice;
    }

    public static class CurrentSession
    {
        public static User? CurrentUser { get; set; }
        public static List<CartItem> CurrentOrderItems { get; set; } = [];

        public static string FullName
        {
            get
            {
                if (CurrentUser is null)
                    return "Гость (неавторизованный пользователь)";
                
                return $"{CurrentUser.SecondName} {CurrentUser.FirstName} {CurrentUser.MiddleName}".Trim();
            }
        }

        public static bool IsAuthorized => CurrentUser is not null;
    }
}
