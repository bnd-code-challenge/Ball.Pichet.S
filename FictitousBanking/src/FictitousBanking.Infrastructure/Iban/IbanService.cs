using FictitousBanking.Domain.Iban;
using System;
using System.Collections.Generic;
using System.Text;

namespace FictitousBanking.Infrastructure.Iban;

public class IbanService : IIbanServie
{
    private readonly HttpClient _httpClient;

    public IbanService()
    { 
        //Tricky http client implementation
        _httpClient = new HttpClient();

        _httpClient.BaseAddress = new Uri("https://www.randomiban.dev/api/");
        _httpClient.DefaultRequestHeaders.Add("Bearer", "df87152b928459809088d955a1ac128d");
    }

    Task<string> IIbanServie.GenerateIban()
    {
        // return mocked iban
        return Task.FromResult("NL17UWHQ8876857260");
    }
}
