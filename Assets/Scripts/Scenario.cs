using System.Collections;
using System.Collections.Generic;
using Fusion;
using UnityEngine;

public class Scenario : NetworkBehaviour
{

    [SerializeField] Vector3 Offset;
    Transform _Parent;
    [SerializeField] SpawnerObjects[] _PlayerSpawners;
    [SerializeField] SpawnerObjects[] _ObjectSpawners;


    public SpawnerObjects[] GetPlayerSpawners => _PlayerSpawners;
    public SpawnerObjects[] GetObjectSpawners => _ObjectSpawners;
    public Vector3 GetOffset => Offset;

    public void SetScenarioPosition(Transform parent)
    {
        _Parent = parent;
        transform.SetParent(parent);
        transform.localPosition = GetOffset;
    }


    public override void Spawned()
    {
        transform.localPosition = GetOffset;
    }


}
