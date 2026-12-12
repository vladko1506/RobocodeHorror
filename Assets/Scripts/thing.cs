using System;
using System.Collections;
using TMPro.Examples;
using UnityEngine;

public class thing : MonoBehaviour
{
    private Rigidbody _rb;
    private CapsuleCollider _collider;
    [SerializeField] private float _moveSpeed;
    private GameObject playerRef;

    void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _collider = GetComponent<CapsuleCollider>();
        playerRef = GameObject.FindGameObjectWithTag("Player");
    }

    private void Update()
    {
        
    }
}
