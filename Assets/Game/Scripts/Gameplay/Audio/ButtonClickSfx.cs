using UnityEngine;
using UnityEngine.UI;

public class ButtonClickSFX : MonoBehaviour
{
    [SerializeField] private AudioClip _clickSfx;

    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(PlayClick);
    }

    private void PlayClick()
    {
        if(AudioManager.Instance == null)
        {
            return;
        }
        AudioManager.Instance.PlaySfx(_clickSfx);
    }
}
