using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccess
{
    public class AccountDAO
    {
        private readonly FunewsManagementContext _context;
        
        public AccountDAO(FunewsManagementContext context)
        {
            _context = context;
        }

        public List<SystemAccount> GetAccounts()
        {
            return _context.SystemAccounts.ToList();
        }

        public SystemAccount? GetAccountById(short id)
        {
            return _context.SystemAccounts.Find(id);
        }
        public SystemAccount? GetAccountByEmail(string email)
        {
            return _context.SystemAccounts.FirstOrDefault(a => a.AccountEmail == email);
        }
        public void AddAccount(SystemAccount account)
        {
            _context.Entry(account).Property(e => e.AccountId).IsModified = false;
            _context.SystemAccounts.Add(account);
            _context.SaveChanges();
        }
        public void UpdateAccount(SystemAccount account)
        {
            _context.Entry(account).State = EntityState.Modified;
            _context.SaveChanges();
        }
        public void DeleteAccount(short id)
        {
            var account = _context.SystemAccounts.Find(id);
            if(account != null)
            {
                _context.SystemAccounts.Remove(account);
                _context.SaveChanges();
            }
        }
    }
}
