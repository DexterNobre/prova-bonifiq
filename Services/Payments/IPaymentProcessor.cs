namespace ProvaPub.Services.Payments
{
    public interface IPaymentProcessor
    {
        string Method { get; } // "pix", "creditcard", "paypal"
        Task ProcessAsync(decimal value, int customerId);
    }
}
