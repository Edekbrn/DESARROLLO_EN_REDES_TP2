using Fusion;
using Fusion.Addons.Physics;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(NetworkRigidbody3D))]
public class Bullet : NetworkBehaviour
{
    [SerializeField] byte _dmg = 25;
    TickTimer _lifeTimer = TickTimer.None;

    LifeHandler _PlayerWhoSpawned;

    public override void Spawned()
    {
        GetComponent<NetworkRigidbody3D>().Rigidbody.AddForce(transform.forward * 50, ForceMode.VelocityChange);

        if (HasStateAuthority)
        {
            _lifeTimer = TickTimer.CreateFromSeconds(Runner, 2);
        }
    }

    public override void FixedUpdateNetwork()
    {
        if (!_lifeTimer.Expired(Runner)) return;
        
        DespawnObject();
    }

    void DespawnObject()
    {
        Runner.Despawn(Object);
    }

    public void SetStats(LifeHandler PlayerWhoSpawned, byte Damage)
    {
        _PlayerWhoSpawned = PlayerWhoSpawned;
        _dmg = Damage;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!Object || !HasStateAuthority) return;

        if (other.TryGetComponent(out LifeHandler player))
        {
            
            if(player == _PlayerWhoSpawned) return; // Evita que player se autodañe
            player.TakeDamage(_dmg);
        }

        DespawnObject();
    }
}
