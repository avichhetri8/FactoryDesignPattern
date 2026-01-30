namespace FactoryDesignPattern
{
    public static class PaymentFactory
    {
        public static IPayment CreatePayment(PaymentProvider paymentType)
        {
            return paymentType switch
            {
                PaymentProvider.CreditCard => new CreditCardPayment(),
                PaymentProvider.PayPal => new PayPalPayment(),
                _ => throw new ArgumentException("Invalid payment type")
            };
        }
    }

}
