using TaskManagement.Domain.Enums;

namespace TaskManagement.Domain.Entities
{
    public class TaskItem : BaseEntity
    {
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public TaskItemStatus Status { get; set; } = TaskItemStatus.Pending;

        public TaskPriority Priority { get; set; } = TaskPriority.Medium;

        public DateTime? DueDate { get; set; }

        public string AssignedTo { get; set; } = string.Empty;

        public List<string> Tags { get; set; } = new();

        public bool IsCompleted { get; set; }

        public DateTime? CompletedAt { get; set; }

        public void MarkAsCompleted()
        {
            IsCompleted = true;
            Status = TaskItemStatus.Completed;
            CompletedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }

        public void UpdateStatus (TaskItemStatus newStatus)
        {
            Status = newStatus;
            UpdatedAt = DateTime.UtcNow;

            if(newStatus == TaskItemStatus.Completed)
            {
                MarkAsCompleted();
            }
        }
    }
}