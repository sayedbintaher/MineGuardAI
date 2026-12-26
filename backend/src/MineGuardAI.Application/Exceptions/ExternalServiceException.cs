using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MineGuardAI.Application.Exceptions
{
    public class ExternalServiceException : Exception
    {
        public ExternalServiceException(string message) : base(message)
        {
            
        }

        public ExternalServiceException(string message, 
                    Exception innerException) : base(message, innerException)
        {
            
        }
    }
}