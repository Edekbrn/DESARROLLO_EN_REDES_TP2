using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Fusion;


public class WeaponPickUp : PickUpObject
{
    [SerializeField] Weapon _weapon;

    bool _IsUsed;


    public override void OnGrab(NetworkPlayer Player)
    {
        if (!Object.HasStateAuthority) 
        if(_IsUsed) return;
        var pwc = Player.gameObject.GetComponent<PlayerWeaponControl>();
        if(pwc.CheckIfPlayerHasGun) return;

        if(Runner == null) Debug.Log("Es null");

        base.OnGrab(Player);
        //pwc.GetWeapon(_weapon);
        RPC_Equip(Player.Object);
        _IsUsed = true;
        Runner.Despawn(Object);

    }

    [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
    void RPC_Equip(NetworkObject playerObj)
    {
        playerObj.GetComponent<PlayerWeaponControl>().GetWeapon(_weapon);
    }
    IEnumerator DespawnLater()
    {
        yield return new WaitForSeconds(0.1f);   // deja llegar el RPC antes del despawn
        Runner.Despawn(Object);
    }
    
}
