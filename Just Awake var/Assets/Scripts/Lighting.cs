using UnityEngine;

[RequireComponent(typeof(Light))]
public class Lighting : MonoBehaviour
{
    [SerializeField] GameObject Player;
    [SerializeField] float directionalLightAngleRotateSpeed = 0.005f;
    Light lightComponent;

    void Awake()
    {
        lightComponent = GetComponent<Light>();
    }

    void Update()
    {
        float lightIntensity = 2f + 2f/50000f * Player.transform.position.y;
        if (lightIntensity < 0f) lightIntensity = 0f;
        lightComponent.intensity = lightIntensity;
    }

    void FixedUpdate()
    {
        float directionalLightAngleX = transform.eulerAngles.x < 180 ? transform.eulerAngles.x + 360f : transform.eulerAngles.x;
        directionalLightAngleX += directionalLightAngleRotateSpeed;
        if((directionalLightAngleX > 449f) || (directionalLightAngleX < 271f))
            directionalLightAngleRotateSpeed *= -1;
        if(directionalLightAngleRotateSpeed < 0f) directionalLightAngleX = 540 - directionalLightAngleX;
        transform.rotation = Quaternion.Euler(directionalLightAngleX, -30f, 0f);
    }
}
