namespace ProvaPub.Services.Payments
{
    public class PaypalPaymentProcessor : IPaymentProcessor
    {
        public string Method => "paypal";

        public Task ProcessAsync(decimal value, int customerId)
        {
            // Simulação de processamento PayPal
            return Task.CompletedTask;
        }
    }
}
