using FCamara.CommissionCalculator.Constants;
using FCamara.CommissionCalculator.Models;
using FCamara.CommissionCalculator.Services;
using Microsoft.AspNetCore.Routing;
using NUnit.Framework;

namespace FCamara.CommissionCalculator.Tests
{
    [TestFixture]
    public class CommissionCalculationServiceTests
    {
        private CommissionCalculationService _service;

        [SetUp]
        public void SetUp()
        {
            _service = new CommissionCalculationService();
        }

        [Test]
        public void Calculate_ReturnsCorrectCommissions_ForValidInput()
        {
            var request = new CommissionCalculationRequest
            {
                LocalSalesCount = 10,
                ForeignSalesCount = 5,
                AverageSaleAmount = 100m
            };

            var result = _service.Calculate(request);

            var expectedFCamara =
                CommissionsConstants.LocalCommissionRate * request.LocalSalesCount * request.AverageSaleAmount +
                CommissionsConstants.ForeignCommissionRate * request.ForeignSalesCount * request.AverageSaleAmount;

            var expectedCompetitor =
                CommissionsConstants.CompetitorLocalCommissionRate * request.LocalSalesCount * request.AverageSaleAmount +
                CommissionsConstants.CompetitorForeignCommissionRate * request.ForeignSalesCount * request.AverageSaleAmount;

            Assert.(result);
            Assert.AreEqual(decimal.Round(expectedFCamara, 2), result.FCamaraCommissionAmount);
            Assert.AreEqual(decimal.Round(expectedCompetitor, 2), result.CompetitorCommissionAmount);
        }

        [Test]
        public void Calculate_ReturnsNull_ForNullRequest()
        {
            var result = _service.Calculate(null);
            Assert.IsNull(result);
        }

        [TestCase(0, 5, 100)]
        [TestCase(10, 0, 100)]
        [TestCase(10, 5, 0)]
        public void Calculate_ReturnsNull_ForInvalidInput(int localSales, int foreignSales, decimal avgSale)
        {
            var request = new CommissionCalculationRequest
            {
                LocalSalesCount = localSales,
                ForeignSalesCount = foreignSales,
                AverageSaleAmount = avgSale
            };

            var result = _service.Calculate(request);
            Assert.IsNull(result);
        }
    }
}