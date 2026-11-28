using System;

namespace FossCoffee.Models
{
    public class BusinessRuleException : Exception
    {
        public BusinessRuleException(string message) : base(message)
        {
        }
    }

    public sealed class AccessDeniedException : BusinessRuleException
    {
        public AccessDeniedException(string message) : base(message)
        {
        }
    }
}
