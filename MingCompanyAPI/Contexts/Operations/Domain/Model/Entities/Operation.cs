using MingCompanyAPI.Contexts.Shared.Domain.Model.Entities;

namespace MingCompanyAPI.Contexts.Operations.Domain.Model.Entities;

public class Operation : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public OperationType Type { get; set; }
    public DateTime Date { get; set; }
    public OperationStatus Status { get; set; }
    public DateTime? CompletedAt { get; set; }

    public bool IsCompleted => Status == OperationStatus.Completed;

    public bool CanBeDeleted()
    {
        if (!IsCompleted) return false;
        if (CompletedAt == null) return false;

        var daysSinceCompletion = (DateTime.UtcNow.Date - CompletedAt.Value.Date).TotalDays;
        return daysSinceCompletion > 30;
    }

    public void Complete()
    {
        Status = OperationStatus.Completed;
        CompletedAt = DateTime.UtcNow;
        UpdatedDate = DateTime.UtcNow;
    }
}