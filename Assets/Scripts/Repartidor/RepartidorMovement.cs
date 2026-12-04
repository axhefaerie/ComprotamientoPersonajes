
using UnityEngine;
using BehaviourAPI.UnityToolkit;

[RequireComponent(typeof(Rigidbody2D))]
public class RepartidorMovement : MonoBehaviour, IMovementComponent
{
    [Header("Configuración")]
    [SerializeField] private float velocidad = 2f;
    [SerializeField] private float distanciaLlegada = 0.08f;

    private Rigidbody2D rb;
    private Vector2 destino;
    private bool moviendose;

    public float Speed
    {
        get => velocidad;
        set => velocidad = value;
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        destino = rb.position;
    }

    public void SetTarget(Vector3 targetPos)
    {
        destino = new Vector2(targetPos.x, targetPos.y);
        moviendose = true;


    }

    public bool HasArrived()
    {
        float distancia = Vector2.Distance(rb.position, destino);


        return distancia <= distanciaLlegada;
    }

    public void CancelMove()
    {
        moviendose = false;
    }

    public Vector3 GetTarget()
    {
        return new Vector3(destino.x, destino.y, transform.position.z);
    }

    public bool CanMove(Vector3 targetPos)
    {
        return true;
    }

    public void MoveInstant(Vector3 targetPos, Quaternion targetRot = default)
    {
        Vector2 posicion = new Vector2(targetPos.x, targetPos.y);

        rb.position = posicion;
        destino = posicion;
        moviendose = false;
    }

    private void FixedUpdate()
    {

        if (!moviendose)
            return;

        if (HasArrived())
        {
            moviendose = false;
           
            return;
        }

        Vector2 nuevaPosicion = Vector2.MoveTowards(
            rb.position,
            destino,
            velocidad * Time.fixedDeltaTime
        );

        rb.MovePosition(nuevaPosicion);
    }
}
