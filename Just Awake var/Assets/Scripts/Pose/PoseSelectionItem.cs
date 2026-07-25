using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;

public class PoseSelectionItem : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("UI Components")]
    [SerializeField] private Image backgroundImage;
    [SerializeField] private Image iconImage;

    [Header("Data")]
    public PoseDataSO boundPoseData { get; private set; }

    public event Action<PoseDataSO> onPoseHovered;

    private bool _isCurrentEquipped = false;

    public void Initialize(PoseDataSO poseData)
    {
        boundPoseData = poseData;

        if (boundPoseData != null)
        {
            if (iconImage != null)
            {
                if (boundPoseData.menuIcon != null)
                {
                    iconImage.sprite = boundPoseData.menuIcon;
                    iconImage.enabled = true;

                    Color color = Color.white;
                    color.a = 1f;
                    iconImage.color = color;
                }
                else
                {
                    iconImage.enabled = false;
                }
            }
        }
        else
        {
            if (iconImage != null) iconImage.enabled = false;
        }

        SetHighlight(false);
    }

    /// <summary>
    /// 設定此 Slot 是否為目前裝備中的姿勢 (預設亮起)
    /// </summary>
    public void SetEquippedState(bool isEquipped)
    {
        _isCurrentEquipped = isEquipped;
        SetHighlight(isEquipped);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        SetHighlight(true);
        
        if (boundPoseData != null)
        {
            onPoseHovered?.Invoke(boundPoseData);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        // 移出時，如果它是目前裝備中的姿勢，維持亮起；否則恢復暗色
        SetHighlight(_isCurrentEquipped);
        onPoseHovered?.Invoke(null);
    }

    public void SetHighlight(bool active)
    {
        if (backgroundImage != null)
        {
            Color color = active ? Color.orange : Color.white;
            color.a = active ? 1f : 0.5f;
            backgroundImage.color = color;
        }
    }
}
