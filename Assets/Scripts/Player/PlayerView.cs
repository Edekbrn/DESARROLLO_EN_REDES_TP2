using Fusion;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerView : NetworkBehaviour
{
    [SerializeField] GameObject _visualMesh;
    [SerializeField] ParticleSystem _shotParticles;
    NetworkMecanimAnimator _mecanimAnimator;
    [SerializeField] PlayerAim _Aim;
    [Networked, OnChangedRender(nameof(ShowShotParticles))]
    NetworkBool Firing { get; set; }

    public override void Spawned()
    {
        var lifeHandler = GetComponentInParent<LifeHandler>();
        //var pa = GetComponent<PlayerAim>();
        if (lifeHandler)
        {
            lifeHandler.OnDeadStateChanged += ShowMesh;
        }

        var shotComponent = GetComponentInParent<ShotHandler>();

        if (shotComponent)
        {
            shotComponent.OnShot += () => { Firing = !Firing; };
        }
        

        _mecanimAnimator = GetComponent<NetworkMecanimAnimator>();

        if (_mecanimAnimator)
        {
            var movementComponent = GetComponentInParent<NetworkCharacterControllerCustom>();
        
            if (movementComponent)
            {
                movementComponent.OnMovement += MoveAnimation;
            }
        }
    }

    void MoveAnimation(float xAxi)
    {
        _mecanimAnimator.Animator.SetFloat("xAxi", Mathf.Abs(xAxi));
    }

    public void ExecuteDeathAni()
    {
        _mecanimAnimator.Animator.SetBool("Death", true);
    }
    public void ExitDeathAni()
    {
        _mecanimAnimator.Animator.SetBool("Death", false);
    }
    void ShowShotParticles()
    {
        //_shotParticles.Play();
    }
    void ShowMesh(bool isDead)
    {
        //_visualMesh.SetActive(!isDead);
        //Debug.Log("Execute death: " + !isDead);
        _mecanimAnimator.Animator.SetBool("Death", isDead);
        _Aim.SetBodyWeightState(isDead);
    }
}
