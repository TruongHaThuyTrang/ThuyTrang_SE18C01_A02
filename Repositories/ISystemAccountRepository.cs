using BusinessObjects.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories
{
    public interface ISystemAccountRepository
    {
        List<SystemAccount> GetAccounts();
        SystemAccount? GetAccountById(short accountId);
        void AddAccount(SystemAccount account);
        void UpdateAccount(SystemAccount account);
        void DeleteAccount(short accountId);
        SystemAccount? GetAccountByEmail(string email);
    }
}
