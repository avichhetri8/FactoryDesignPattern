namespace FactoryDesignPattern
{
    public class PayPalPayment : IPayment
    {
        public void ProcessPayment(decimal amount)
        {
            Console.WriteLine($"PayPal payment processed. Amount: {amount}");
        }
    }
}
