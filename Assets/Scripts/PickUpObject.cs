using System.Collections;
using System.Collections.Generic;
using Fusion;
using UnityEngine;

public class PickUpObject : NetworkBehaviour
{
    [Header("Pick Up Properties")]
    [SerializeField] float Radius;
    [SerializeField] LayerMask _PlayerLayer;

    SpawnerObjects _MySpawner;


    [Networked] public NetworkBehaviourId _ParentId { get; set; }
    bool _attached;


    void Update()
    {
        if(Object == null) return;
        if (!Object.HasStateAuthority) return;

        Collider[] hits = Physics.OverlapSphere(transform.position, Radius, _PlayerLayer);

        foreach(var P in hits)
        {
            OnGrab(P.GetComponent<NetworkPlayer>());
        }
    }

    public void SetSpawner(SpawnerObjects so)
    {
        _MySpawner = so;
        transform.parent = so.gameObject.transform;
    }

    public virtual void OnGrab(NetworkPlayer Player)
    {
        if(_MySpawner != null) _MySpawner.DeleteRef();
        
    }


    // Esto esta para que cliente se enganche con un parent
    public override void Spawned() => TryAttach();

    public override void Render()
    {
        if (!_attached) TryAttach();
    }

    void TryAttach()
    {
        if (!_ParentId.IsValid) { _attached = true; return; }

        if (Runner.TryFindBehaviour(_ParentId, out SpawnerObjects parent))
        {
            transform.SetParent(parent.transform, true);
            transform.localPosition = Vector3.zero;
            _attached = true;
        }
    }
}
