using UnityEngine;

public class Food : MonoBehaviour
{
    private const float SpeedScale = 0.02f;
    [SerializeField] private float _speed = 300f;
    [SerializeField] private float _lifetime = 3f;

    private bool _hasHit;

    private void Start()
    {
        Destroy(gameObject, _lifetime);
    }

    void Update()
    {
        transform.Translate(Vector3.forward * _speed * SpeedScale * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_hasHit)
        {
            return;
        }

        Animal animal = other.GetComponentInParent<Animal>();
        if (animal == null)
        {
            return;
        }

        _hasHit = true;
        animal.Feed();
        Destroy(gameObject);
    }
}
