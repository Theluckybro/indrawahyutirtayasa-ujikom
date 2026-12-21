using UnityEngine;

public class AnimalPassZone : MonoBehaviour
{
    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        Animal animal = other.GetComponentInParent<Animal>();
        if (animal == null)
        {
            return;
        }

        animal.PassPlayer();
    }
}
