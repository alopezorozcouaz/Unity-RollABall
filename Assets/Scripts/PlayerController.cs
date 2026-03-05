using UnityEngine;
using UnityEngine.InputSystem;
using TMPro; // Importa el espacio de nombres TextMeshPro para usar componentes de texto avanzados en Unity.

// La clase PlayerController hereda de MonoBehaviour.
// Esto significa que puede adjuntarse a un GameObject en Unity
// y puede utilizar eventos del ciclo de vida como Start(), Update(), etc.
public class PlayerController : MonoBehaviour
{
    public float speed = 0;
    public TextMeshProUGUI countText; // Referencia pública a un componente de texto para mostrar el contador de objetos recogidos.
    public GameObject winTextObject; // Referencia pública a un GameObject que contiene el texto de victoria (Win Text). Se puede activar o desactivar según el progreso del juego.

    // Referencia privada al componente Rigidbody del jugador.
    // Rigidbody permite aplicar físicas como fuerzas, gravedad y colisiones.
    private Rigidbody rb;
    private int count; // Variable para contar los objetos recogidos (PickUps).
    private float movementX;
    private float movementy;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    // Start() se ejecuta una sola vez cuando el objeto se inicializa.
    // Se utiliza normalmente para configuraciones iniciales.
    void Start()
    {
        // GetComponent<Rigidbody>() busca el componente Rigidbody
        // que está adjunto al mismo GameObject donde está este script.
        // Guardamos la referencia en la variable rb para usarla después.
        rb = GetComponent<Rigidbody>();

        count = 0; // Inicializamos el contador de objetos recogidos a cero.

        SetCountText(); // Llamamos al método para actualizar el texto del contador en la interfaz de usuario.
        

        winTextObject.SetActive(false); // Aseguramos que el texto de victoria esté oculto al inicio del juego.

    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Destroy(gameObject); // Destruye el GameObject del jugador al colisionar con un enemigo.

            winTextObject.gameObject.SetActive(true); // Muestra el texto de derrota (puede ser el mismo que el de victoria o uno diferente).
            winTextObject.GetComponent<TextMeshProUGUI>().text = "You Lose!"; // Cambia el texto a "You Lose!" para indicar la derrota.
        }
    }

    // OnMove es un método especial del nuevo Input System.
    // Se ejecuta automáticamente cuando la acción "Move" es activada.
    // InputValue contiene el valor actual del input (teclado, joystick, etc.).
    void OnMove(InputValue movementValue) {
        // Get<Vector2>() obtiene el valor del input como un Vector2.
        // Vector2 tiene dos componentes:
        // x = movimiento horizontal (A/D o flechas izquierda/derecha)
        // y = movimiento vertical (W/S o flechas arriba/abajo)
        Vector2 movementVector = movementValue.Get<Vector2>();

        movementX = movementVector.x;
        movementy = movementVector.y;
    }

    /* 
     * SetCountText() es un método personalizado que actualiza el texto del contador en la interfaz de usuario.
     *  
     */
    void SetCountText() {
        // Actualiza el texto del contador para mostrar el número actual de objetos recogidos.
        countText.text = "Count: " + count.ToString();

        // Si el contador es mayor o igual a 3, muestra el texto de victoria.
        if (count >= 12) {
            // Activa el GameObject que contiene el texto de victoria, haciéndolo visible en la pantalla.
            winTextObject.gameObject.SetActive(true);
            winTextObject.GetComponent<TextMeshProUGUI>().text = "You Win!"; // Cambia el texto a "You Win!" para indicar la victoria.

            Destroy(GameObject.FindGameObjectWithTag("Enemy")); // Destruye el primer GameObject que tenga la etiqueta "Enemy", eliminando así al enemigo del juego.
        }
    }

    // FixedUpdate() se ejecuta en intervalos fijos de tiempo.
    // Es el lugar correcto para trabajar con física (AddForce, movimientos con Rigidbody, etc.)
    private void FixedUpdate()
    {
        Vector3 movement = new Vector3(movementX, 0.0f, movementy);

        rb.AddForce(movement * speed);
    }

    private void OnTriggerEnter(Collider other)
    {
        /**
         * OnTriggerEnter() se ejecuta cuando el collider del jugador entra en contacto con otro collider
         * que tiene la opción "Is Trigger" activada.
         * El parámetro "other" es el collider del objeto con el que se ha colisionado.
         * 
         */
        if (other.gameObject.CompareTag("PickUp")) {

            // Desactiva el objeto con el que se ha colisionado (en este caso, un PickUp).
            other.gameObject.SetActive(false);

            // Incrementa el contador de objetos recogidos.
            count = count + 1;

            SetCountText(); // Actualiza el texto del contador en la interfaz de usuario para reflejar el nuevo conteo.

        }
    }

}
