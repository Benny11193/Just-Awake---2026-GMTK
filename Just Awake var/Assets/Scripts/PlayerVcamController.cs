using UnityEngine;
using Unity.Cinemachine;

[RequireComponent(typeof(CinemachineCamera))]
public class PlayerVcamController : MonoBehaviour
{
    CinemachineCamera vcam;
    CinemachineBasicMultiChannelPerlin perlin;

    void Awake()
    {
        vcam = GetComponent<CinemachineCamera>();
        perlin = vcam.GetComponent<CinemachineBasicMultiChannelPerlin>();
    }

    public void AdjustNoise(float amplitudeGain, float frequencyGain)
    {
        perlin.AmplitudeGain = amplitudeGain;
        perlin.FrequencyGain = frequencyGain;
    }

    public void ResetNoise()
    {
        perlin.AmplitudeGain = 0.5f;
        perlin.FrequencyGain = 0.3f;
    }
}
