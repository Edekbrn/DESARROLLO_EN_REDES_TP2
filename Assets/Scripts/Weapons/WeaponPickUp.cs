using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponPickUp : PickUpObject
{
    [SerializeField] Weapon _weapon;



    public override void OnGrab(NetworkPlayer Player)
    {
        base.OnGrab(Player);
        var pwc = Player.gameObject.GetComponent<PlayerWeaponControl>();
        pwc.GetWeapon(_weapon);
        Runner.Despawn(Object);



    }
    
}
