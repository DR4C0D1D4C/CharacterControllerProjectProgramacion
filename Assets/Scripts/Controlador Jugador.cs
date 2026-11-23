using UnityEngine;
using UnityEngine.InputSystem;

public class ControladorJugador : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Transform pivoteCamara;
    [SerializeField] private Camera camara;
    [SerializeField] private GameObject modelo;

    [Header("Movimiento")]
    [SerializeField] private float velocidad = 5f;
    [SerializeField] private float alturaSalto = 1.5f;
    [SerializeField] private float gravedad = -20f;

    private float velocidadVertical;

    private float inclinacion;

    //Componentes que vamos a manipular
    private CharacterController controlador;
    private PlayerInput input;
    private InputAction mover;
    private InputAction saltar;
    private InputAction mirar;
    private InputAction apuntar;
    private InputAction cambiarVista;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        controlador = GetComponent<CharacterController>();
        input = GetComponent<PlayerInput>();

        mover = input.actions["Move"];
        saltar = input.actions["Jump"];
        mirar = input.actions["Look"];
        apuntar = input.actions["Point"];
        cambiarVista = input.actions["Changeview"];

        //Bloqueamos el cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        GirarCamara();
        MoverPersonaje();
        ActualizarCamara();
    }

    void GirarCamara()
    {
        //1. Obtener el delta del raton
        Vector2 deltaMouse = mirar.ReadValue<Vector2>();

        //2. Rotamos el gameobject (jugador) en el eje Y
        transform.Rotate(Vector3.up * deltaMouse.x);

        //3. Obtenemos la inclinacion de la camara segun el desplazamiento del raton en Y
        inclinacion -= deltaMouse.y;

        //4. Limitamos el angulo de inclinacion
        inclinacion = Mathf.Clamp(inclinacion, -80f, 80f);

        //5. Aplicamos la rotacion al pivote (LOCAL)
        pivoteCamara.localRotation = Quaternion.Euler(inclinacion, 0f, 0f);
    }

    void MoverPersonaje()
    {
        //1. Leer el input
        Vector2 entrada = mover.ReadValue<Vector2>();

        //2. Calcular direccion de movimiento
        Vector3 direccion = transform.right * entrada.x + transform.forward * entrada.y;

        direccion = Vector3.ClampMagnitude(direccion, 1f);


        //Gestionar velocidad en Y
        if (controlador.isGrounded && saltar.WasPressedThisFrame())
        {
            velocidadVertical = Mathf.Sqrt(alturaSalto * -2f * gravedad);
        }

        velocidadVertical += gravedad * Time.deltaTime;


        //3. Calcular vector desplazamiento final para utilizar con el Move
        Vector3 desplazamiento = direccion * velocidad;

        desplazamiento.y = velocidadVertical;

        //4. Mover al personaje con el CharacterController
        controlador.Move(desplazamiento * Time.deltaTime);
    }

    void ActualizarCamara()
    {

    }
}
