using FictitousBanking.Domain.Accounts.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace FictitousBanking.Domain.Accounts;

public interface IAccountRepository
{
    Task CreateAccount(Account account);
}
