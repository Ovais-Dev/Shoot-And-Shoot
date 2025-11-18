using Unity.XR.GoogleVr;
using UnityEditor;
using UnityEngine;

public class PlayerDynamics : MonoBehaviour
{

    [Header("Dynamics Settings")]
    [SerializeField]float dashVelocity = 50f;
    [SerializeField]float dashDuration = 0.2f;
    [SerializeField] float dashCooldown = 2f;

    public bool dashing = false;
    float dashStartTime;
    float lastDashTime;
    Vector3 direction;
    private Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        lastDashTime = Time.time;
        dashStartTime = dashDuration;
    }

    // Update is called once per frame
    void Update()
    {
        if(dashing)
        {
            if (dashDuration <= 0)
            {
                DisableDash();
            }
            dashStartTime -= Time.deltaTime;
            rb.linearVelocity = direction.normalized * dashVelocity;
        }
    }
    public void Dash(Vector3 direction)
    {
        this.direction = direction;
        if(Time.time-lastDashTime>=dashCooldown)
        {
            lastDashTime = Time.time;
            dashing = true;
            dashStartTime = dashDuration;
            //Invoke("EndDash", dashDuration);
        }
    }
    void DisableDash()
    {
        dashing = false;
    }
}
