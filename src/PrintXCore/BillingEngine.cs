using System;

namespace PrintXCore
{
    public static class BillingEngine
    {
        public static decimal CalculateCost(int pages, decimal ratePerPage)
        {
            if (pages < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(pages));
            }

            if (ratePerPage < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(ratePerPage));
            }

            return decimal.Round(pages * ratePerPage, 2, MidpointRounding.AwayFromZero);
        }
    }
}
