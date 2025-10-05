using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.SDK.Models
{
    public class Route
    {
        public Route NextRoute { get; set; }
        public string Fragment { get; set; }
    }
}
