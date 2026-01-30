using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace WPF_Client.RR
{
    public class BResponse<T> : IBResponse
    {
        public bool Success { get; set; }
        public int StatusCode { get; set; }
        public string? Message { get; set; }
        //[JsonPropertyName("DataObj")]
        public T? Data { get; set; }

        object? IBResponse.Data => Data; 
    }

}
