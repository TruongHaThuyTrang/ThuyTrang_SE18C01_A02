using BusinessObjects.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public interface ISystemAccountService
    {
        List<SystemAccount> GetAccounts();
        SystemAccount? GetAccountById(short accountId);
        SystemAccount? GetAccountByEmail(string email);
        void AddAccount(SystemAccount account);
        void UpdateAccount(SystemAccount account);
        void DeleteAccount(short accountId);

        //Business Logic Method

        SystemAccount? CheckLogin(string email, string password);
    }
}
