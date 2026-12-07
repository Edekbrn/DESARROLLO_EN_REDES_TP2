using Fusion;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PlayerWeaponControl : NetworkBehaviour
{
    [SerializeField] Weapon DefaultWeapon;
    [SerializeField] Transform SocketWeapon;

    Weapon _CurrentWeapon;

    float _RateToShoot;



    public void Shoot(Vector3 AimPoint)
    {
        if(_CurrentWeapon != null)
        {
            _CurrentWeapon.Shoot(AimPoint);
            if(_CurrentWeapon.AmmunitionIsOver())
            {
                Debug.Log("Despawn");
                // Despawn Object.
                Runner.Despawn(_CurrentWeapon.Object);
                _CurrentWeapon = null;
                DefaultWeapon.gameObject.SetActive(true);
            
            }
            return;
        }

        DefaultWeapon.Shoot(AimPoint);

    }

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

    }
}
