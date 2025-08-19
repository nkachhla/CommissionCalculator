using FCamara.CommissionCalculator.Models;

namespace FCamara.CommissionCalculator.Services
{
    public interface ICommissionCalculationService
    {
        CommissionCalculationResponse Calculate(CommissionCalculationRequest request);
    }
}