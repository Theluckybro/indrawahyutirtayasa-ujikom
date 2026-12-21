using UnityEngine;

public class Animal : MonoBehaviour
{
    private const float SpeedScale = 0.02f;
    
    [SerializeField] private float _speed = 250f;
    [SerializeField] private int _scoreReward = 1;
    [SerializeField] private int _passPenalty = 3;
    [SerializeField] private AudioClip _destroySfx;
    [SerializeField] private ParticleSystem _destroyVfx;
    [SerializeField] private Vector3 _vfxOffset = new Vector3(0f, 1f, 0f);

    private ScoreManager _scoreManager;
    private bool _isFed;
    
    public void Init(ScoreManager scoreManager)
    {
        _scoreManager = scoreManager;
    }
    public void Feed()
    {
        if(_isFed)
        {
            return;
        }
        _isFed = true;
        if (_scoreManager != null)
        {
            _scoreManager.AddScore(_scoreReward);
        }
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySfx(_destroySfx);
        }
        if (_destroyVfx != null)
        {
            Instantiate(_destroyVfx, transform.position + _vfxOffset, Quaternion.identity);
        }
        Destroy(gameObject);
    }

    public void PassPlayer()
    {
        if (_isFed)
        {
            return;
        }

        _isFed = true;
        if (_scoreManager != null)
        {
            _scoreManager.ReduceScore(_passPenalty);
        }
        Destroy(gameObject);
    }

    void Update()
    {
        transform.Translate(Vector3.forward * _speed * SpeedScale * Time.deltaTime);
    }
}
