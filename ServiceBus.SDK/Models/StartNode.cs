using ServiceBus.SDK.Models.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.SDK.Models
{
    public class StartNode : BaseNode
    {
        public StartNode(IWorkflowContext workflowContext) : base(workflowContext)
        {
        }

        public override async Task<object> ExecuteAsync()
        {
            Console.WriteLine("Start work flow");
            return null;
        }
    }
}
