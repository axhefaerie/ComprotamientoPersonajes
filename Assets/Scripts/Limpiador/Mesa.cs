using System.Collections.Generic;
using UnityEngine;

public class Mesa : MonoBehaviour
{
    //Mesas de la escena
    public static readonly List<Mesa> Todas = new List<Mesa>();

    [SerializeField] private SpriteRenderer bocadilloSucia;

    [SerializeField] private bool ensuciarSola = true;
    [SerializeField] private float tiempoMinimo = 5f;
    [SerializeField] private float tiempoMaximo = 20f;

    private float temporizador;
    public bool Sucia { get; private set; }

    private void OnEnable() => Todas.Add(this);
    private void OnDisable() => Todas.Remove(this);

    private void Start()
    {
        Limpiar();
    }

    private void Update()
    {
        if (!ensuciarSola || Sucia) return;

        temporizador -= Time.deltaTime;
        if (temporizador <= 0f)
            Ensuciar();
    }

    public void Ensuciar()
    {
        Sucia = true;
        if (bocadilloSucia != null) bocadilloSucia.enabled = true;
    }

    public void Limpiar()
    {
        Sucia = false;
        temporizador = Random.Range(tiempoMinimo, tiempoMaximo);
        if (bocadilloSucia != null) bocadilloSucia.enabled = false;
    }


}