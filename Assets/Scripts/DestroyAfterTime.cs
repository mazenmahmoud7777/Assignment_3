using UnityEngine;

public class DestroyAfterTime : MonoBehaviour
{
    [SerializeField] float lifetime = 3f;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }
}
