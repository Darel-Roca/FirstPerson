using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Arma : MonoBehaviour, IObjeto
{
    private Rigidbody _rb;
    private Camera _camara;
    [SerializeField] private LayerMask _sueloYEnemigos;
    [SerializeField] private ArmaSO _armaSO;
    private int _municion;
    private int _cargadores;
    private bool _recargando = false;
    private bool _disparando = false;

    private void OnEnable()
    {
        _municion = _armaSO.municion;
        _cargadores = _armaSO.cargadores;
        _rb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        _camara = Camera.main;
    }

    public void Recoger()
    {
    }

    public void Usar()
    {
        if (_armaSO.semiautomatica)
        {
            if (!_disparando)
                Rafaga();
        } else
        {
            if (_municion > 0)
            {
                Disparo();
            } else
            {
                if (_cargadores > 0)
                {
                    if (!_recargando)
                        Recargar();
                }
            }
        }
    }

    public async Task Rafaga()
    {
        _disparando = true;
        for (int i = 1; i <= _armaSO.rafaga; i++)
        {
            Disparo();
            if (i < _armaSO.rafaga)
                await Task.Delay((int)(_armaSO.cadencia*1000));
        }
        _disparando = false;
    }

    public void Disparo()
    {
        _municion--;
        if (Physics.Raycast(_camara.transform.position, _camara.transform.forward, out RaycastHit hit, _armaSO.rango, _sueloYEnemigos))
        {
            if (hit.transform.TryGetComponent<Enemigo>(out Enemigo enemigo))
            {
                enemigo.RecibirDano(_armaSO.dano);
            }
        }
    }

    public async Task Recargar()
    {
        _recargando = true;
        await Task.Delay((int)(_armaSO.recarga*1000));
        _cargadores--;
        _municion = _armaSO.municion;
        _recargando = false;
    }

    public void Lanzar()
    {
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (_rb.linearVelocity.magnitude > 1.5f)
        {
            if (collision.transform.TryGetComponent<Enemigo>(out Enemigo enemigo))
            {
                enemigo.RecibirDano(1);
            }
        }
    }
}
