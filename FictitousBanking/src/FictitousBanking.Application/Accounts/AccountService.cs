using FictitousBanking.Application.Accounts.Models;
using FictitousBanking.Domain.Accounts;
using FictitousBanking.Domain.Accounts.Entities;
using FictitousBanking.Domain.Iban;
using System;
using System.Collections.Generic;
using System.Text;

namespace FictitousBanking.Application.Accounts;

public class AccountService : IAccountService
{
    private IAccountRepository _accountRepository;
    private IIbanServie _ibanService;

    public AccountService(IAccountRepository accountRepository, IIbanServie ibanService)
    {
        _accountRepository = accountRepository;
        _ibanService = ibanService;
    }

    public async Task CreateAccount(AccountCreationModel accountInformation)
    {
        var accountID = Guid.NewGuid().ToString();

        var iban = await _ibanService.GenerateIban();

        var accountEntity = new Account()
        { 
            FirstName = accountInformation.FirstName,
            LastName = accountInformation.LastName,
            Id = accountID,
            Iban = iban
        };

        await _accountRepository.CreateAccount(accountEntity);
    }
}
