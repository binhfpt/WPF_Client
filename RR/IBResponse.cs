using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WPF_Client.RR
{
    public interface IBResponse
    {
        bool Success { get; }
        int StatusCode { get; }
        string? Message { get; }
        object? Data { get; } 
    }

}
