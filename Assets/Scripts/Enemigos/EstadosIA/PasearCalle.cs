using UnityEngine;
using UnityEngine.AI;

public class PasearCalle : IEstado
{
    private Vector3 _destino = Vector3.zero;
    private float _espera = 5;

    public void OnUpdate(Enemigo enemigo)
    {
        _espera += Time.deltaTime;
        if (enemigo.Agente.remainingDistance == 0 && _espera > 5)
        {
            NuevoDestino();
            enemigo.Agente.destination = _destino;
            _espera = 0;
        }
        if (Physics.Raycast(enemigo.transform.position, (GameManager.Instance.jugador.transform.position-enemigo.transform.position).normalized, out RaycastHit hit, 20, LayerMask.GetMask("Jugador", "Mapa")))
        {
            if (hit.transform.GetComponentInParent<Jugador>())
            {
                enemigo.NuevoEstado(new PerseguirJugador());
            }
        }
    }
    private void NuevoDestino()
    {
        // Pone las coordenadas del centro de un edificio
        _destino = new Vector3(Random.Range(0, GameManager.Instance.tamanoMapa) - (GameManager.Instance.tamanoMapa / 2), 0, Random.Range(0, GameManager.Instance.tamanoMapa) - (GameManager.Instance.tamanoMapa / 2));
        // Lo cambia a unidades del juego
        _destino *= 40;
        // Elige una de las esquinas del edificio
        _destino += new Vector3((Random.Range(0,1)*25)-12.5f, 0, (Random.Range(0, 1) * 25) - 12.5f);
        // La mueve un poco
        _destino += new Vector3(Random.Range(-1.5f, 1.5f), 0, Random.Range(-1.5f, 1.5f));
    }
}
