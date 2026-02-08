using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Driver : MonoBehaviour
{
    public float steerSpeed = 110f;
    public float moveSpeed = 40f;
    public float boostDuration = 3f;
    public float boostMultiplier = 4f;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        float steerAmount = Input.GetAxis("Horizontal") * steerSpeed * Time.fixedDeltaTime;
        float moveAmount = Input.GetAxis("Vertical") * moveSpeed * Time.fixedDeltaTime;

        transform.Rotate(0, 0, -steerAmount);
        rb.velocity = transform.up * moveAmount;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Boost")
        {
            StartCoroutine(Boost());
        }
    }

    private IEnumerator Boost()
    {
        float originalSpeed = moveSpeed;
        moveSpeed *= boostMultiplier;

        yield return new WaitForSeconds(boostDuration);

        moveSpeed = originalSpeed;
    }
}