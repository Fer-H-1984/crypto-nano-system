using Microsoft.AspNetCore.Mvc;
using CryptoNanoSystem.Backend.Services;

namespace CryptoNanoSystem.Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PortfolioController : ControllerBase
    {
        private readonly IPortfolioService _service;

        public PortfolioController(IPortfolioService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetPortfolio()
        {
            var result = await _service.GetPortfolioAsync();
            return Ok(result);
        }
    }
}
