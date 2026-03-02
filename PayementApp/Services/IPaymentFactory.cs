using System.Reflection.Metadata.Ecma335;

namespace PayementApp.Services
{
    public interface IPaymentFactory
    {
        IPaymentProcessor Create(string type);
    }
    public class PaymentFactory : IPaymentFactory
    {
        public IPaymentProcessor Create(string type)
        {
            return type.ToLower() switch
            {
                "paypal" => new paypalProcessor(),
                "card" => new CreditCardProcessor(),
                "crypto" => new CryptoCardProcessor(),
                _  => throw new ArgumentException("Invalid payment type")
            };
        }
    }
}
