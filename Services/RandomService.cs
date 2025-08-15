using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using ProvaPub.Models;
using ProvaPub.Repository;

namespace ProvaPub.Services
{
    public class RandomService
    {
        private readonly TestDbContext _ctx;

        public RandomService(TestDbContext ctx)
        {
            _ctx = ctx;
        }

        public async Task<int> GetRandom()
        {
            const int maxAttempts = 5;

            for (int attempt = 1; attempt <= maxAttempts; attempt++)
            {
                int number = RandomNumberGenerator.GetInt32(0, 100);

                _ctx.Numbers.Add(new RandomNumber { Number = number });

                try
                {
                    await _ctx.SaveChangesAsync();
                    return number;
                }
                catch (DbUpdateException ex)
                {
                    var msg = ex.InnerException?.Message ?? ex.Message;
                    if (msg.Contains("2601") || msg.Contains("2627") || msg.Contains("IX_Numbers_Number"))
                    {
                        _ctx.ChangeTracker.Clear();
                        continue;
                    }
                    throw;
                }
            }

            throw new InvalidOperationException("Não foi possível gerar um número único após várias tentativas.");
        }
    }
}
