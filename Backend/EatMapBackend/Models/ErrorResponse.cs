using System;
using System.Collections.Generic;

namespace EatMapBackend.Models
{
    public class ErrorResponse
    {
        public string Message { get; set; }
        public string? Details { get; set; }
        public Dictionary<string, string[]>? ValidationErrors { get; set; }
        public string Timestamp { get; set; } = DateTime.UtcNow.ToString("o");
        public string RequestId { get; set; }
    }
}