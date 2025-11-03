using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task14.Exceptions
{
    public class InsufficientFundsException : Exception
    {
        public InsufficientFundsException()
            : base("Kifayət qədər vəsait yoxdur!")
        {

        }
        public InsufficientFundsException(string message) : base(message)

        {

        }
    }
}
