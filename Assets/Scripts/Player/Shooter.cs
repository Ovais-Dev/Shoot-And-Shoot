using UnityEngine;
using UnityEngine.InputSystem;
public class Shooter : MonoBehaviour
{
    public float damage = 2f;
    public float range = 100f;
    public Transform aimPoint;
    public LayerMask hitMask;

    bool shoot = false;
    public Camera cam;
    [SerializeField]private float delayBetweenShots = 0.5f;
    [SerializeField] private ParticleSystem muzzleFlash;
    [SerializeField] private GameObject hitEffect;
    [SerializeField] private GameObject shootLightEffect;
    float lastShotTime = 0f;

    Vector2 pointerInput;
    public void OnFire(InputAction.CallbackContext context)
    {
        shoot = context.ReadValueAsButton();
       
    }
    public void OnPointer(InputAction.CallbackContext context) => pointerInput = context.ReadValue<Vector2>();
    
    private void Start()
    {
        lastShotTime = Time.time;
    }
    void Update()
    {
        if (!shoot) return;
        if (Time.time - lastShotTime > delayBetweenShots)
        {
            Shoot();
            if(muzzleFlash != null)
            {
                muzzleFlash.Play();
                shootLightEffect.SetActive(true);
            }
            lastShotTime = Time.time;
        }
    }

    void Shoot()
    {
        // Convert mouse position to world point on a plane (y = 0)
        Plane groundPlane = new Plane(Vector3.up, Vector3.zero);
        Ray mouseRay = cam.ScreenPointToRay(pointerInput);

        if (groundPlane.Raycast(mouseRay, out float enter))
        {
            Vector3 hitPoint = mouseRay.GetPoint(enter);

            // Direction from player to that point
            Vector3 dir = (hitPoint - transform.position).normalized;
            dir.y = 0f;  // force same ground level

            if (Physics.Raycast(aimPoint.position, dir, out RaycastHit hit, range, hitMask))
            {
                hit.collider.GetComponent<EnemyHealth>()?.TakeDamage(damage);
                Instantiate(hitEffect,hit.point,Quaternion.identity);
            }

            // Debug
            Debug.DrawRay(transform.position, dir * range, Color.red, 1f);
        }
    }
}
