
using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
public class RepartidorController : MonoBehaviour
{
    public enum EstadoRepartidor
    {
        Entrando,
        EsperandoTurno,
        PidiendoComida,
        EsperandoComida,
        RecogiendoComida,
        EsperandoMoto,
        CogiendoMoto,
        Saliendo,
        Entregando
    }

    [Header("Estado")]
    public EstadoRepartidor estadoActual;

    [Header("Puntos de movimiento")]
    public Transform puntoEntrada;
    public Transform puntoMostrador;
    public Transform puntoSalida;

    [Header("Gestor de motos")]
    public GestorMotos gestorMotos;

    [Header("Movimiento 2D")]
    public float velocidad = 3f;
    public float distanciaLlegada = 0.1f;

    [Header("Tiempos")]
    public float tiempoTurno = 2f;
    public float tiempoPedido = 2f;
    public float tiempoComida = 3f;
    public float tiempoRecogida = 1.5f;
    public float tiempoMoto = 1f;
    public float tiempoEntrega = 5f;

    private Rigidbody2D rb;
    private int idMoto = -1;
    private bool iniciado = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        rb.gravityScale = 0f;
        rb.freezeRotation = true;

        // Comprobamos las referencias necesarias.
        if (puntoEntrada == null ||
            puntoMostrador == null ||
            puntoSalida == null)
        {
            Debug.LogError("Faltan puntos de movimiento del repartidor.");
            enabled = false;
            return;
        }

        if (gestorMotos == null)
        {
            Debug.LogError("No has asignado el GestorMotos.");
            enabled = false;
            return;
        }

        // Nos suscribimos al aviso de moto disponible.
        gestorMotos.OnMotoDisponible += AvisarMotoDisponible;

        // El repartidor aparece en la entrada.
        rb.position = puntoEntrada.position;

        iniciado = true;

        // Comienza el ciclo del repartidor.
        StartCoroutine(CicloRepartidor());
    }

    // ==========================================
    // FSM NIVEL 1: COMPORTAMIENTO GENERAL
    // ==========================================

    private IEnumerator CicloRepartidor()
    {
        // 1. ENTRAR EN LA CAFETERÍA
        estadoActual = EstadoRepartidor.Entrando;

        Debug.Log("Repartidor entrando en la cafetería.");

        yield return MoverHasta(puntoMostrador);

        // 2. ESPERAR TURNO
        estadoActual = EstadoRepartidor.EsperandoTurno;

        Debug.Log("Repartidor esperando su turno.");

        yield return new WaitForSeconds(tiempoTurno);

        // 3. REALIZAR PEDIDO
        yield return RealizarPedido();

        // 4. ESPERAR PEDIDO
        estadoActual = EstadoRepartidor.EsperandoComida;

        Debug.Log("Repartidor esperando su pedido.");

        yield return new WaitForSeconds(tiempoComida);

        // 5. RECOGER PEDIDO
        yield return RecogerPedido();

        // 6. COMPROBAR DISPONIBILIDAD DE MOTOS
        ComprobarMotos();
    }

    // ==========================================
    // REALIZAR PEDIDO
    // ==========================================

    private IEnumerator RealizarPedido()
    {
        estadoActual = EstadoRepartidor.PidiendoComida;

        Debug.Log("Repartidor realizando el pedido.");

        yield return new WaitForSeconds(tiempoPedido);
    }

    // ==========================================
    // RECOGER PEDIDO
    // ==========================================

    private IEnumerator RecogerPedido()
    {
        estadoActual = EstadoRepartidor.RecogiendoComida;

        Debug.Log("Repartidor recogiendo el pedido.");

        yield return new WaitForSeconds(tiempoRecogida);
    }

    // ==========================================
    // FSM NIVEL 2: ESPERAR Y COGER UNA MOTO
    // ==========================================

    private void ComprobarMotos()
    {
        if (estadoActual == EstadoRepartidor.Entregando ||
            estadoActual == EstadoRepartidor.Saliendo ||
            estadoActual == EstadoRepartidor.CogiendoMoto)
            return;

        Debug.Log("Comprobando motos disponibles.");

        if (gestorMotos.IntentarCogerMoto(out idMoto))
        {
            // SÍ HAY MOTOS DISPONIBLES
            Debug.Log("Hay motos disponibles. Seleccionando moto.");

            StartCoroutine(CogerMoto());
        }
        else
        {
            // NO HAY MOTOS DISPONIBLES
            estadoActual = EstadoRepartidor.EsperandoMoto;

            Debug.Log("No hay motos disponibles. Esperando una moto.");
        }
    }

    // ==========================================
    // AVISO DE MOTO DISPONIBLE
    // ==========================================

    private void AvisarMotoDisponible()
    {
        if (estadoActual != EstadoRepartidor.EsperandoMoto)
            return;

        Debug.Log("Aviso recibido: hay una moto disponible.");

        // Volvemos a comprobar las motos.
        ComprobarMotos();
    }

    // ==========================================
    // COGER MOTO
    // ==========================================

    private IEnumerator CogerMoto()
    {
        estadoActual = EstadoRepartidor.CogiendoMoto;

        Debug.Log("Repartidor cogiendo moto.");

        yield return new WaitForSeconds(tiempoMoto);

        // SALIR DE LA CAFETERÍA Y REALIZAR ENTREGA
        yield return SalirYEntregar();
    }

    // ==========================================
    // SALIR Y REALIZAR ENTREGA
    // ==========================================

    private IEnumerator SalirYEntregar()
    {
        estadoActual = EstadoRepartidor.Saliendo;

        Debug.Log("Repartidor saliendo de la cafetería.");

        yield return MoverHasta(puntoSalida);

        estadoActual = EstadoRepartidor.Entregando;

        Debug.Log("Repartidor realizando la entrega.");

        yield return new WaitForSeconds(tiempoEntrega);

        // DEVOLVER MOTO
        Debug.Log("Repartidor devolviendo la moto.");

        gestorMotos.DevolverMoto(idMoto);

        idMoto = -1;

        Debug.Log("Moto disponible nuevamente.");

        // FINALIZAR REPARTIDOR
        Debug.Log("Repartidor ha terminado su trabajo.");

        Destroy(gameObject);
    }

    // ==========================================
    // MOVIMIENTO DEL REPARTIDOR
    // ==========================================

    private IEnumerator MoverHasta(Transform punto)
    {
        if (punto == null)
        {
            Debug.LogError("El punto de movimiento no está asignado.");
            yield break;
        }

        Vector2 destino = punto.position;

        while (Vector2.Distance(rb.position, destino) > distanciaLlegada)
        {
            yield return new WaitForFixedUpdate();

            Vector2 nuevaPosicion = Vector2.MoveTowards(
                rb.position,
                destino,
                velocidad * Time.fixedDeltaTime
            );

            rb.MovePosition(nuevaPosicion);
        }

        rb.MovePosition(destino);

        yield return new WaitForFixedUpdate();
    }

    private void OnDestroy()
    {
        if (iniciado && gestorMotos != null)
        {
            gestorMotos.OnMotoDisponible -= AvisarMotoDisponible;
        }
    }
}
