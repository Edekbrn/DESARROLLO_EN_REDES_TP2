using System.Collections;
using System.Collections.Generic;
using Fusion;
using UnityEngine;

public enum SpawnerType
{
    Object,
    Player
    }

public class SpawnerObjects : NetworkBehaviour
{
    NetworkObject _CurrentObject;

    public SpawnerType Spawntype;

    public bool AlreadyHasObject() => _CurrentObject != null;
    public void SpawnObject(NetworkPrefabRef obj)
    {
        var Object = Runner.Spawn(obj, transform.position, transform.rotation, null, (runner, spawned) =>
        {
            //spawned.transform.SetParent(transform, true); 
            spawned.GetComponent<PickUpObject>()._ParentId = Id;
        });

        _CurrentObject = Object;

        Object.GetComponent<PickUpObject>().SetSpawner(this);
        

    }

    public void DeleteRef() => _CurrentObject = null;
}
