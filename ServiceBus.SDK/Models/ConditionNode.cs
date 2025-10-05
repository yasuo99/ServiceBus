using ServiceBus.SDK.Models.Abstractions;
using System;

public class ConditionNode: BaseNode
{
    public Predicate<object> Condition;
    public BaseNode TrueNode;
    public BaseNode FalseNode;
    public ConditionNode(IWorkflowContext workflowContext) : base(workflowContext)
    {

    }

    public override Task<object> ExecuteAsync()
    {
        if (Condition == null)
        {
            this.SetNextNode(null);
            return null;
        }
        if (Condition(_workflowContext.GetData()))
        {
            if (TrueNode != null) { 
                this.SetNextNode(TrueNode);
            }
            else
            {
                this.SetNextNode(null);
            }
        }
        else
        {
            if (FalseNode != null)
            {
                this.SetNextNode(FalseNode);
            }
            else
            {
                this.SetNextNode(null);
            }
        }
        return null;
    }
}
