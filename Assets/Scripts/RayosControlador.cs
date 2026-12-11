using UnityEngine;
using UnityEngine.InputSystem;

public class RayosControlador : MonoBehaviour
{
    [SerializeField] private Transform pivoteCamara;
    [SerializeField] private float alcanceInteraccion = 1f;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private float shootForce = 10f;

    PlayerInput input;

    InputAction disparar;
    InputAction interactuar;

    void Start()
    {
        input = GetComponent<PlayerInput>();
        disparar = input.actions["Shoot"];
        interactuar = input.actions["Interact"];
    }

    void Update()
    {
        if (disparar.WasPressedThisFrame())
        {
            Disparar();
        }

        if (interactuar.WasPressedThisFrame())
        {
            Interactuar();
        }
    }

    private void Disparar()
    {
        Ray rayo = new Ray(pivoteCamara.position, pivoteCamara.forward);

        Debug.DrawRay(rayo.origin, rayo.direction, Color.red, 2f);

        GameObject bullet = Instantiate(bulletPrefab, pivoteCamara.position, Quaternion.identity);

        bullet.GetComponent<Rigidbody>().AddForce(rayo.direction * shootForce, ForceMode.Impulse);
    }

    private void Interactuar()
    {
        Ray rayo = new Ray(pivoteCamara.position, pivoteCamara.forward);

        Debug.DrawRay(rayo.origin, rayo.direction, Color.red, 2f);

        RaycastHit hit;
        if (Physics.Raycast(rayo, out hit, alcanceInteraccion))
        {
            if (hit.collider.gameObject.tag == "FinishButton")
            {
                hit.collider.gameObject.GetComponentInParent<FinishButtonScript>().Interact();
            }
        }

    }
}
