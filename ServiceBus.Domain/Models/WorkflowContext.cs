using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.Domain.Models
{
    public class WorkflowContext
    {
        public Guid RequestId { get; set; }
        public DateTime RequestStart { get; set; } = DateTime.Now;
        public DateTime RequestEnd { get; set; }
        public object Data { get; private set; }

        public void SetDataContext(object data)
        {
            Data = data;
        }
    }
}
