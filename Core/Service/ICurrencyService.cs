using Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Service
{
    public interface ICurrencyService
    {
        Task<ConvertPriceResponseDto> ConvertAsync(ConvertPriceRequestDto request);
    }
}
