using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProvaPub.Services;

namespace ProvaPub.Tests
{
    public class TestClock : IClock
    {
        private readonly DateTime _utcNow;
        public TestClock(DateTime utcNow) => _utcNow = utcNow;

        public DateTime UtcNow => _utcNow;

        public DateTime ToBrazil(DateTime utc)
        {
            var tz = TimeZoneInfo.FindSystemTimeZoneById("E. South America Standard Time");
            return TimeZoneInfo.ConvertTimeFromUtc(utc, tz);
        }
    }
}
