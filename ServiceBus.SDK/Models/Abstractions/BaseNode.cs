using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.SDK.Models.Abstractions
{
    public abstract class BaseNode
    {
        public Guid NodeId { get; private set; }
        private BaseNode? _nextNode { get; set; }
        protected IWorkflowContext _workflowContext { get; private set; }
        protected BaseNode(IWorkflowContext workflowContext)
        {
            NodeId = Guid.NewGuid();
            _workflowContext = workflowContext;
        }
        public abstract Task<object> ExecuteAsync();
        protected void SetNextNode(BaseNode nextNode)
        {
            _nextNode = nextNode;
        }
        public async Task Run()
        {
            var result = await ExecuteAsync();
            if (result != null)
            {
                _workflowContext.SetData(result);
            }
            if (_nextNode != null) { 
                await _nextNode.Run();
            }
        }
    }
}
