using Photon.Pun;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SingleShotGun : Gun
{
    [SerializeField] Camera cam;
    [SerializeField] AudioClip shootSound; 
    [SerializeField] AudioSource audioSource; 
    [SerializeField] ParticleSystem muzzleFlash;

    PhotonView PV;

    void Awake()
    {
        PV = GetComponent<PhotonView>();
        
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }
    
    public override void Use()
    {
        Shoot(); // This should only be called once per click
    }

    void Shoot()
    {
        if (muzzleFlash != null)
            muzzleFlash.Play();
            
        if (shootSound != null && audioSource != null)
            audioSource.PlayOneShot(shootSound);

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
        if (muzzleFlash != null)
            muzzleFlash.Play();
            
        if (shootSound != null && audioSource != null)
            audioSource.PlayOneShot(shootSound);

        Collider[] colliders = Physics.OverlapSphere(hitPosition, 0.3f);
        if (colliders.Length != 0)
        {
            GameObject bulletImpactObj = Instantiate(bulletImpactPrefab, hitPosition + hitNormal * 0.001f, Quaternion.LookRotation(hitNormal, Vector3.up) * bulletImpactPrefab.transform.rotation);
            Destroy(bulletImpactObj, 10f);
            bulletImpactObj.transform.SetParent(colliders[0].transform);
        }
    }
}