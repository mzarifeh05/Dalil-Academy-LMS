
using Core.DTOs;
using Core.Service;
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace Infra.Service
{
    public class CurrencyService(HttpClient http) : ICurrencyService
    {
        private record PairResponse(
            [property: JsonPropertyName("conversion_rate")]
            decimal ConversionRate
        );

        public async Task<ConvertPriceResponseDto> ConvertAsync(
            ConvertPriceRequestDto request)
        {
            var data = await http.GetFromJsonAsync<PairResponse>(
                $"pair/{request.FromCurrency}/{request.ToCurrency}"
            ) ?? throw new HttpRequestException(
                "Empty response from ExchangeRate-API."
            );

            var converted = Math.Round(
                request.Amount * data.ConversionRate,
                2
            );

            return new ConvertPriceResponseDto(
                request.Amount,
                request.FromCurrency,
                converted,
                request.ToCurrency,
                data.ConversionRate
            );
        }
    }
}
