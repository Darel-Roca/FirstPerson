using UnityEngine;
using UnityEngine.AI;

public class EjemploEnemigo : Enemigo
{
    [SerializeField] private IEstado _estado = new PasearCalle();
    private NavMeshAgent _agente = null;
    void Update()
    {
        if (_agente != null)
        {
            _estado.OnUpdate(_agente);
        } else if (TryGetComponent<NavMeshAgent>(out NavMeshAgent agente))
        {
            _agente = agente;
        }
    }
}
