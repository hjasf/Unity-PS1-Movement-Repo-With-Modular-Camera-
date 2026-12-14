using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
public class TankMovementVisual : MonoBehaviour
{
    public Animator ani;
    public NavMeshAgent Agent;
    [SerializeField] Transform Anchor;
    public bool HasReachedDestination;
    public bool HasNotReachedDestination;
    public bool isCrouching;
    public Vector3 v3;
    public RuntimeAnimatorController crouchController;
    public RuntimeAnimatorController walkController;
    void Start()
    {
        Anchor = GameObject.Find("Anchor").transform;
        Agent = GetComponent<NavMeshAgent>();
    }
    void Update()
    {
        ani.SetBool("Walking", HasNotReachedDestination);
        Agent.SetDestination(Anchor.position);
        v3 = Agent.velocity;
        if (HasReachedDestination)
        {
            HasNotReachedDestination = false;
        }
        else if (!HasReachedDestination)
        {
            HasNotReachedDestination = true;
        }
        if (!Agent.pathPending)
        {
            if (Agent.remainingDistance <= Agent.stoppingDistance)
            {
                if (!Agent.hasPath || Agent.velocity.sqrMagnitude == 0f)
                {
                    HasReachedDestination = true;
                }
                else
                {
                    HasReachedDestination = false;
                }
            }
        }
        if (!HasReachedDestination && !Input.GetKey(KeyCode.R))
        {
            Agent.isStopped = false;
        }
        else
        {
            Agent.isStopped = true;
            Agent.velocity = Vector3.zero;
        }
        if (Input.GetKey(KeyCode.LeftControl))
        {
            ChangeAnimationController(crouchController);
            Agent.speed = 1.5f;
            isCrouching = true;
        }
        else if (!Input.GetKey(KeyCode.LeftControl))
        {
            ChangeAnimationController(walkController);
            Agent.speed = 3.5f;
            isCrouching = false;
        }
    }
    public void ChangeAnimationController(RuntimeAnimatorController controller)
    {
        if (ani != null && controller != null)
        {
            ani.runtimeAnimatorController = controller;
        }
    }
    void OnTriggerExit(Collider other)
    {
        if (other.tag == "Anchor")
        {
            HasReachedDestination = false;
        }
    }
}