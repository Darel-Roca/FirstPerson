using UnityEngine;
using UnityEngine.AI;

public interface IEstado
{
    public void OnStart();
    public void OnUpdate(NavMeshAgent enemigo);
}
