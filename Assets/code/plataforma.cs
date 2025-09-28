using UnityEngine;

public class PlataformaFisica : MonoBehaviour
{
    public float velocidad = 2f;
    public float distancia = 3f;

    private Rigidbody2D rb;
    private Vector2 posicionInicial;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic; // No la afecta la gravedad
        posicionInicial = rb.position;
    }

    void FixedUpdate()
    {
        float nuevaY = posicionInicial.y + Mathf.PingPong(Time.time * velocidad, distancia);
        rb.MovePosition(new Vector2(posicionInicial.x, nuevaY));
    }
}
