using Microsoft.EntityFrameworkCore;
using ServiceBus.Services.Abstractions;

namespace ServiceBus.Databases
{
    public class WorkflowDbContext: DbContext, IWorkflowDbContext
    {
        public WorkflowDbContext(DbContextOptions<WorkflowDbContext> options): base(options)
        {
            
        }
    }
}
