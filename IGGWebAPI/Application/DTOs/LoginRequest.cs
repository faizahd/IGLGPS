using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs
{
    public class LoginRequest
    {
        public string Password { get; set; }
        public string Identifier { get; set; }
    }
}
