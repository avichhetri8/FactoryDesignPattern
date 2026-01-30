namespace FactoryDesignPattern
{
    public class CreditCardPayment : IPayment
    {
        public void ProcessPayment(decimal amount)
        {
            Console.WriteLine($"Credit Card payment processed. Amount: {amount}");
        }
    }
}
