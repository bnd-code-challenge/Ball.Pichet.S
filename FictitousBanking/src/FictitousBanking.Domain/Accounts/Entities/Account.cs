using System;
using System.Collections.Generic;
using System.Text;

namespace FictitousBanking.Domain.Accounts.Entities;

public class Account
{
    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? Id { get; set; }

    public string? Iban { get; set; }
}
