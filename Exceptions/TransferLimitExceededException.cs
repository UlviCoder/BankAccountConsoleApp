using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task14.Exceptions
{
    public class TransferLimitExceededException : Exception
    {
        public TransferLimitExceededException()
            : base("Transfer limiti aşılmışdır!")
        {

        }
        public TransferLimitExceededException(string message) : base(message)

        {

        }
    }
}
