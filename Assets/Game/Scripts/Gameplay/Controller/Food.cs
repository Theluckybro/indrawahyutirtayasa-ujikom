using UnityEngine;

public class Food : MonoBehaviour
{
    private const float SpeedScale = 0.02f;
    [SerializeField] private float _speed = 300f;
    [SerializeField] private float _lifetime = 3f;

    private void Start()
    {
        Destroy(gameObject, _lifetime);
    }

    void Update()
    {
        transform.Translate(Vector3.forward * _speed * SpeedScale * Time.deltaTime);
    }
}
