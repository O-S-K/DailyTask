using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using OSK;

public class DailyTaskUI : View
{
    [Header("Task UI")] 
    [SerializeField] private UITaskItem taskItemPrefab;
    [SerializeField] private Transform taskItemsContainer;

    [Header("Progress UI")] 
    [SerializeField] private Image progressBar;
    [SerializeField] private TMP_Text progressText;
    [SerializeField] private TMP_Text timeResetTaskText;

    [Header("Gift UI")] 
    [SerializeField] private Button giftBoxButton;
    [SerializeField] private GameObject lockedIcon;

    [SerializeField] private Button resetTaskButton;
    [SerializeField] private Button closeButton;

    private UITaskItem[] taskItemsUI;

    public override void Initialize(RootUI rootUI)
    {
        base.Initialize(rootUI);
        giftBoxButton.BindButton(OnClickGiftBox);
        closeButton.BindButton(Hide);
        resetTaskButton.BindButton(OnClickResetTasks);
    }

    public override void Open(object[] data = null)
    {
        base.Open(data);

        DailyTaskManager.OnSetupTasksUI += SetupTaskItems;
        DailyTaskManager.OnTasksUpdated += UpdateTimeResetTask;
        DailyTaskManager.OnAddProgressTask += UpdateAllTaskItems; 
        
        // Setup initial UI
        SetupTaskItems();
    }

    public override void Hide()
    {
        DailyTaskManager.OnSetupTasksUI -= SetupTaskItems;
        DailyTaskManager.OnTasksUpdated -= UpdateTimeResetTask;
        DailyTaskManager.OnAddProgressTask -= UpdateAllTaskItems;
        base.Hide();
    }

    private void SetupTaskItems()
    {
        // Clear UI cũ tránh bug trùng Task item
        foreach (Transform child in taskItemsContainer)
            Destroy(child.gameObject);

        var tasks = DailyTaskManager.Instance.ActiveTasks;
        taskItemsUI = new UITaskItem[tasks.Count];

        for (int i = 0; i < tasks.Count; i++)
        {
            var taskItem = Instantiate(taskItemPrefab, taskItemsContainer);
            taskItem.transform.localScale = Vector3.one;
            taskItem.Setup(tasks[i], OnTaskClaimed);
            taskItemsUI[i] = taskItem;
        }

        RefreshProgressBar();
    }

    private void UpdateTimeResetTask(TimeSpan timeLeft, bool isReset)
    {
        timeResetTaskText.text = $"<color=#F4135E>{timeLeft.Hours:D2}h:{timeLeft.Minutes:D2}m:{timeLeft.Seconds:D2}s</color>";

        if (isReset)
            SetupTaskItems();
    }
    
    private void UpdateAllTaskItems(ETaskType taskType, int progress)
    {
        foreach (var task in taskItemsUI)
        {
            if (task) task.Refresh(); 
        }
        RefreshProgressBar();
    }

    private void OnClickResetTasks()
    {
        DailyTaskManager.Instance.ResetDailyTasks();
        SetupTaskItems();
    }

    private void OnTaskClaimed()
    {
        RefreshProgressBar();
    }

    private void RefreshProgressBar()
    {
        int claimedCount = DailyTaskManager.Instance.ActiveTasks.FindAll(q => q.IsClaimed).Count;
        int numberTasksActive = DailyTaskManager.Instance.NumberTasksActive;

        progressBar.fillAmount = (float)((float)claimedCount / numberTasksActive);
        progressText.text = $"{claimedCount}/{numberTasksActive}";

        bool canOpen = DailyTaskManager.Instance.CanOpenChest();
        giftBoxButton.interactable = canOpen;
        lockedIcon.SetActive(!canOpen);
    }

    private void OnClickGiftBox()
    {
        if (!DailyTaskManager.Instance.CanOpenChest()) return;

        DailyTaskManager.Instance.OpenChest();
        giftBoxButton.interactable = false;
        lockedIcon.SetActive(false);
    }
}
