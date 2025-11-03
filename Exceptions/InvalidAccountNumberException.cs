using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task14.Exceptions
{
    public class InvalidAccountNumberException: Exception
    {
        public InvalidAccountNumberException()
            : base("Hesab rəqəmi səhvdir: uyğun format '4169 7388' + 8 rəqəm olmalıdır!")
        {

        }
        public InvalidAccountNumberException(string message) : base(message)

        {

        }
    }
}
