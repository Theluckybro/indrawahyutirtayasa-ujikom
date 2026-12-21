using UnityEngine;

public class SceneBgm : MonoBehaviour
{
    [SerializeField] private AudioClip _bgm;

    private void Start()
    {
        if (AudioManager.Instance == null)
        {
            return;
        }

        AudioManager.Instance.PlayBgm(_bgm);
    }
}
