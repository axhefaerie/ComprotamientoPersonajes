
using UnityEngine;
using System;

public class GestorMotos : MonoBehaviour
{
    [Header("Motos del aparcamiento")]
    public GameObject[] motos;

    private bool[] motosOcupadas;

    public event Action OnMotoDisponible;

    private void Awake()
    {
        if (motos == null)
            motos = new GameObject[0];

        motosOcupadas = new bool[motos.Length];
    }

    public int MotosDisponibles
    {
        get
        {
            int cantidad = 0;

            for (int i = 0; i < motosOcupadas.Length; i++)
            {
                if (!motosOcupadas[i])
                    cantidad++;
            }

            return cantidad;
        }
    }

    public bool IntentarCogerMoto(out int idMoto)
    {
        for (int i = 0; i < motosOcupadas.Length; i++)
        {
            if (!motosOcupadas[i])
            {
                motosOcupadas[i] = true;
                idMoto = i;

                // Ocultamos la moto del aparcamiento mientras se utiliza.
                if (motos[i] != null)
                    motos[i].SetActive(false);

                return true;
            }
        }

        idMoto = -1;
        return false;
    }

    public void DevolverMoto(int idMoto)
    {
        if (idMoto < 0 || idMoto >= motosOcupadas.Length)
            return;

        if (!motosOcupadas[idMoto])
            return;

        motosOcupadas[idMoto] = false;

        if (motos[idMoto] != null)
            motos[idMoto].SetActive(true);

        // Avisamos a los repartidores que esperan una moto.
        OnMotoDisponible?.Invoke();
    }
}
