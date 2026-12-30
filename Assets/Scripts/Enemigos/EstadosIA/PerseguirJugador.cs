using UnityEngine;
using UnityEngine.AI;

public class PerseguirJugador : IEstado
{
    private float _espera = 0;
    private Vector3 _sitio;
    public PerseguirJugador()
    {
        _sitio = GameManager.Instance.jugador.transform.position;
    }
    public PerseguirJugador(Vector3 sitio)
    {
        _sitio = sitio;
    }
    public void OnUpdate(Enemigo enemigo)
    {
        if (Physics.Raycast(enemigo.transform.position, (GameManager.Instance.jugador.transform.position - enemigo.transform.position).normalized, out RaycastHit hit, 20, LayerMask.GetMask("Jugador", "Mapa")))
        {
            if (hit.transform.GetComponentInParent<Jugador>())
            {
                _sitio = GameManager.Instance.jugador.transform.position;
            } else
            {
                _espera += Time.deltaTime;
                if (_espera > 3)
                {
                    enemigo.NuevoEstado(new PasearCalle());
                }
            }
        } else
        {
            _espera += Time.deltaTime;
            if (_espera > 3)
            {
                enemigo.NuevoEstado(new PasearCalle());
            }
        }
        enemigo.Agente.destination = _sitio;
    }
}
