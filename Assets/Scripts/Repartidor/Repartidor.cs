using BehaviourAPI.UnityToolkit.Demos;
using UnityEngine;

public class Repartidor : MonoBehaviour
{
    // Referencias a objetos de la escena
    [SerializeField] private Transform puntoMostrador;
    [SerializeField] private Transform puntoRecogida;
    [SerializeField] private Transform puntoMoto;
    [SerializeField] private float duracionAccion = 1f;

    // Movimiento
    [SerializeField] private float velocidad = 2f;
    [SerializeField] private bool spriteMiraDerechaPorDefecto = true;
    [SerializeField] private float distanciaLlegada = 0.15f;

    // Estado
    private SpriteRenderer spriteRenderer;
    private RepartidorRunner runner;

    private Transform puntoObjetivo;
    private Transform motoAsignada;
    private Transform padreAntesDeSubir;

    private float temporizador;
    private bool ocupado;

    public bool Ocupado => ocupado;
    public Transform MotoAsignada => motoAsignada;

    private void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        runner = GetComponent<RepartidorRunner>();
    }
    private void Update()
    {
        if (ocupado)
        {
            temporizador -= Time.deltaTime;

            if (temporizador <= 0f)
            {
                temporizador = 0f;
                ocupado = false;
            }
            return;
        }

        if (puntoObjetivo != null)
            Avanzar();
    }
    // PERCEPCIONES
    public bool EnDestino()
    {
        if (puntoObjetivo == null) return true;

        Vector2 posActual = transform.position;
        Vector2 posDestino = puntoObjetivo.position;
        return Vector2.Distance(posActual, posDestino) <= distanciaLlegada;
    }

    public bool AccionTerminada()
    {
        return !ocupado;
    }

    // ACCIONES
    // Va al mostrador a pedir
    public void IrAMostrador()
    {
        if (ocupado) return;

        puntoObjetivo = puntoMostrador;
        Avanzar();
    }

    // Al llegar, pide la comida
    public void Pedir()
    {
        if (ocupado) return;

        runner.IniciarPreparacion();
        IniciarAccion(duracionAccion);
    }

    // Va a recoger la comida al mostrador
    public void IrARecogerComida()
    {
        if (ocupado) return;

        puntoObjetivo = puntoRecogida;
        Avanzar();
    }

    // Al llegar, recoge la comida
    public void RecogerComida()
    {
        if (ocupado) return;

        IniciarAccion(duracionAccion);
    }

    // Va a la moto asignada
    public void IrAMoto()
    {
        if (ocupado) return;
        if (motoAsignada == null) return;

        puntoObjetivo = motoAsignada;
        Avanzar();
    }

    // Al llegar, se sube a la moto
    public void SubirAMoto()
    {
        if (ocupado) return;
        if (motoAsignada == null) return;

        padreAntesDeSubir = transform.parent;
        transform.SetParent(motoAsignada);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;

        puntoObjetivo = null;
        IniciarAccion(duracionAccion);
    }

    // Se baja de la moto al volver del reparto
    public void BajarDeMoto()
    {
        transform.SetParent(padreAntesDeSubir, true);
        padreAntesDeSubir = null;
    }

    // INTERNO
    private void IniciarAccion(float duracion)
    {
        ocupado = true;
        temporizador = Mathf.Max(0f, duracion);
    }

    private void Avanzar()
    {
        if (puntoObjetivo == null) return;

        Vector3 destino = new Vector3(puntoObjetivo.position.x, puntoObjetivo.position.y, transform.position.z);
        Vector3 dir = destino - transform.position;

        if (dir.sqrMagnitude > 0.0001f)
        {
            ActualizarFlipX(dir.x);
            transform.position = Vector3.MoveTowards(transform.position, destino, velocidad * Time.deltaTime);
        }
    }

    private void ActualizarFlipX(float dirX)
    {
        if (spriteRenderer == null || Mathf.Abs(dirX) <= 0.001f) return;

        bool vaIzquierda = dirX < 0f;
        bool flip = spriteMiraDerechaPorDefecto ? vaIzquierda : !vaIzquierda;
        spriteRenderer.flipX = flip;
    }

    // MOTO
    public void AsignarMoto(Transform moto)
    {
        motoAsignada = moto;
    }

    public void LiberarMoto()
    {
        motoAsignada = null;
    }

    // REINICIO
    public void Reiniciar()
    {
        ocupado = false;
        temporizador = 0f;
        puntoObjetivo = null;
        motoAsignada = null;
        padreAntesDeSubir = null;
    }
}
