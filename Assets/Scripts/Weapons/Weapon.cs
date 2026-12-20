using Fusion;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Weapon : NetworkBehaviour
{
    [SerializeField] WeaponsScriptable _WeaponInfo;
    [SerializeField] Transform _BulletSpawn;

    public Vector3 HandPosition;   
    public Vector3 HandEuler;
    public float Scale;      

    int _CurrentAmmunition;

    float _CurrentTime;

    void Start()
    {
        if(!_WeaponInfo.UnlimitedAmmo)
            _CurrentAmmunition = _WeaponInfo.MaxAmmunition;
        
        _CurrentTime = _WeaponInfo.FireRate;
    }

    void Update()
    {
        if(_CurrentTime < _WeaponInfo.FireRate) _CurrentTime += Time.deltaTime;
    }

    // Vector3 = controller.AimPoint 
    public void Shoot(Vector3 aimPoint, NetworkRunner MyRunner, LifeHandler PlayerWhoSpawned)
    {
        if(_CurrentTime < _WeaponInfo.FireRate) return;

        _CurrentTime = 0;

        if(!_WeaponInfo.UnlimitedAmmo) 
            _CurrentAmmunition--;


        // Aimpoint esta para que el disparo sea preciso. Si aimpoint es zero, entonces es porque aimpoint esta muy cerca de player.
        if(aimPoint != Vector3.zero) 
        {
            // Dirección precisa: de la punta del arma al mouse
            Vector3 dir = aimPoint - _BulletSpawn.position;
            dir.z = 0f;                                   

            // Si el mouse está encima de la punta del arma, usa hacia donde mira el arma
            if (dir.sqrMagnitude < 0.01f)
                dir = _BulletSpawn.forward;

            dir.Normalize();

            // Dispersión opcional sobre la dirección ya apuntada
            float angle = Random.Range(-_WeaponInfo.SpreadAngle, _WeaponInfo.SpreadAngle);
            dir = Quaternion.AngleAxis(angle, Vector3.forward) * dir;


            if(MyRunner.IsServer)
            {
                PlayerRef owner = PlayerWhoSpawned.Object.InputAuthority;

                MyRunner.Spawn(_WeaponInfo.BulletToSpawn, _BulletSpawn.position, Quaternion.LookRotation(dir),
                    owner, 
                    (runner, obj) => obj.GetComponent<Bullet>().SetStats(PlayerWhoSpawned, (byte)_WeaponInfo.Damage));
            }
                
            
            return;
        }

        float angle1 = Random.Range(-_WeaponInfo.SpreadAngle, _WeaponInfo.SpreadAngle);
        Quaternion spreadRot = Quaternion.AngleAxis(angle1, Vector3.forward) * _BulletSpawn.rotation;
        if(MyRunner.IsServer)
            Runner.Spawn(_WeaponInfo.BulletToSpawn, _BulletSpawn.position, spreadRot);
        

    }

    public bool AmmunitionIsOver() => _CurrentAmmunition <= 0;

    public (int, int) GetAmmoAmmount()
    {
        return (_CurrentAmmunition, _WeaponInfo.MaxAmmunition);
    }



}
