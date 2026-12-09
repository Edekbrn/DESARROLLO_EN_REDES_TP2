using Fusion;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Fusion.Addons.Physics;

public class ShotHandler : NetworkBehaviour
{
    //[SerializeField] NetworkPrefabRef _bulletPrefab;
    [SerializeField] NetworkPrefabRef _granadePrefab;

    [SerializeField] Transform _granadeSpawnTransform;
    //[SerializeField] Transform _bulletSpawnTransform;

    public event Action ThrowGranadeA = delegate { };

    public event Action OnShot = delegate { };
    public void Fire()
    {
        if (!HasStateAuthority) return;

        //SpawnBullet();

        //RaycastBullet();

        OnShot();
    }

    public void ThrowGranade(Vector3 aimpoint, float Strength)
    {
        if (!HasStateAuthority) return;
        granade(aimpoint, Strength);
        ThrowGranadeA();
    }
    /*
    void SpawnBullet()
    {
        Runner.Spawn(_bulletPrefab, _bulletSpawnTransform.position, _bulletSpawnTransform.rotation);
    }
    */

    void granade(Vector3 aimpoint, float Strength)
    {

        Vector3 dir = aimpoint - _granadeSpawnTransform.position;
        dir.z = 0f;
        dir.Normalize();

        Vector3 velocity = (dir + Vector3.up * 0.4f).normalized * Strength;
        var Granade = Runner.Spawn(_granadePrefab, _granadeSpawnTransform.position, _granadeSpawnTransform.rotation);

        Granade.gameObject.GetComponent<NetworkRigidbody3D>().Rigidbody.AddForce(velocity, ForceMode.VelocityChange);

    }

    void RaycastBullet()
    {
        Debug.DrawLine(transform.position, transform.position + transform.forward * 2, Color.green, 2f);
        
        Runner.LagCompensation.Raycast(origin: transform.position,
                                        direction: transform.forward,
                                        length: 100,
                                        player: Object.InputAuthority,
                                        hit: out var hitInfo);

        if (hitInfo.Hitbox == null) return;

        if (!hitInfo.Hitbox.transform.root.TryGetComponent(out LifeHandler player)) return;

        player.TakeDamage(25);
    }
}
