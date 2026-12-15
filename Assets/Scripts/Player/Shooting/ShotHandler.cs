using Fusion;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Fusion.Addons.Physics;

public class ShotHandler : NetworkBehaviour
{
    //[SerializeField] NetworkPrefabRef _bulletPrefab;
    [Header("Granade")]
    [SerializeField] NetworkPrefabRef _granadePrefab;

    [SerializeField] Transform _granadeSpawnTransform;
    [SerializeField] int MaxGranade;

    [Networked, OnChangedRender(nameof(CurrentGranadeChange))]
     int _CurrentGranade { get; set; }

    //[SerializeField] Transform _bulletSpawnTransform;

    public event Action ThrowGranadeA = delegate { };

    public event Action OnShot = delegate { };

    AmmoUI test;



    public override void Spawned()
    {
        _CurrentGranade = MaxGranade;
        //test = AmmoUIHandler.Instance.CreateNewAmmoItem(this);
    }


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

    public bool HasGranade() => _CurrentGranade > 0;
    public bool HasMaxGranade() => _CurrentGranade == MaxGranade;

    public void AddGranade(int NewGranades)
    {
        if(_CurrentGranade + NewGranades > MaxGranade) NewGranades = MaxGranade;

        _CurrentGranade += NewGranades;
    }


    void granade(Vector3 aimpoint, float Strength)
    {
        _CurrentGranade--;
        Vector3 dir = aimpoint - _granadeSpawnTransform.position;
        dir.z = 0f;
        dir.Normalize();

        Vector3 velocity = (dir + Vector3.up * 0.4f).normalized * Strength;
        var Granade = Runner.Spawn(_granadePrefab, _granadeSpawnTransform.position, _granadeSpawnTransform.rotation);

        Granade.gameObject.GetComponent<NetworkRigidbody3D>().Rigidbody.AddForce(velocity, ForceMode.VelocityChange);

    }
    void CurrentGranadeChange()
    {
        test.SetGranades(_CurrentGranade);
    }



    /*
    void SpawnBullet()
    {
        Runner.Spawn(_bulletPrefab, _bulletSpawnTransform.position, _bulletSpawnTransform.rotation);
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
    */
}
