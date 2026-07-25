using System.Collections.Generic;
using UnityEngine;

public class PoseManager : MonoBehaviour
{
    public static PoseManager Instance { get; private set; }

    [Header("Database")]
    [Tooltip("預設的 FreeFall 姿勢 (animatorPoseValue = 0)")]
    [SerializeField] private PoseDataSO defaultPose;

    [Tooltip("所有可選姿勢列表 (包含預設姿勢與所有特殊姿勢)")]
    [SerializeField] private List<PoseDataSO> allPoses;

    [Header("UI Controller")]
    [SerializeField] private PoseSelectionUIController uiController;

    private bool _isMenuOpen = false;

    // === 【關鍵改動】：讓大腦直接去問身體「現在到底是什麼姿勢」，消滅重複變數與動態同步 ===
    public PoseDataSO CurrentEquippedPose
    {
        get
        {
            if (PlayerController.Instance != null && PlayerController.Instance.CurrentPoseData != null)
            {
                return PlayerController.Instance.CurrentPoseData;
            }
            return defaultPose; // 如果玩家身上沒姿勢 (或是 0)，那就回傳預設 FreeFall 姿勢
        }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        // 1. 防呆：若沒拉 defaultPose，預設取 List 的第一個
        if (defaultPose == null && allPoses != null && allPoses.Count > 0)
        {
            defaultPose = allPoses[0];
        }

        // 2. 推送資料給 UIController 並訂閱選擇事件
        if (uiController != null && allPoses != null)
        {
            uiController.BuildMenu(allPoses);
            uiController.onPoseSelected += OnPoseSelectedFromUI;
        }

        // 3. 訂閱 InputManager
        if (InputManager.Instance != null)
        {
            InputManager.Instance.pose += OnPoseInput;
        }
    }

    private void OnDestroy()
    {
        if (uiController != null)
        {
            uiController.onPoseSelected -= OnPoseSelectedFromUI;
        }

        if (InputManager.Instance != null)
        {
            InputManager.Instance.pose -= OnPoseInput;
        }
    }

    private void OnPoseInput(bool isPressed)
    {
        if (isPressed)
        {
            OpenPoseMenu();
        }
        else
        {
            ClosePoseMenu();
        }
    }

    public void OpenPoseMenu()
    {
        if (_isMenuOpen) return;
        _isMenuOpen = true;

        if (uiController != null)
        {
            // 打開選單時，直接向屬性撈取「最即時的實時姿勢」傳給 UI 去做 HighLight
            uiController.OpenMenu(CurrentEquippedPose);
            
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    public void ClosePoseMenu()
    {
        if (!_isMenuOpen) return;
        _isMenuOpen = false;

        if (uiController != null)
        {
            uiController.CloseMenu();
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    private void OnPoseSelectedFromUI(PoseDataSO selectedPose)
    {
        ApplyPose(selectedPose);
    }

    public void ApplyPose(PoseDataSO newPose)
    {
        if (newPose == null) return;

        // 向 PlayerController 申請套用姿勢
        if (PlayerController.Instance != null)
        {
            PlayerController.Instance.TryApplyPose(newPose);
        }
    }
}
