using ServiceBus.SDK.Models;

namespace ServiceBus.Dev.Models
{
    public class WorkflowCreateDTO
    {
        public SDK.Models.Route Route { get; set; }
        public string GeneralName { get; set; }
    }
}
