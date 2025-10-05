using ServiceBus.SDK.Template;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.SDK.Models
{
    public class WorkFlow: IWorkFlowTemplate
    {
        private Route Route { get; set; }
        private string _fullPath { get; set; }
        public string Name { get; set; }
        public string Path => _fullPath;

        public WorkFlow()
        {
                
        }
        public WorkFlow(Route route, string name)
        {
            Route = route;
            Name = name;
        } 
        public string GetFullPath()
        {
            StringBuilder path = new StringBuilder();
            path.Append(Route.Fragment);
            var nextRoute = Route.NextRoute;
            while (nextRoute != null)
            {
                path.Append($"/{nextRoute.Fragment}");
                nextRoute = nextRoute.NextRoute;
            }
            return path.ToString();
        }
    }
}
