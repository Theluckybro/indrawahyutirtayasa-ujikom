using UnityEngine;

public class PauseUI : MonoBehaviour
{
    [SerializeField] private GameManager _gameManager;
    [SerializeField] private GameObject _panel;

    private void OnEnable()
    {
        _gameManager.OnPauseChanged += SetPanelVisible;
    }

    private void OnDisable()
    {
        _gameManager.OnPauseChanged -= SetPanelVisible;
    }

    private void Start()
    {
        _panel.SetActive(false);
    }

    public void OnResumeClicked()
    {
        _gameManager.ResumeGame();
    }

    private void SetPanelVisible(bool isVisible)
    {
        _panel.SetActive(isVisible);
    }
}
