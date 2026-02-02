using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class fly : MonoBehaviour
{
    [SerializeField] private float _velocity = 5f;
    [SerializeField] private float _rotationSpeed = 5f;

    [SerializeField] private TMP_Text startText;

    private Rigidbody2D _rb;
    

    private bool gameStarted = false;
    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();

        startText.gameObject.SetActive(true);

        Time.timeScale = 0f;
    }

    void Update()
    {
        if (!gameStarted && Input.GetMouseButtonDown(0))
        {
            gameStarted = true;
            Time.timeScale = 1f;
            startText.gameObject.SetActive(false);
        }

        if (gameStarted && Input.GetMouseButtonDown(0))
        {
            _rb.velocity = Vector2.up * _velocity;
        }
    }

    void FixedUpdate()
    {
        if (gameStarted)
        {
            float angle = _rb.velocity.y * _rotationSpeed;

            angle = Mathf.Clamp(angle, -90f, 45f);

            _rb.rotation = angle;
        }
        
    }
}
