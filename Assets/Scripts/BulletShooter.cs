using UnityEngine;

public class BulletShooter : MonoBehaviour
{
    [Header("Bullet Settings")]
    [Tooltip("Drag your Sphere Prefab here")]
    public GameObject bulletPrefab;

    [Tooltip("How fast the bullet shoots")]
    public float shootForce = 2000f;

    void Update()
    {

        if (Input.GetMouseButtonDown(0))
        {
            Shoot();
        }
    }

    void Shoot()
    {

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        GameObject bullet = Instantiate(bulletPrefab, Camera.main.transform.position, Quaternion.identity);

        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.AddForce(ray.direction * shootForce);
        }

        Destroy(bullet, 4f);
    }
}