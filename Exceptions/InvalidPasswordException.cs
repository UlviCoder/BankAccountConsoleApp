using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task14.Exceptions
{
    public class InvalidPasswordException:Exception
    {
        public InvalidPasswordException()
          : base("Parol düzgün formatda deyil!")
        {

        }
        public InvalidPasswordException(string message) : base(message)

        {

        }
    }
}
