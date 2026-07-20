using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Repositories;
using Microsoft.EntityFrameworkCore;
using BusinessObjects.Models;

namespace Services
{
    public class SystemAccountService : ISystemAccountService
    {
        private readonly ISystemAccountRepository _accountRepository;

        public SystemAccountService(ISystemAccountRepository accountRepository)
        {
            _accountRepository = accountRepository;
        }

        public SystemAccount? CheckLogin(string email, string password)
        {
            var account = _accountRepository.GetAccountByEmail(email);
            if(account != null && account.AccountPassword == password)
            {
                return account;
            }
            return null;
        }

        public void AddAccount(SystemAccount account)
        {
            _accountRepository.AddAccount(account);
        }
        public void DeleteAccount(short accountId)
        {
            _accountRepository.DeleteAccount(accountId);
        }
        public void UpdateAccount(SystemAccount account)
        {
            _accountRepository.UpdateAccount(account);
        }
        public SystemAccount? GetAccountById(short accountId)
        {
            return _accountRepository.GetAccountById(accountId);
        }
        public List<SystemAccount> GetAccounts()
        {
            return _accountRepository.GetAccounts();
        }
        public SystemAccount? GetAccountByEmail(string email)
        {
            return _accountRepository.GetAccountByEmail(email);
        }
    }
}
