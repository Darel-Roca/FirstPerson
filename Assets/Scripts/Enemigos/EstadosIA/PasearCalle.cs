using UnityEngine;
using UnityEngine.AI;

public class PasearCalle : IEstado
{
    private Vector3 _destino = Vector3.zero;
    public void OnStart()
    {
        NuevoDestino();
    }

    public void OnUpdate(NavMeshAgent enemigo)
    {
        if (enemigo.remainingDistance < 1)
        {
            NuevoDestino();
        }
        enemigo.destination = _destino;
    }
    private void NuevoDestino()
    {
        // Pone las coordenadas del centro de un edificio
        _destino = new Vector3(Random.Range(0, GameManager.Instance.tamanoMapa) - (GameManager.Instance.tamanoMapa / 2), 0, Random.Range(0, GameManager.Instance.tamanoMapa) - (GameManager.Instance.tamanoMapa / 2));
        // Lo cambia a unidades del juego
        _destino *= 40;
        // Elige una de las esquinas del edificio
        _destino += new Vector3((Random.Range(0,1)*30)-15, 0, (Random.Range(0, 1) * 30) - 15);
    }
}
