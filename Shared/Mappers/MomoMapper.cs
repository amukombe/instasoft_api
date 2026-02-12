using Microsoft.AspNetCore.Mvc.RazorPages;
using PaymentsAPI.Shared.Classes;
using PaymentsAPI.Shared.Dtos;
using PaymentsAPI.Shared.Models;

namespace PaymentsAPI.Shared.Mappers
{
    public static class MomoMapper
    {
        public static MomoRequest ToProviderRequest(MomoDto dto)
        {
            return new MomoRequest(
                amount: dto.Amount,
                currency:"",
                externalId: "",
                payer: new Party(
                    _partyIdType: PartyIdType.Msisdn,
                    _partyId: dto.PhoneNumber
                ),
                payerMessage: "MTN Mobile Money Payment of "+dto.Amount.ToString(),
                payeeNote: "MTN Mobile Money Payment of " + dto.Amount.ToString()
            );
        }
    }
}
