using FictitiousBanking.Api.Accounts.Dtos;
using FictitousBanking.Application.Accounts;
using FictitousBanking.Application.Accounts.Models;
using Microsoft.AspNetCore.Mvc;

namespace FictitiousBanking.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class AccountController : ControllerBase
{
    private IAccountService _accountService;

    public AccountController(IAccountService accountService)
    {
        _accountService = accountService;
    }

    [HttpPost(Name = "CreateAccount")]
    public async Task<IActionResult> Create(AccountCreationDto account)
    {
        var creationRequest = new AccountCreationModel()
        {
            FirstName = account.FirstName,
            LastName = account.LastName,
        };

        await _accountService.CreateAccount(creationRequest);

        return Ok(account);
    }
}
