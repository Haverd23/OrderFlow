using Order.Core.DomainObjects;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Users.Domain.ValueObjects
{
    public class Email
    {
        public string Mail { get; private set; }
        public Email(string mail)
        {
            if (!EhValido(mail))
                throw new DomainException("Email Inválido");
            Mail = mail;
        }



        private bool EhValido(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            var pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern, RegexOptions.IgnoreCase);
        }
    }
}
