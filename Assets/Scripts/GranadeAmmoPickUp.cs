using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GranadeAmmoPickUp : PickUpObject
{
    [SerializeField] int GranadeAmmount;

    public override void OnGrab(NetworkPlayer Player)
    {
        base.OnGrab(Player);
        var Ammo = Player.gameObject.GetComponent<PlayerWeaponControl>();
        if(Ammo.HasMaxGranade()) return;

        Ammo.AddGranade(GranadeAmmount);
        Runner.Despawn(Object);


    }
}
