using System;
using System.Collections.Generic;
using UnityEngine;

public class PoseSelectionUIController : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject uiPanel;
    [Tooltip("List of PoseSelectionItem slots in the UI")]
    [SerializeField] private List<PoseSelectionItem> slots = new List<PoseSelectionItem>();

    public event Action<PoseDataSO> onPoseSelected;

    private PoseDataSO _currentlyHoveredPose;

    private void Awake()
    {
        SubscribeSlotEvents();
    }

    private void OnDestroy()
    {
        UnsubscribeSlotEvents();
    }

    private void SubscribeSlotEvents()
    {
        foreach (var slot in slots)
        {
            if (slot != null)
            {
                slot.onPoseHovered -= OnItemHovered;
                slot.onPoseHovered += OnItemHovered;
            }
        }
    }

    private void UnsubscribeSlotEvents()
    {
        foreach (var slot in slots)
        {
            if (slot != null)
            {
                slot.onPoseHovered -= OnItemHovered;
            }
        }
    }

    private void OnItemHovered(PoseDataSO hoveredPose)
    {
        _currentlyHoveredPose = hoveredPose;
    }

    /// <summary>
    /// 建立選單，將傳入的姿勢列表綁定到固定的 Slot 上
    /// </summary>
    public void BuildMenu(List<PoseDataSO> poseList)
    {
        if (poseList == null) return;

        for (int i = 0; i < slots.Count; i++)
        {
            if (slots[i] == null) continue;

            if (i < poseList.Count)
            {
                slots[i].gameObject.SetActive(true);
                slots[i].Initialize(poseList[i]);
            }
            else
            {
                slots[i].gameObject.SetActive(false); 
            }
        }
    }

    /// <summary>
    /// 開啟選單，並傳入當前裝備的姿勢以高亮顯示
    /// </summary>
    public void OpenMenu(PoseDataSO currentEquippedPose)
    {
        // 預設預選姿勢為當前裝備姿勢
        _currentlyHoveredPose = currentEquippedPose;

        // 刷新所有 Slot 的裝備高亮狀態
        foreach (var slot in slots)
        {
            if (slot != null && slot.gameObject.activeSelf)
            {
                bool isCurrent = slot.boundPoseData != null && slot.boundPoseData == currentEquippedPose;
                slot.SetEquippedState(isCurrent);
            }
        }

        if (uiPanel != null) uiPanel.SetActive(true);
    }

    /// <summary>
    /// 關閉選單，並將當前預選的姿勢傳回給 PoseManager
    /// </summary>
    public void CloseMenu()
    {
        if (uiPanel != null) uiPanel.SetActive(false);

        if (_currentlyHoveredPose != null)
        {
            PoseDataSO selected = _currentlyHoveredPose;
            _currentlyHoveredPose = null;
            onPoseSelected?.Invoke(selected);
        }
    }
}
