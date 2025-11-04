using UnityEngine;

public class BulletSpawner : MonoBehaviour
{
    [SerializeField] GameObject bulletPrefab; // drag bullet prefab here
    [SerializeField] float bulletSpeed = 10f; // tweak as you like

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            SpawnBullet();
        }
    }

    void SpawnBullet()
    {
        if (!bulletPrefab) return;

        // Create the bullet at spawner position & rotation
        GameObject bullet = Instantiate(bulletPrefab, transform.position, transform.rotation);

        // Add forward velocity
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        if (rb)
        {
            rb.linearVelocity = transform.forward * bulletSpeed;
        }
    }
}
