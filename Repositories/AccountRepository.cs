using BusinessObjects;
using DataAccessObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repositories
{
    public class AccountRepository : IAccountRepository
    {
        public AccountMember GetAccountById(string accountID) => AccountDAO.GetAccountById(accountID);
    }
}
