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

    private InputManager _input;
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
        _input = InputManager.Instance;

        if (defaultPose == null && allPoses != null && allPoses.Count > 0)
        {
            defaultPose = allPoses[0];
        }

        if (uiController != null && allPoses != null)
        {
            uiController.BuildMenu(allPoses);
            uiController.onPoseSelected += OnPoseSelectedFromUI;
        }
    }

    void Update()
    {
        if (_input.pose)
        {
            if (_isMenuOpen) return;
            OpenPoseMenu();
        }
        else
        {
            if (!_isMenuOpen) return;
            ClosePoseMenu();
        }
    }

    private void OnDestroy()
    {
        if (uiController != null)
        {
            uiController.onPoseSelected -= OnPoseSelectedFromUI;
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

    public void OpenPoseMenu()
    {
        if (_isMenuOpen) return;
        _isMenuOpen = true;

        if (uiController != null)
        {
            uiController.OpenMenu(CurrentEquippedPose);
        }
    }

    public void ClosePoseMenu()
    {
        if (!_isMenuOpen) return;
        _isMenuOpen = false;

        if (uiController != null)
        {
            uiController.CloseMenu();
        }
    }
}
