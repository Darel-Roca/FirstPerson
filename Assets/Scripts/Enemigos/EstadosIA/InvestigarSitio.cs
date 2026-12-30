using UnityEngine;

public class InvestigarSitio : IEstado
{
    private Vector3 _sitio;
    private float _espera = 0;
    public InvestigarSitio()
    {
        _sitio = GameManager.Instance.jugador.transform.position;
    }
    public InvestigarSitio(Vector3 sitio)
    {
        _sitio = sitio;
    }
    public void OnUpdate(Enemigo enemigo)
    {
        enemigo.Agente.destination = _sitio;
        if (enemigo.Agente.remainingDistance == 0)
        {
            _espera += Time.deltaTime;
            if (_espera > 3)
            {
                enemigo.NuevoEstado(new PasearCalle());
            }
        }
        if (Physics.Raycast(enemigo.transform.position, (GameManager.Instance.jugador.transform.position - enemigo.transform.position).normalized, out RaycastHit hit, 20, LayerMask.GetMask("Jugador", "Mapa")))
        {
            if (hit.transform.GetComponentInParent<Jugador>())
            {
                enemigo.NuevoEstado(new PerseguirJugador());
            }
        }
    }
}
