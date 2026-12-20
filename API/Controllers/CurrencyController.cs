using Core.DTOs;
using Core.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CurrencyController(ICurrencyService currencyService) : ControllerBase
    {
        [HttpPost("convert")]
        public async Task<ActionResult<ConvertPriceResponseDto>> Convert(ConvertPriceRequestDto request)
        {
            return Ok(await currencyService.ConvertAsync(request));
        }
    }
}
