using System.Security.Cryptography.X509Certificates;

namespace OmarAlbalkhi_ECommerce.Models
{
    public class Book
    {
        public string Title { get; set; }  
        public double Price { get; set; }  

        public  Book ( string title , double price)
        {
            Title = title;
            if (!TryChangePrice(price))
                throw new ArgumentOutOfRangeException();

        }

        public bool TryChangePrice(double price)
        {
            if (price < 0) return false; 
            Price = price;
            return false;
        }

    }
}
