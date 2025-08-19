using FCamara.CommissionCalculator.Constants;
using FCamara.CommissionCalculator.Models;

namespace FCamara.CommissionCalculator.Services
{
    public class CommissionCalculationService : ICommissionCalculationService
    {
        public CommissionCalculationResponse Calculate(CommissionCalculationRequest request)
        {
            if (request == null || request.AverageSaleAmount <= 0 || request.ForeignSalesCount <= 0 ||
                request.LocalSalesCount <= 0)
            {
                return null;
            }

            decimal totalCamaraCommission =
                CalculateCommission(CommissionsConstants.LocalCommissionRate, request.LocalSalesCount,
                    request.AverageSaleAmount) + CalculateCommission(CommissionsConstants.ForeignCommissionRate,
                    request.ForeignSalesCount, request.AverageSaleAmount);

            decimal totalCompetitorCommission =
                CalculateCommission(CommissionsConstants.CompetitorLocalCommissionRate, request.LocalSalesCount,
                    request.AverageSaleAmount) + CalculateCommission(CommissionsConstants.CompetitorForeignCommissionRate,
                    request.ForeignSalesCount, request.AverageSaleAmount);

            return new CommissionCalculationResponse
            {
                FCamaraCommissionAmount = Math.Round(totalCamaraCommission, 2),
                CompetitorCommissionAmount = Math.Round(totalCompetitorCommission, 2)
            };
        }

        decimal CalculateCommission(decimal commissionRate, int salesCount, decimal saleAmount)
        {
            return commissionRate * salesCount * saleAmount;
        }
    }
}