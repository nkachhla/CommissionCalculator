using FCamara.CommissionCalculator.Models;
using FCamara.CommissionCalculator.Services;
using Microsoft.AspNetCore.Mvc;

namespace FCamara.CommissionCalculator.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CommisionController : ControllerBase
    {
        private readonly ICommissionCalculationService _commissionCalculationService;

        public CommisionController(ICommissionCalculationService commissionCalculationService)
        {
            _commissionCalculationService = commissionCalculationService;
        }

        [ProducesResponseType(typeof(CommissionCalculationResponse), 200)]
        [HttpPost]
        public IActionResult Calculate(CommissionCalculationRequest calculationRequest)
        {
            var result = _commissionCalculationService.Calculate(calculationRequest);
            return Ok(result);
        }
    }
}
