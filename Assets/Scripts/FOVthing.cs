using System;
using System.Collections;
using UnityEngine;

public class FOVthing : MonoBehaviour
{
    [Range(0,360)]
    public float angle;
    public float radius;
    public LayerMask targetMask;
    public LayerMask obstructionMask;
    private bool _detectedPlayer;

    private void Start()
    {
        StartCoroutine(FOVRoutine());
        _detectedPlayer = false;
    }

    void Update()
    {
        
    }

    private IEnumerator FOVRoutine()
    {
        WaitForSeconds wait = new WaitForSeconds(0.1f);
        while (true)
        {
            yield return wait;
            FOVCheck();
        }
    }

    private void FOVCheck()
    {
        Collider[] rangeChecks = Physics.OverlapSphere(transform.position, radius, targetMask);

        if (rangeChecks.Length != 0)
        {
            Transform target = rangeChecks[0].transform;
            Vector3 directionToTarget = (target.position - transform.position).normalized;

            if(Vector3.Angle(transform.forward, directionToTarget) < angle / 2)
            {
                float distanceToTarget = Vector3.Distance(transform.position, target.position);

                if (!Physics.Raycast(transform.position, directionToTarget, distanceToTarget, obstructionMask))
                {
                    _detectedPlayer = true;
                    Debug.Log("h");
                }
                _detectedPlayer = false;
            }
            _detectedPlayer= false;
        }
        else if (_detectedPlayer)
        _detectedPlayer = false;
    }
}
