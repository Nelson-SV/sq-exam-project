using FoodDelivery.Service.Models;

namespace FoodDelivery.Api.Dtos;

public record QuoteDto(int Subtotal, int BaseFee, int ExpressSurcharge, int Total)
{
    public QuoteDto(Quote quote) : this(quote.Subtotal, quote.BaseFee, quote.ExpressSurcharge, quote.Total) { }
}
