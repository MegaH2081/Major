using Photon.Pun;
using UnityEngine;

public class AutomaticRifle : Gun
{
    [SerializeField] Camera cam;
    [SerializeField] float fireRate = 10f; // Shots per second
    [SerializeField] AudioClip shootSound; 
    [SerializeField] AudioSource audioSource; 
    [SerializeField] ParticleSystem muzzleFlash;
    
    PhotonView PV;
    private float nextTimeToFire = 0f;

    void Awake()
    {
        PV = GetComponent<PhotonView>();

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    public override void Use()
    {
        // Start automatic shooting when Use is called
        if (Time.time >= nextTimeToFire)
        {
            nextTimeToFire = Time.time + 1f / fireRate;
            Shoot();
        }
    }

    void Update()
    {
        // Continue automatic fire while mouse button is held down
        if (Input.GetButton("Fire1") && Time.time >= nextTimeToFire)
        {
            nextTimeToFire = Time.time + 1f / fireRate;
            Shoot();
        }

        
    }

    

    void Shoot()
    {
        // Play muzzle flash and sound locally
        if (muzzleFlash != null)
            muzzleFlash.Play();

        // Play shoot sound locally
        if (shootSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(shootSound);
        }
        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f));
        ray.origin = cam.transform.position;
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            hit.collider.gameObject.GetComponent<IDamageable>()?.TakeDamage(((GunInfo)itemInfo).damage);
            PV.RPC("RPC_Shoot", RpcTarget.All, hit.point, hit.normal);
        }


    }

    [PunRPC]
    void RPC_Shoot(Vector3 hitPosition, Vector3 hitNormal)
    {
        // Play muzzle flash and sound for other players
        if (muzzleFlash != null)
            muzzleFlash.Play();
            
        // Play shoot sound for other players
        if (shootSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(shootSound);
        }
        Collider[] colliders = Physics.OverlapSphere(hitPosition, 0.4f);
        if (colliders.Length != 0)
        {
            GameObject bulletImpactObj = Instantiate(bulletImpactPrefab, hitPosition + hitNormal * 0.001f, Quaternion.LookRotation(hitNormal, Vector3.up) * bulletImpactPrefab.transform.rotation);
            Destroy(bulletImpactObj, 10f);
            bulletImpactObj.transform.SetParent(colliders[0].transform);
        }
    }
}