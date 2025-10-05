using ServiceBus.SDK.Models.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.SDK.Models
{
    public abstract class ServiceNode : BaseNode
    {
        public ServiceNode(IWorkflowContext workflowContext) : base(workflowContext)
        {
        }

        public override async Task<object> ExecuteAsync()
        {
            return await this.Logic(_workflowContext.GetData());
        }
        public virtual async Task<object> Logic(object obj)
        {
            //User defined logic here
            return obj;
        }
    }
}
