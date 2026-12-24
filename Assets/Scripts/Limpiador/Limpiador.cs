using UnityEngine;
using BehaviourAPI.Core;

public class Limpiador : MonoBehaviour
{
    [SerializeField] private Transform[] puntosRonda;
    [SerializeField] private Transform contenedor;

    [SerializeField] private float velocidad = 2f;
    [SerializeField] private bool spriteMiraDerechaPorDefecto = true;
    [SerializeField] private float distanciaLlegada = 0.15f;

    [SerializeField] private float duracionAccion = 1f;

    [SerializeField] private int bolsaCasiLlena = 4;
    [SerializeField] private int capacidadBolsa = 5;

    private SpriteRenderer spriteRenderer;
    private PercepcionLimpiador percepcion;
    private Mesa mesaObjetivo;
    private Transform puntoObjetivo;
    private Vector2 direccion = Vector2.right;
    private float temporizador;
    private bool ocupado;
    private int basura;

    private void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        percepcion = GetComponent<PercepcionLimpiador>();
    }

    private void Update()
    {
        if (mesaObjetivo == null)
            mesaObjetivo = percepcion.BuscarMesaSucia(direccion);

        if (ocupado)
        {
            temporizador -= Time.deltaTime;
            if (temporizador <= 0f) ocupado = false;
            return;
        }

        if (puntoObjetivo != null)
            Avanzar();
    }

    //Percepciones
    public bool HayMesaSucia() => mesaObjetivo != null;
    public bool HayBolsaCasiLlena() => basura >= bolsaCasiLlena;
    public bool HayHuecoEnBolsa() => basura < capacidadBolsa;
    public bool AccionTerminada() => !ocupado;

    public bool EnDestino()
    {
        if (puntoObjetivo == null) return true;
        return Vector2.Distance(transform.position, puntoObjetivo.position) <= distanciaLlegada;
    }

    //acciones
    public void IrAwayPoint()
    {
        if (puntosRonda.Length == 0) return;
        puntoObjetivo = puntosRonda[Random.Range(0, puntosRonda.Length)];
    }

    public void IrAMesa()
    {
        if (mesaObjetivo != null) puntoObjetivo = mesaObjetivo.transform;
    }

    public void IrAContenedor()
    {
        puntoObjetivo = contenedor;
    }

    public void Limpiar()
    {
        if (mesaObjetivo == null) return;

        mesaObjetivo.Limpiar();
        mesaObjetivo = null;
        basura++;
        IniciarAccion(duracionAccion);
    }

    public void TirarBasura()
    {
        IniciarAccion(duracionAccion);
    }

    public void CogerBolsaNueva()
    {
        basura = 0;
        IniciarAccion(duracionAccion);
    }

    //estados arbol
    public Status EstadoLlegada() => EnDestino() ? Status.Success : Status.Running;
    public Status EstadoAccion() => AccionTerminada() ? Status.Success : Status.Running;
    public Status ComprobarMesaSucia() => HayMesaSucia() ? Status.Success : Status.Failure;
    public Status ComprobarBolsaCasiLlena() => HayBolsaCasiLlena() ? Status.Success : Status.Failure;
    public Status ComprobarHuecoEnBolsa() => HayHuecoEnBolsa() ? Status.Success : Status.Failure;

    public Status EstadoRonda()
    {
        if (!HayMesaSucia()) return EstadoLlegada();

        puntoObjetivo = null;
        return Status.Success;
    }

    private void IniciarAccion(float duracion)
    {
        ocupado = true;
        temporizador = Mathf.Max(0f, duracion);
    }

    private void Avanzar()
    {
        Vector3 destino = new Vector3(puntoObjetivo.position.x, puntoObjetivo.position.y, transform.position.z);
        Vector3 dir = destino - transform.position;

        if (dir.sqrMagnitude > 0.0001f)
        {
            direccion = dir.normalized;

            if (spriteRenderer != null && Mathf.Abs(dir.x) > 0.001f)
                spriteRenderer.flipX = spriteMiraDerechaPorDefecto ? dir.x < 0f : dir.x > 0f;

            transform.position = Vector3.MoveTowards(transform.position, destino, velocidad * Time.deltaTime);
        }
    }


}
