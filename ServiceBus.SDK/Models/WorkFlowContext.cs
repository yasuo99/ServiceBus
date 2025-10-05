using ServiceBus.SDK.Models.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.SDK.Models
{
    public class WorkFlowContext : IWorkflowContext
    {
        
        private object? _data;
        private Guid _id;
        public WorkFlowContext()
        {
            _id = Guid.NewGuid();
        }

        public Guid WorkflowId => _id;

        public void FinishWorkFlow()
        {
            throw new NotImplementedException();
        }

        public object GetData()
        {
            return _data;
        }

        public void SetData(object data)
        {
            _data = data;
        }
    }
}
