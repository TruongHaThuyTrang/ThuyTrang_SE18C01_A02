using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessObjects.Models;
using DataAccess;
using Microsoft.EntityFrameworkCore;

namespace Repositories
{
   public class SystemAccountRepository : ISystemAccountRepository
    {
        private readonly AccountDAO _accountDAO;

        public SystemAccountRepository(AccountDAO accountDAO)
        {
            _accountDAO = accountDAO;
        }

        public void AddAccount(SystemAccount account) => _accountDAO.AddAccount(account);
        public void DeleteAccount(short id) => _accountDAO.DeleteAccount(id);
        public void UpdateAccount(SystemAccount account) => _accountDAO.UpdateAccount(account);
        public SystemAccount? GetAccountById(short accountId) => _accountDAO.GetAccountById(accountId);
        public SystemAccount? GetAccountByEmail(string email) => _accountDAO.GetAccountByEmail(email);
        public List<SystemAccount> GetAccounts() => _accountDAO.GetAccounts();

    }
}
