using System;
using System.Collections.Generic;

[Serializable]
public class TaskData
{
    public ETaskType Type;
    public string Description;
    public int Required;
    public int Current;
    public int GoldReward;
    public bool IsClaimed;
    
    public bool IsCompleted => Current >= Required;
    public bool CanClaim => IsCompleted && !IsClaimed;
    
    
    public TaskData CloneWithReset()
    {
        return new TaskData
        {
            Type = this.Type,
            Description = this.Description,
            Required = this.Required,
            Current = 0,
            GoldReward = this.GoldReward,
            IsClaimed = false
        };
    }
}

[Serializable]
public class TaskSaveData
{
    public List<TaskData> Tasks;
    public bool ChestOpened;
}