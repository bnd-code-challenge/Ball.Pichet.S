using FictitousBanking.Domain.Iban;
using System;
using System.Collections.Generic;
using System.Text;

namespace FictitousBanking.Infrastructure.Iban;

public class IbanService : IIbanServie
{
    Task<string> IIbanServie.GenerateIban()
    {
        // return mocked iban
        return Task.FromResult("NL17UWHQ8876857260");
    }
}
