using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using System.Linq.Expressions;

public class PlayerGravity : MonoBehaviour
{
    public float gravityValue = 9.81f;

    public Vector2 Down {get; private set; } = Vector2.down;

    private Rigidbody2D body;
    
    private PlayerHealth health;

    private void Awake()

    {
        body = GetComponent<Rigidbody2D>();
        health = GetComponent<PlayerHealth>();
        body.gravityScale = 0f;
    
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        if (health !=null) health.Death += ResetGravity;

    }


    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        if (health !=null) health.Death -= ResetGravity;
    }

    private void OnSceneLoaded (Scene scene, LoadSceneMode mode)
    {
        ResetGravity();
    }

    private void FixedUpdate()
    {
        body.AddForce(Down * gravityValue * body.mass);
    }

    private void OnGravity(InputValue value)
    {
        Vector2 input = value.Get<Vector2>();
        if (input == Vector2.zero) return;

        if (Mathf.Abs(input.x) > Mathf.Abs(input.y))
        {
            SetGravity(new Vector2(Mathf.Sign(input.x), 0f));
        }
        else
        {
            SetGravity(new Vector2(0f,Mathf.Sign(input.y)));
        }
    }

    private void SetGravity(Vector2 newDown)
    {
        Down = newDown;
        body.rotation = Mathf.Atan2(newDown.x, -newDown.y) * Mathf.Rad2Deg;
    }

    public void ResetGravity()
    {
        SetGravity(Vector2.down);
    }
    








}
