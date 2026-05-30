using BusinessObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services
{
    public interface IAccountService
    {
        AccountMember GetAccountById(string accountID);
    }
}
