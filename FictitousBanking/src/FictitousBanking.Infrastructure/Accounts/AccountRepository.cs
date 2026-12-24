using FictitousBanking.Domain.Accounts;
using FictitousBanking.Domain.Accounts.Entities;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Text;

namespace FictitousBanking.Infrastructure.Accounts;

public class AccountRepository : IAccountRepository
{
    private readonly Dictionary<string,Account> _repo;

    public AccountRepository()
    { 
        _repo = new Dictionary<string,Account>();
    }

    public Task CreateAccount(Account account)
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(account.Id);

        _ = _repo.TryAdd(account.Id, account);

        return Task.CompletedTask;
    }
}
