namespace PayementApp.Services
{
    public interface IPaymentProcessor
    {
        string Process(decimal amount);
    }
    public class paypalProcessor : IPaymentProcessor
    {
        public string Process(decimal amount) => $"Paid{amount:C} via paypal";
        
    }
    public class CreditCardProcessor : IPaymentProcessor
    {
        public string Process(decimal amount) => $"Charged{amount:C} to credit card";
    }
    public class CryptoCardProcessor : IPaymentProcessor
    {
        public string Process(decimal amount) => $"Charged{amount:C} to Crypto card";
    }
}
