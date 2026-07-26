using UnityEngine;

public class IslandAutoDestroy : MonoBehaviour
{
    [Header("Destroy Settings")]
    public float destroyHeightOffset = 150f;

    private Transform _playerTransform;

    private void Start()
    {
        if (PlayerController.Instance != null)
        {
            _playerTransform = PlayerController.Instance.transform;
        }
        else if (GameManager.Instance != null && GameManager.Instance.player != null)
        {
            _playerTransform = GameManager.Instance.player.transform;
        }
    }

    private void Update()
    {
        if (_playerTransform == null) return;

        if (transform.position.y > _playerTransform.position.y + destroyHeightOffset)
        {
            Destroy(gameObject);
        }
    }
}
