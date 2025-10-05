using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.Service.DTO
{
    public class ResponseDTO
    {
        public int StatusCode { get; set; }
        public string ResponseDate { get; set; } = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        public string Message { get; set; }
        public object Data { get; set; }
    }
}
