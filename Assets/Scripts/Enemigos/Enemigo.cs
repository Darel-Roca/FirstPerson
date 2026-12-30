using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class Enemigo : MonoBehaviour
{
    [SerializeField] BarraPlano _barraVida;
    [SerializeField] private float _vida = 3;
    public float Vida => _vida;
    protected NavMeshAgent _agente = null;
    public NavMeshAgent Agente => _agente;
    [SerializeField] private IEstado _estado = new PasearCalle();
    public IEstado Estado => _estado;
    [SerializeField] private float _dano = 5;
    public float Dano => _dano;
    public bool _abrePuertas = false;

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
        NuevoEstado(new PerseguirJugador());
    }

    void Morir()
    {
        Destroy(gameObject);
    }

    public void NuevoEstado(IEstado estado)
    {
        _estado = estado;
    }

    public void OnUpdate()
    {
        if (_abrePuertas)
        {
            if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, 2.5f, LayerMask.GetMask("Interactuable")))
            {
                if (hit.transform.TryGetComponent<IInteractuable>(out IInteractuable iint))
                {
                    iint.Interactuar(false);
                }
            }
        }
    }
}
