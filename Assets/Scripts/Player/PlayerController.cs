using Fusion;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(NetworkCharacterControllerCustom))]
[RequireComponent(typeof(PlayerWeaponControl))]
[RequireComponent(typeof(LifeHandler))]
public class PlayerController : NetworkBehaviour
{
    NetworkCharacterControllerCustom _movementHandler;
    //ShotHandler _shotHandler;
    PlayerWeaponControl _PlayerWeapon;
    private bool _canThrowGranade = true;

    [Header("Granade")]
    [SerializeField] int _cooldowndGranade = 2;
    [SerializeField] float MaxStrength;
    [SerializeField] float StrengthRate;
    [Networked] NetworkButtons PreviousButtons { get; set; }
    [Networked] float _CurrentStrength { get; set; }

    TickTimer _lifeTimer = TickTimer.None;

    [SerializeField] Transform aimPivot; // un empty a la altura del pecho, hijo del root

    [Networked] public Vector3 AimPoint { get; set; }   // nuevo

    public override void Spawned()
    {
        _movementHandler = GetComponent<NetworkCharacterControllerCustom>();
        _PlayerWeapon = GetComponent<PlayerWeaponControl>();
        //_shotHandler = GetComponent<ShotHandler>();

        var lifeHandler = GetComponent<LifeHandler>();

        lifeHandler.OnDeadStateChanged += (b) =>
        {
            enabled = !b;
        };

        lifeHandler.OnResurrect += () =>
        {
            var Pos = GameManager.Instance.GetRandomPlayerSpawn().transform.position;
            if(Pos == null) Pos = transform.position;
            //_movementHandler.Teleport(transform.position + Vector3.up * 2.5f);
            _movementHandler.Teleport(Pos
                 + Vector3.up * 2.5f);
        };
    }

    public override void FixedUpdateNetwork()
    {
        if (!GetInput(out NetworkInputData inputs)) return;

        // Debug
        /*
        if (Object.HasInputAuthority && !Object.HasStateAuthority)
            Debug.Log($"tick {Runner.Tick} resim={Runner.IsResimulation} y={transform.position.y:F4} grounded={GetComponent<NetworkCharacterControllerCustom>().Grounded}");
        if (Object.HasInputAuthority && !Object.HasStateAuthority && !Runner.IsResimulation)
        {
            var ps = gameObject.scene.GetPhysicsScene();
            Vector3 o = transform.position + Vector3.up * 0.5f;

            bool a = ps.Raycast(o, Vector3.down, out var h1, 2f);
            Physics.SyncTransforms();
            bool b = ps.Raycast(o, Vector3.down, out var h2, 2f);

            Debug.Log($"antes: {(a ? h1.collider.name + " y=" + h1.point.y.ToString("F3") : "nada")} | despues de sync: {(b ? h2.collider.name + " y=" + h2.point.y.ToString("F3") : "nada")}");
        }
        */
        //Movimiento
        var direction = Vector3.forward * inputs.movementInput;
        Physics.SyncTransforms();            
        _movementHandler.Move(direction);



        //Disparo && HasStateAuthority
        if (inputs.isFirePressed )
        {
            _PlayerWeapon.Shoot(AimPoint);
        }
        
        AimPoint = inputs.MousePosition;

        
        float dirX = AimPoint.x - aimPivot.position.x;
        if (Mathf.Abs(dirX) > 0.05f)
            transform.rotation = Quaternion.Euler(0f, dirX >= 0f ? 90f : -90f, 0f);




        //Salto
        if (inputs.networkButtons.IsSet(MyButtons.Jump))
        {
            _movementHandler.Jump();
        }

        //Granada
        /*
        if (inputs.isgranade && _canThrowGranade)
        {
            ThrowGranadeWithCooldown(AimPoint);
           // _shotHandler.ThrowGranade();
        } 
        */

        // Granade
        if(!_PlayerWeapon.HasGranade()) return;

        bool holding  = inputs.GranadeButton.IsSet(MyButtons.Granade);
        bool released = inputs.GranadeButton.GetReleased(PreviousButtons).IsSet(MyButtons.Granade);

        if (holding && _canThrowGranade)
            _CurrentStrength += Runner.DeltaTime * StrengthRate;

        if (released && _canThrowGranade)
        {
            if (_CurrentStrength > MaxStrength) _CurrentStrength = MaxStrength;
            ThrowGranadeWithCooldown();
            _CurrentStrength = 0;
        }

        PreviousButtons = inputs.GranadeButton;

    }
    private void ThrowGranadeWithCooldown()
    {
        _canThrowGranade = false;
        //_shotHandler.ThrowGranade(AimPoint, _CurrentStrength);
        _PlayerWeapon.ThrowGranade(AimPoint, _CurrentStrength);
        _lifeTimer = TickTimer.CreateFromSeconds(Runner, _cooldowndGranade);

        StartCoroutine(ResetGranadeCooldown());
    }

    private IEnumerator ResetGranadeCooldown()
    {
        while (!_lifeTimer.Expired(Runner))
        {
            yield return null;
        }

        _canThrowGranade = true;
    }
}
