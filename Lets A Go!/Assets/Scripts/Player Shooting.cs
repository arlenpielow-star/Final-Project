using UnityEngine;

public class PlayerShooting : MonoBehaviour
{

    public GameObject projectilePrefab;
    public Transform firePoint;
    public float launchForce = 1000f;
    public float fireRateDelay;
    bool betweenShots;
    public Transform spawnPoint;
    private Camera fpsCam;
    private LineRenderer laserLine;
    public RaycastHit hit;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        fpsCam = GetComponentInParent<Camera>();
        laserLine = GetComponentInParent<LineRenderer>();

    }



    // Update is called once per frame
    void Update()
    {
        
        if (Input.GetButton("Fire1"))
        {

            Shoot();

        }

    }

    void Shoot()
    {

        if (!betweenShots)
        {

            Vector3 rayOrigin = fpsCam.ViewportToWorldPoint(new Vector3(.1f, .1f, .0f));

            if(Physics.Raycast(rayOrigin, fpsCam.transform.forward, out hit))
            {

                Vector3 direction = (hit)

            }

            Rigidbody rb = Instantiate(projectilePrefab, firePoint.position, firePoint.rotation).GetComponent<Rigidbody>();
            rb.AddForce(firePoint.forward * launchForce);

        }

        

    }

}
