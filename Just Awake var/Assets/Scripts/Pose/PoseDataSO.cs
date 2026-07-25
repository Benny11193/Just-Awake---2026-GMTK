using UnityEngine;

[CreateAssetMenu(fileName = "NewPoseData", menuName = "Player/Pose Data SO")]
public class PoseDataSO : ScriptableObject
{
    [Header("Identity & Info")]
    public string poseID = "pose_default";
    public string poseName = "預設姿勢";

    [Header("UI")]
    public Sprite menuIcon;

    [Header("Animation Control")]
    [Tooltip("對應 Animator Blend Tree 的 PoseID (Float 數值，例: 0, 1, 2)")]
    public float animatorPoseValue = 0f;

    [Header("Pose Mode Settings")]
    [Tooltip("勾選：持續型姿勢 (例: 俯衝，會一直保持直到主動切換)\n不勾選：一次性動作 (例: 後空翻，倒數結束自動切回 FreeFall)")]
    public bool isContinuous = false; 

    [Header("Pose Duration & Cooldown")]
    [Tooltip("若是「一次性動作」：為動作持續時間，時間到自動切回 FreeFall。\n若是「持續型姿勢」：為切換至下一次姿勢的最低冷卻時間 (Cooldown)。")]
    public float poseDuration = 1.2f;

    [Header("Physics Modifiers")]
    [Tooltip("重力倍率：以基礎重力 (-15) 為基準。例如 1.5 代表下降更快 (-22.5)")]
    public float gravityScale = 1.0f;

    [Header("Camera Animation")]
    public string cameraAnimTrigger;
}
