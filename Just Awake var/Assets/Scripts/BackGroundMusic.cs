using UnityEngine;

public class BackgroundMusic : MonoBehaviour
{
    public AudioSource backgroundMusic;

    void Update()
    {
        if(backgroundMusic.time >= 168f) backgroundMusic.time = 0f;
    }
}
