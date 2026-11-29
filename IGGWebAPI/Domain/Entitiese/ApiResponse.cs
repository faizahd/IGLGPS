using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entitiese
{
    
    public class ApiResponse
    {
        public int StatusCode { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public object? Data { get; set; }
    }
}
