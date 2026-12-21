using UnityEngine;

public class Animal : MonoBehaviour
{
    private const float SpeedScale = 0.02f;
    
    [SerializeField] private float _speed = 250f;

    private bool _isFed;
    
    public void Feed()
    {
        if(_isFed)
        {
            return;
        }
        _isFed = true;
        Destroy(gameObject);
    }

    public void PassPlayer()
    {
        if (_isFed)
        {
            return;
        }

        _isFed = true;
        Destroy(gameObject);
    }

    void Update()
    {
        transform.Translate(Vector3.forward * _speed * SpeedScale * Time.deltaTime);
    }
}
