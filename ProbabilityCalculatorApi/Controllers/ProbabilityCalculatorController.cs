using Microsoft.AspNetCore.Mvc;
using ProbabilityCalculator.Models;

namespace ProbabilityCalculator.Controllers
{
    [ApiController]
    [Route("probabilitycalculator")]
    public class ProbabilityCalculatorController : ControllerBase
    {
        private readonly IProbabilityService _probabilityService;
        private readonly ILogService _logService;

        public ProbabilityCalculatorController(
            IProbabilityService probabilityService,
            ILogService logService)
        {
            _probabilityService = probabilityService;
            _logService = logService;
        }

        [HttpPost]
        [Route("")]
        public IActionResult Calculate([FromBody] ProbabilityChecker request)
        {
            try
            {
                var result = _probabilityService.CalculateProbability(
                    request.FirstProbability,
                    request.SecondProbability,
                    request.Type
                );

                _logService.LogProbability(
                    request.FirstProbability,
                    request.SecondProbability,
                    request.Type,
                    result
                );

                return Ok(new
                {
                    status = StatusCodes.Status200OK,
                    data = new
                    {
                        ProbabilityResult = result
                    }
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    status = StatusCodes.Status400BadRequest,
                    errors = new
                    {
                        Message = new[] { ex.Message }
                    }
                });
            }
        }
    }
}