using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public Jugador jugador;
    public Vector2 sensibilidad = new Vector2(0.5f, 0.25f);
    public int tamanoMapa = 25;
    public Action jugadorMuerto;
    public Camera camara;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        camara = Camera.main;
    }

    public void JugadorHaMuerto()
    {
        jugadorMuerto?.Invoke();
    }
}
