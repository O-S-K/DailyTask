using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UITaskItem : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private TMP_Text progressText;

    [SerializeField] private Image barBackgroundImage;
    [SerializeField] private Image progressFillImage;
    [SerializeField] private TMP_Text rewardText;
    
    [Header( "Claim Button")]
    [SerializeField] private Button claimButton;
    [SerializeField] private TMP_Text claimedText;
    [SerializeField] private GameObject claimedIcon;

    private TaskData _taskData;
    private System.Action onClaimedCallback;
    private Color colorBackground;

    private void Awake()
    {
        colorBackground = barBackgroundImage.color;
    }

    public void Setup(TaskData data, System.Action onClaimed)
    {
        _taskData = data;
        onClaimedCallback = onClaimed;
        descriptionText.text = data.Description;

        float percent = Mathf.Clamp01((float)data.Current / data.Required);
        progressFillImage.fillAmount = percent;
        rewardText.text = $"+{data.GoldReward}";
        progressText.text = $"{data.Current}/{data.Required}";

        barBackgroundImage.color = data.CanClaim ? new Color32(244, 19, 94, 120) : colorBackground;
        //claimButton.gameObject.SetActive(data.CanClaim);
        claimedIcon.SetActive(data.IsClaimed);

        claimedText.text = data.IsClaimed ? "Claimed" : data.CanClaim ? "Claim" : "Go";
        claimButton.GetComponent<Image>().color = data.CanClaim ? Color.yellow : Color.white;
        claimButton.onClick.RemoveAllListeners();
        claimButton.onClick.AddListener(() => { ClaimQuest(_taskData); });
    }
    
    public TaskData GetQuestData() => _taskData;
    

    private void ClaimQuest(TaskData data)
    {
        if (data.Current >= data.Required)
        {
            DailyTaskManager.Instance.ClaimTaskReward(data.Type);
            Refresh();
            onClaimedCallback?.Invoke();
            claimedText.text = "Claim";
        }
        else
        {
            DailyTaskManager.Instance.GoTask(data.Type);
        }
    }

    public void Refresh()
    {
        Setup(_taskData, onClaimedCallback);
    }
}