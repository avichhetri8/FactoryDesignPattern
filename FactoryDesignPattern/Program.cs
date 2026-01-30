// See https://aka.ms/new-console-template for more information
using FactoryDesignPattern;
//creating a new object for CreditCardPayment
IPayment payment = PaymentFactory.CreatePayment(PaymentProvider.CreditCard);
payment.ProcessPayment(500);
//creating a object for PayPalPayment
payment = PaymentFactory.CreatePayment(PaymentProvider.PayPal);
payment.ProcessPayment(550);