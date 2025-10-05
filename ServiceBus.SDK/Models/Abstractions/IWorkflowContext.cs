using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.SDK.Models.Abstractions
{
    public interface IWorkflowContext
    {
        public Guid WorkflowId { get; }
        public object GetData();
        public void SetData(object data);
        public void FinishWorkFlow();
    }
}
