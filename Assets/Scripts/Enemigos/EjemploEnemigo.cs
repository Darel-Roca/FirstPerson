using UnityEngine;
using UnityEngine.AI;

public class EjemploEnemigo : Enemigo
{
    void Update()
    {
        if (_agente != null)
        {
            Estado.OnUpdate(this);
            OnUpdate();
        } else if (TryGetComponent<NavMeshAgent>(out NavMeshAgent agente))
        {
            _agente = agente;
        }
    }
}
