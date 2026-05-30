using BusinessObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repositories
{
    public interface IAccountRepository
    {
        AccountMember GetAccountById(string accountID);
    }
}
