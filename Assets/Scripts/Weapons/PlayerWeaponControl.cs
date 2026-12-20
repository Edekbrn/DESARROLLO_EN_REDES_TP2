using Fusion;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Fusion.Addons.Physics;


public struct AmmoCount : INetworkStruct
{
    public int Current;
    public int Total;
    public bool IsInfinite;
}

public class PlayerWeaponControl : NetworkBehaviour
{
    [Header("Weapon")]
    [SerializeField] Weapon DefaultWeapon;
    [SerializeField] Transform SocketWeapon;
    [SerializeField] float PlayerRadius;

    //[Networked, OnChangedRender(nameof(CurrentGranadeChange))]
    Weapon _CurrentWeapon { get; set; }


    [Header("Granade")]
    [SerializeField] NetworkPrefabRef _granadePrefab;

    [SerializeField] Transform _granadeSpawnTransform;
    [SerializeField] int MaxGranade;

    [Networked, OnChangedRender(nameof(CurrentGranadeChange))]
    int _CurrentGranade { get; set; }

    [Networked, OnChangedRender(nameof(OnAmmoInfoChange))] public AmmoCount _AmmoInfo { get; set; }
    
    AmmoUI _AmmoUI;

    public event Action OnDespawn = delegate { };
    public event Action OnGettingKill = delegate { };

    public override void Spawned()
    {
        _CurrentGranade = MaxGranade;
        _AmmoUI = AmmoUIHandler.Instance.CreateNewAmmoItem(this);

        OnDespawn += OnDeath;

        var lifeHandler = GetComponent<LifeHandler>();

        lifeHandler.OnDeadStateChanged += (b) =>
        {
            OnDespawn?.Invoke();
        };
        if(TryGetComponent<LifeHandler>(out LifeHandler component))
        {
            //component.OnDeadStateChanged += (b) =>
            //{
            //    enabled = !b;
            //};

            component.OnResurrect += () =>
            {
                OnDeath();
            };
        }


    }

    public void Shoot(Vector3 AimPoint)
    {
        if(AimpointIsCloseToPlayer(AimPoint)) AimPoint = Vector3.zero;
        if(_CurrentWeapon != null)
        {
            _CurrentWeapon.Shoot(AimPoint, Runner);
            if(_CurrentWeapon.AmmunitionIsOver())
            {
                // Despawn Object.
                Runner.Despawn(_CurrentWeapon.Object);
                _CurrentWeapon = null;
                DefaultWeapon.gameObject.SetActive(true);

                // Set UI
                var NewInfo = _AmmoInfo;
                NewInfo.IsInfinite = true;
                _AmmoInfo = NewInfo;
            
            } else
            {
                // Set UI
                var am = _CurrentWeapon.GetAmmoAmmount();
                var NewInfo = _AmmoInfo;
                NewInfo.Current = am.Item1;                
                _AmmoInfo = NewInfo;
            }
            return;
        }

        DefaultWeapon.Shoot(AimPoint, Runner);

    }

    bool AimpointIsCloseToPlayer(Vector3 AimPoint) => Vector3.Distance(transform.position, AimPoint) < PlayerRadius;

    public void GetWeapon(Weapon newWeapon)
    {
        _CurrentWeapon = newWeapon;
        DefaultWeapon.gameObject.SetActive(false);

        // Set position, rotation and scale of weapon
        Transform w = newWeapon.transform;
        w.SetParent(SocketWeapon.transform, false);
        w.localPosition = newWeapon.HandPosition;
        w.localRotation = Quaternion.Euler(newWeapon.HandEuler);
        w.localScale = new Vector3(newWeapon.Scale, newWeapon.Scale, newWeapon.Scale);

        // Set UI
        var am = _CurrentWeapon.GetAmmoAmmount();
        var NewInfo = _AmmoInfo;

        NewInfo.Current = am.Item1;
        NewInfo.Total = am.Item2;
        NewInfo.IsInfinite = false;
        
        _AmmoInfo = NewInfo;

    }

    public bool CheckIfPlayerHasGun => _CurrentWeapon != null;

    public void OnAmmoInfoChange()
    {
        _AmmoUI.SetAmmoText(_AmmoInfo.Current, _AmmoInfo.Total, _AmmoInfo.IsInfinite);
    }
    

    void OnDeath()
    {
        if(_CurrentWeapon != null)
        {
            // Despawn Object.
            Runner.Despawn(_CurrentWeapon.Object);
            _CurrentWeapon = null;
            DefaultWeapon.gameObject.SetActive(true);

            // Set UI
            var NewInfo = _AmmoInfo;
            NewInfo.IsInfinite = true;
            _AmmoInfo = NewInfo;
        }
        _CurrentGranade = MaxGranade;
    }

    #region  Granade logic
    public void ThrowGranade(Vector3 aimpoint, float Strength)
    {
        if (!HasStateAuthority) return;
        granade(aimpoint, Strength);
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
        _AmmoUI.SetGranades(_CurrentGranade);
    }
    #endregion
}
