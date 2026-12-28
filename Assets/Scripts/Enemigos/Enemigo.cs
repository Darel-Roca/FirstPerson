using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class Enemigo : MonoBehaviour
{
    private float _vida = 3;
    public float Vida => _vida;
    [SerializeField] BarraPlano _barraVida;

    private void Awake()
    {
        _barraVida._valorMaximo = _vida;
    }

    public void RecibirDano(float dano)
    {
        if (!_barraVida.RestarValor(dano))
        {
            Morir();
        }
    }

    void Morir()
    {
        Destroy(gameObject);
    }
}
