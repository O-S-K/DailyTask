using UnityEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using OSK;
using Sirenix.OdinInspector;
using UnityEngine.Networking;

public class DailyTaskManager : SingletonGlobal<DailyTaskManager>
{
    [SerializeField] private List<TaskData> allTasks = new List<TaskData>();
    private List<TaskData> activeTasks = new List<TaskData>();
    public List<TaskData> ActiveTasks => activeTasks;

    public static Action OnSetupTasksUI;
    public static Action<TimeSpan, bool> OnTasksUpdated;
    public static Action<ETaskType, int> OnAddProgressTask;

    [Header("Settings")]
    [SerializeField] private bool useServerTime = false;
    public bool UseServerTime => useServerTime;
    
    public int NumberTasksActive = 5;
    
    private const string KEY_DAILY_TASK_DATA = "Daily_Task_Data";
    private const float SECOND_RESET_TASK = 0.1f;
    private bool isRewardChestOpened;
    private DateTime? cachedServerTime;

    private void Awake()
    {
        InitializeDailyTasks();
    }

    private void InitializeDailyTasks()
    {
        // Lấy thời gian ban đầu
        var today = RealTimeService.Now(useServerTime).Date;
        var lastLogin = DailyTaskStorage.GetLastLoginDate();

        if (lastLogin == null || lastLogin.Value.Date != today)
        {
            ResetDailyTasks();
            DailyTaskStorage.SetTodayAsLastLogin(today);
        }
        else
        {
            LoadSavedTasks();
        }
    }

    private void Update()
    {
        TimeSpan timeLeft = DailyTaskStorage.GetTimeLeftUntilReset(useServerTime);
        bool isReset = timeLeft.TotalSeconds <= SECOND_RESET_TASK;

        OnTasksUpdated?.Invoke(timeLeft, isReset);

        if (isReset)
            ResetDailyTasks();
    } 
    
    
    [Button]
    public void SetUpListTasks()
    {
        if (allTasks.Count < NumberTasksActive)
        {
            Debug.LogWarning("[DailyTaskManager] Not enough Tasks to set up daily Tasks.");
            return;
        }

        activeTasks = allTasks
            .OrderBy(_ => UnityEngine.Random.value)
            .Take(NumberTasksActive)
            .Select(q => q.CloneWithReset()) // ✅ clone thay vì new thủ công
            .ToList();

        isRewardChestOpened = false;
        SaveTaskProgress();
        OnSetupTasksUI?.Invoke();
    }

    public void AddProgressTask(ETaskType type, int amount = 1)
    {
        var task = activeTasks.FirstOrDefault(q => q.Type == type && !q.IsCompleted);
        if (task == null) return;

        task.Current = Mathf.Min(task.Current + amount, task.Required);
        OnAddProgressTask?.Invoke(type, task.Current);
        Debug .Log($"[DailyTaskManager] Added progress for task: {task.Description}, current progress: {task.Current}/{task.Required}");
        SaveTaskProgress();
    }

    public bool CanOpenChest() =>
        activeTasks.All(q => q.IsCompleted && q.IsClaimed) && !isRewardChestOpened;

    public void OpenChest()
    {
        if (!CanOpenChest()) return;

        isRewardChestOpened = true;
        SaveTaskProgress();

        // TODO: Thêm UI nhận quà, ví dụ vàng/gem
        Debug.Log("[DailyTaskManager] Chest opened, reward granted!");
    }

    public void ClaimTaskReward(ETaskType type)
    {
        var task = activeTasks.FirstOrDefault(q => q.Type == type);
        if (task == null || !task.CanClaim) return;

        task.IsClaimed = true;
        SaveTaskProgress();

        // TODO: Thêm phần thưởng thật (vàng/gem)
        Debug.Log($"[DailyTaskManager] Claimed reward for task: {task.Description}");
    }

    public void GoTask(ETaskType type)
    {
        var task = activeTasks.FirstOrDefault(q => q.Type == type);
        if (task == null) return;

        Debug.Log($"[DailyTaskManager] Go to task: {task.Description}");
        // TODO: Implement logic di chuyển hoặc mở UI liên quan đến task
    }

    [Button]
    public void ResetDailyTasks()
    {
        SetUpListTasks();
    }
    

    [Serializable]
    private class ServerTimeResponse
    {
        public string datetime;
    }

    private void SaveTaskProgress()
    {
        var save = new TaskSaveData
        {
            Tasks = activeTasks,
            ChestOpened = isRewardChestOpened
        };

        Main.Storage.Save<JsonSystem, TaskSaveData>(KEY_DAILY_TASK_DATA, save);
    }

    private void LoadSavedTasks()
    {
        var save = Main.Storage.Load<JsonSystem, TaskSaveData>(KEY_DAILY_TASK_DATA);
        if (save == null)
        {
            ResetDailyTasks();
            return;
        }

        activeTasks = save.Tasks ?? new List<TaskData>();
        isRewardChestOpened = save.ChestOpened;
    }

    public bool IsTaskNotClaimed() =>
        activeTasks.Any(q => q.IsCompleted && !q.IsClaimed);
}