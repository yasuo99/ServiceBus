using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.SDK.Template
{
    public interface IWorkFlowTemplate
    {
        public string Name { get; set; }
        public string Path { get;}
    }
}
