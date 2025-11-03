using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task14.Exceptions
{
    public class AccountNotFoundException : Exception
    {
        public AccountNotFoundException()
        : base("Hesab tapılmadı!")
        {

        }
        public AccountNotFoundException(string message) : base(message)

        {

        }
    }
}
