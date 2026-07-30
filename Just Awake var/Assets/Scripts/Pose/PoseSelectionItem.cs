using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PoseSelectionItem : MonoBehaviour
{
    [Header("Sector Angle Settings")]
    [SerializeField] private RectTransform centerPivot;
    [Range(-180f, 180f)] [SerializeField] private float centerAngle = 0f;
    [Range(0f, 360f)] [SerializeField] private float angleRange = 45f;
    [SerializeField] private float minRadius = 50f;

    [Header("UI Components")]
    [SerializeField] private Image backgroundImage;
    [SerializeField] private Image iconImage;

    public PoseDataSO boundPoseData { get; private set; }
    public event Action<PoseDataSO> onPoseHovered;

    private bool _isCurrentEquipped = false;
    private bool _isHovered = false;

    private void Awake()
    {
        if (centerPivot == null && transform.parent != null)
        {
            centerPivot = transform.parent.GetComponent<RectTransform>();
        }
    }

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

        _isHovered = false;
        SetHighlight(false);
    }

    private void Update()
    {
        CheckCursorInSector();
    }

    private void CheckCursorInSector()
    {
        if (centerPivot == null) return;

        // 計算滑鼠相對於輪盤中心的向量 (螢幕座標)
        Vector2 centerScreenPos = RectTransformUtility.WorldToScreenPoint(null, centerPivot.position);
        Vector2 dir = Mouse.current.position.value - centerScreenPos;

        // 檢查距離
        if (dir.sqrMagnitude < minRadius * minRadius)
        {
            HandleHoverState(false);
            return;
        }

        // 計算角度 (-180 到 180)
        float angle = Mathf.Atan2(dir.x, dir.y) * Mathf.Rad2Deg;

        // 判斷角度是否在此扇形範圍內
        bool isInSector = IsAngleInSector(angle, centerAngle, angleRange);

        HandleHoverState(isInSector);
    }

    private bool IsAngleInSector(float currentAngle, float center, float range)
    {
        // 算出 relative angle 差值，並規範到 [-180, 180] 區間
        float deltaAngle = NormalizeAngle(currentAngle - center);

        // 只要角度差值的絕對值小於半張角，就在扇形內
        return Mathf.Abs(deltaAngle) < (range * 0.5f);
    }

    private float NormalizeAngle(float angle)
    {
        while (angle > 180f) angle -= 360f;
        while (angle < -180f) angle += 360f;
        return angle;
    }

    private void HandleHoverState(bool isCurrentlyInSector)
    {
        if (_isHovered == isCurrentlyInSector) return;

        _isHovered = isCurrentlyInSector;

        if (_isHovered)
        {
            SetHighlight(true);
            if (boundPoseData != null)
            {
                onPoseHovered?.Invoke(boundPoseData);
            }
        }
        else
        {
            SetHighlight(_isCurrentEquipped);
            onPoseHovered?.Invoke(null);
        }
    }

    /// <summary>
    /// 設定此 Slot 是否為目前裝備中的姿勢 (預設亮起)
    /// </summary>
    public void SetEquippedState(bool isEquipped)
    {
        _isCurrentEquipped = isEquipped;
        SetHighlight(isEquipped);
    }

    /// <summary>
    /// 設定此 Slot 的亮起狀態 (亮起時為橘色，暗色時為白色半透明)
    /// </summary>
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
