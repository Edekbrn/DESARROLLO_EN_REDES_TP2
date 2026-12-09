using System.Collections;
using System.Collections.Generic;
using Fusion;
using UnityEngine;

public class PickUpObject : NetworkBehaviour
{
    [Header("Pick Up Properties")]
    [SerializeField] float Radius;
    [SerializeField] LayerMask _PlayerLayer;

    void Update()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, Radius, _PlayerLayer);

        foreach(var P in hits)
        {
            OnGrab(P.GetComponent<NetworkPlayer>());
        }
    }


    public virtual void OnGrab(NetworkPlayer Player)
    {

        
    }
}
