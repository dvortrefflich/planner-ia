namespace Planner.Api.Entities;

public enum TaskItemStatus
{
    Pending,
    InProgress,
    Done
}

public enum Priority
{
    Low,
    Medium,
    High
}

public enum CreatedBy
{
    Manual,
    AI
}