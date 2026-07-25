using UnityEngine;

public class BackGroundMusic : MonoBehaviour
{
    public AudioSource BackgroundMusic;

    void Update()
    {
        if(BackgroundMusic.time >= 168f) BackgroundMusic.time = 0f;
    }
}
