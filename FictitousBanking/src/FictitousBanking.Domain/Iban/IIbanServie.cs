using System;
using System.Collections.Generic;
using System.Text;

namespace FictitousBanking.Domain.Iban;

public interface IIbanServie
{
    Task<string> GenerateIban();
}
