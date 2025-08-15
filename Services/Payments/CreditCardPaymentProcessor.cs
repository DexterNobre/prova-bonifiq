namespace ProvaPub.Services.Payments
{
    public class CreditCardPaymentProcessor : IPaymentProcessor
    {
        public string Method => "creditcard";

        public Task ProcessAsync(decimal value, int customerId)
        {
            // Simulação de processamento Cartão
            return Task.CompletedTask;
        }
    }
}
