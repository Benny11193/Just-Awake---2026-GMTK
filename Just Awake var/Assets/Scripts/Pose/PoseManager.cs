using System.Collections.Generic;
using UnityEngine;

public class PoseManager : MonoBehaviour
{
    public static PoseManager Instance { get; private set; }

    [Header("Database")]
    [SerializeField] private PoseDataSO defaultPose;
    [SerializeField] private List<PoseDataSO> allPoses;

    [Header("UI Controller")]
    [SerializeField] private PoseSelectionUIController uiController;

    private bool _isMenuOpen = false;

    public PoseDataSO CurrentEquippedPose
    {
        get
        {
            if (PlayerController.Instance != null && PlayerController.Instance.CurrentPoseData != null)
            {
                return PlayerController.Instance.CurrentPoseData;
            }
            return defaultPose;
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
        if (defaultPose == null && allPoses != null && allPoses.Count > 0)
        {
            defaultPose = allPoses[0];
        }

        if (uiController != null && allPoses != null)
        {
            uiController.BuildMenu(allPoses);
            uiController.onPoseSelected += OnPoseSelectedFromUI;
        }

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
            uiController.OpenMenu(CurrentEquippedPose);
            Cursor.lockState = CursorLockMode.None;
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
        }
    }

    private void OnPoseSelectedFromUI(PoseDataSO selectedPose)
    {
        ApplyPose(selectedPose);
    }

    public void ApplyPose(PoseDataSO newPose)
    {
        if (newPose == null) return;

        if (PlayerController.Instance != null)
        {
            PlayerController.Instance.TryApplyPose(newPose);
        }
    }
}
