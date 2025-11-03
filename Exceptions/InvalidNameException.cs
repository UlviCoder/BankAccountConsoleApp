using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task14.Exceptions
{
    public class InvalidNameException : Exception
    {
        public InvalidNameException()
          : base("Ad səhvdir: adda yalnız hərflər və boşluq ola bilər!")
        {

        }
        public InvalidNameException(string message) : base(message)

        {

        }
    }
}
