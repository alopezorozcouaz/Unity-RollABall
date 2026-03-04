using UnityEngine;

public class Rotator : MonoBehaviour
{


    // Update is called once per frame
    void Update()
    {
        // realiza una rotación continua del objeto en los tres ejes
        // (X, Y, Z) a una velocidad de 15, 30 y 45 grados por segundo respectivamente.
        transform.Rotate(new Vector3(15, 30, 45) * Time.deltaTime);
    }
}
