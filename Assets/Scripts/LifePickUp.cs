using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LifePickUp : PickUpObject
{
    [SerializeField] byte LifeValue;

    public override void OnGrab(NetworkPlayer Player)
    {
        base.OnGrab(Player);
        var Life = Player.gameObject.GetComponent<LifeHandler>();
        if(Life.IsInMaxHealth()) return;

        Life.HealLife(LifeValue);
        Runner.Despawn(Object);


    }
}
