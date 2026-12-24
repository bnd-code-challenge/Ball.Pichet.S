using FictitousBanking.Application.Accounts.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace FictitousBanking.Application.Accounts;

public interface IAccountService
{
    Task CreateAccount(AccountCreationModel accountInformation);
}
