using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CleanTeeth.Domain.Exceptions;

namespace CleanTeeth.Domain.ValueObjects
{
    public class Email
    {
        public string Value { get; set; } = null!;

        public Email(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                throw new BusinessRuleException($"The {nameof(email)} should be provided");
            }

            if (!email.Contains("@"))
            {
                throw new BusinessRuleException("Please to provide a valid email with email format");
            }

            Value = email;
        }
    }
}