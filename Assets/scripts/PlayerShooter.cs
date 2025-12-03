using UnityEngine;

public class PlayerShooter : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform shootPoint;

    public float fireRate = 0.25f;
    private float nextFireTime;

    private PlayerMovement pm;

    void Start()
    {
        pm = GetComponent<PlayerMovement>();
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.Space) && Time.time > nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    void Shoot()
    {
        // Determine direction of shot
        Vector2 dir = pm.moveDir;

        // If not moving, use last direction player faced
        if (dir == Vector2.zero)
        {
            dir = new Vector2(pm.lastHorizontalVector, pm.lastVerticalVector);
        }

        // Create bullet
        GameObject bullet = Instantiate(bulletPrefab, shootPoint.position, Quaternion.identity);

        // Give the bullet its direction
        bullet.GetComponent<Bullet>().SetDirection(dir);
    }
}
