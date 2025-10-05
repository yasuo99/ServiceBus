using ServiceBus.SDK.Models.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.SDK.Models
{
    public class EndNode : BaseNode
    {
        public EndNode(IWorkflowContext workflowContext) : base(workflowContext)
        {
        }

        public override async Task<object> ExecuteAsync()
        {
            _workflowContext.FinishWorkFlow();
            return null;
        }
    }
}
