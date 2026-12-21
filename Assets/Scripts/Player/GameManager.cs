using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Fusion;
using System;
using System.Linq;


public enum GameRules
{
    Time,
    Lives,
}

public class GameManager : NetworkBehaviour
{
    public static GameManager Instance { get; private set; }

    public event Action OnPlayerDefeat = delegate { };


    [Header("Scenario spawn")]
    [SerializeField] NetworkObject[] _ScenariosPrefabs;
    [SerializeField] NetworkTransform _PlaceToSpawn;
    [Header("Player")]
    [SerializeField] NetworkPrefabRef _playerPrefab;
    readonly Dictionary<PlayerRef, NetworkObject> _playersInGame = new();

    [Header("ObjectsToSpawn")]
    [SerializeField] NetworkPrefabRef[] ObjectsThatCanSpawn;

    [SerializeField] float MaxTimeSpawnObject;
    float _CurrentTimer;
    [Networked] TickTimer SpawnTimer { get; set; }

    [Header("UI")]
    [SerializeField] Canvas _winImage;
    [SerializeField] Canvas _defeatImage;
    [SerializeField] Canvas _eliminatedCanvas;


    NetworkBool _StartGame;

    SpawnerObjects[] _ObjectSpawners;
    SpawnerObjects[] _PlayerSpawners;


    private void Awake()
    {
        Instance = this;
    }


    public override void FixedUpdateNetwork()
    {
        if(!_StartGame) return;
        if (!Object.HasStateAuthority) return;

        if (SpawnTimer.Expired(Runner))
        {
            SpawnObject();
            SpawnTimer = TickTimer.CreateFromSeconds(Runner, MaxTimeSpawnObject);
        }

    }

    // When match is created, this gets executed from NetworkRunner
    public void PrepareGame(NetworkRunner runner, (GameRules, int)? Rules)
    {
        if (!runner.IsServer) return;


        ScenarioCreator(runner);


        // Spawn Players
        int i = 0;
        foreach (var player in runner.ActivePlayers)
            SpawnPlayer(runner, player, i++);

        // Set ruleset, victory and lose conditions.
        if(Rules.HasValue)
        {
            switch(Rules.Value.Item1)
            {
                case GameRules.Lives:
                    SetGamemodeLives();
                    break;
                case GameRules.Time:
                    break;


            }
        } else
        {
            // Debug purposes
            SetGamemodeLives();
        }
        _StartGame = true;
        SpawnTimer = TickTimer.CreateFromSeconds(Runner, MaxTimeSpawnObject);


    }



    void ScenarioCreator(NetworkRunner runner)
    {
        var prefab = _ScenariosPrefabs[UnityEngine.Random.Range(0, _ScenariosPrefabs.Length)];

        if (!prefab.TryGetComponent<Scenario>(out var proto))
        {
            Debug.LogWarning("No scenario script", prefab);
            return;
        }

        Vector3 pos = _PlaceToSpawn.transform.TransformPoint(proto.GetOffset);
        var obj = runner.Spawn(prefab, pos, _PlaceToSpawn.transform.rotation);

        var stage = obj.GetComponent<Scenario>();
        _ObjectSpawners = stage.GetObjectSpawners;
        _PlayerSpawners = stage.GetPlayerSpawners;
        
    }

    void SpawnObject()
    {
        
        // Elijo un numero al azar dentro de mi array de CurrentSpawners
        int SpawnerToCheck = UnityEngine.Random.Range(0, _ObjectSpawners.Length);
        // Spawner es un script que comprueba si tiene un objeto ya spawneado
        // Creo una referencia vacia y luego compruebo si fue rellenado.
        SpawnerObjects SpawnerSelected = null;


        for(int i = 0; i < _ObjectSpawners.Length; i++)
        {
            // Si el spawner no tiene una referencia, entonces elijo ese spawner 
            if(!_ObjectSpawners[SpawnerToCheck].AlreadyHasObject())
            {
                SpawnerSelected = _ObjectSpawners[SpawnerToCheck];
                break;
            }

            // Cambio de spawner
            SpawnerToCheck++;
            if(SpawnerToCheck >= _ObjectSpawners.Length) SpawnerToCheck = 0;
        }

        if(SpawnerSelected != null)
        {
            // Instanciar objeto
            int ObjectToSelect = UnityEngine.Random.Range(0, ObjectsThatCanSpawn.Length);
            SpawnerSelected.SpawnObject(ObjectsThatCanSpawn[ObjectToSelect]);
        }
            

    }


    public void SpawnAllPlayers(NetworkRunner runner)
    {
        if (!runner.IsServer) return;

        int i = 0;
        foreach (var player in runner.ActivePlayers)
            SpawnPlayer(runner, player, i++);

    }

    void SpawnPlayer(NetworkRunner runner, PlayerRef player, int index)
    {
        if (_playersInGame.ContainsKey(player)) return; // evita duplicados

        var point = _PlayerSpawners[index % _PlayerSpawners.Length];
        var obj = runner.Spawn(_playerPrefab, point.transform.position, point.transform.rotation, inputAuthority: player);
        //var obj = runner.Spawn(_playerPrefab, _spawns.transform.position, _spawns.transform.rotation, inputAuthority: player);
        runner.SetPlayerObject(player, null);
        _playersInGame[player] = obj;
    }



    void SetGamemodeLives(int Lives = 3)
    {
        Debug.Log("Here");
        foreach(var t in _playersInGame.Values)
            t.GetComponent<LifeHandler>().SetLives(Lives);
        
    }

    public void LivesMode_OnPlayerEliminated(PlayerRef player)
    {
        if (!Runner.IsServer) return;

        //Debug.Log("Someone got eliminated");
        PlayerRef LastAlive = PlayerRef.None;
        int PlayerAlives = 0;
        foreach(var t in _playersInGame)
        {
            if(!t.Value.GetComponent<LifeHandler>().NoLives)
            {
                LastAlive = t.Key;
                PlayerAlives++;
            }
        }
        //Debug.Log(PlayerAlives);



        if(PlayerAlives <= 1)
            RPC_ShowResult(LastAlive);
         // Activar canvas de eliminado
        RPC_ShowEliminated(player);
        
    }
    [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
    void RPC_ShowEliminated(PlayerRef eliminated)
    {
        if (eliminated != Runner.LocalPlayer) return;
        _eliminatedCanvas.gameObject.SetActive(true);
        
    }

    [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
    void RPC_ShowResult(PlayerRef winner)
    {
        bool isWinner = winner != PlayerRef.None && winner == Runner.LocalPlayer;

        _winImage.gameObject.SetActive(isWinner);
        _defeatImage.gameObject.SetActive(!isWinner);
        
        //if (winner != PlayerRef.None && Runner.TryGetPlayerObject(winner, out NetworkObject winnerObj))
        //{
        //    var controller = winnerObj.GetComponent<PlayerController>();   
        //    if (controller != null) controller.enabled = false;
        //}
    }


    public GameObject GetRandomPlayerSpawn()
    {
        return _PlayerSpawners[UnityEngine.Random.Range(0, _ScenariosPrefabs.Length)].gameObject;

    }



    // UIS
    public void TriggerWin()
    {
        if (Runner.LocalPlayer == Object.InputAuthority)
        {
            _winImage.gameObject.SetActive(true);
            _defeatImage.gameObject.SetActive(false);
        }
    }

    public void Defeat()
    {
        OnPlayerDefeat();
        _defeatImage.gameObject.SetActive(true);
    }
}