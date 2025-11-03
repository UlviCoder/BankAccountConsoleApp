using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task14.Exceptions
{
    public class InvalidAgeException : Exception
    {
        public InvalidAgeException() 
            :base("Yaş düzgün daxil edilməyib!")
        {
            
        }
        public InvalidAgeException(string message) : base(message)

        {
            
        }
    }
}
