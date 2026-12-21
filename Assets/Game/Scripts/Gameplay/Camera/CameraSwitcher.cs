using UnityEngine;

public class CameraSwitcher : MonoBehaviour
{
    [SerializeField] private GameManager _gameManager;
    [SerializeField] private Camera _gameplayCamera;
    [SerializeField] private Camera _gameOverCamera;

    private void OnEnable()
    {
        _gameManager.OnGameOver += ShowGameOverCamera;
    }

    private void OnDisable()
    {
        _gameManager.OnGameOver -= ShowGameOverCamera;
    }

    private void Start()
    {
        SetGameOverCameraActive(false);
    }

    private void ShowGameOverCamera()
    {
        SetGameOverCameraActive(true);
    }

    private void SetGameOverCameraActive(bool isActive)
    {
        _gameplayCamera.gameObject.SetActive(!isActive);
        _gameOverCamera.gameObject.SetActive(isActive);
    }
}
