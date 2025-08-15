namespace ProvaPub.Services.Payments
{
    public class PixPaymentProcessor : IPaymentProcessor
    {
        public string Method => "pix";

        public Task ProcessAsync(decimal value, int customerId)
        {
            // Simulação de processamento PIX
            return Task.CompletedTask;
        }
    }
}
