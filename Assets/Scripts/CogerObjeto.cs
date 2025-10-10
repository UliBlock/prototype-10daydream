using UnityEngine;

public class CogerObjeto : MonoBehaviour
{
    public GameObject handPoint;
    public float fuerzaLanzamiento = 500f; // Ajusta la fuerza desde el inspector

    private GameObject pickedObject = null;

    public GameObject barrilActivo = null;

    private void Start()
    {
        barrilActivo.SetActive(false);
    }

    void Update()
    {
        if (Input.GetMouseButton(0) && pickedObject != null)
        {
            Rigidbody rb = pickedObject.GetComponent<Rigidbody>();

            rb.useGravity = true;
            rb.isKinematic = false;
            pickedObject.transform.SetParent(null);

            barrilActivo.SetActive(false);

            // Lanza el objeto hacia adelante desde la mano
            rb.AddForce(handPoint.transform.forward * fuerzaLanzamiento);

            // Activar el modo explosivo
            ExplosionAlColisionar explosion = pickedObject.GetComponent<ExplosionAlColisionar>();
            if (explosion != null)
            {
                explosion.ActivarLanzamiento();
            }

            pickedObject = null;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.CompareTag("Objeto"))
        {
            if (Input.GetKey("e") && pickedObject == null)
            {
                Rigidbody rb = other.GetComponent<Rigidbody>();
                rb.useGravity = false;
                rb.isKinematic = true;

                barrilActivo.SetActive(true);

                other.transform.position = handPoint.transform.position;
                other.transform.SetParent(handPoint.transform);

                pickedObject = other.gameObject;
            }
        }
    }
}
