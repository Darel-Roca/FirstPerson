using System;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.VFX;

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
    [SerializeField] private VisualEffect _efecto;
    [SerializeField] private GameObject _prefabCargador;
    [SerializeField] private Transform _cargador;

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
        GameManager.Instance.jugador._infoArma.gameObject.SetActive(true);
        GameManager.Instance.jugador._infoArma.cambiarInfo(_municion, _cargadores);
        GameManager.Instance.jugador._barraRecarga.gameObject.SetActive(true);
        GameManager.Instance.jugador._barraRecarga._valorMaximo = _armaSO.recarga;
    }

    public void Usar()
    {
        if (!_disparando && !_recargando)
            if (_municion > 0)
                if (_armaSO.semiautomatica)
                    Rafaga();
                else
                    Disparo();
            else
                if (_cargadores > 0)
                    Recargar();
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
        _efecto?.Play();
        GameManager.Instance.jugador._infoArma.cambiarInfo(_municion, _cargadores);
    }

    public async Task Recargar()
    {
        _recargando = true;
        Instantiate(_prefabCargador, _cargador.position, _cargador.rotation);
        GameManager.Instance.jugador._barraRecarga.NuevoValor(_armaSO.recarga);
        while (GameManager.Instance.jugador._barraRecarga.RestarValor(Time.deltaTime))
        {
            await Task.Delay((int)(Time.deltaTime*1000));
        }
        _cargadores--;
        _municion = _armaSO.municion;
        GameManager.Instance.jugador._infoArma.cambiarInfo(_municion, _cargadores);
        _recargando = false;
    }

    public void Lanzar()
    {
        GameManager.Instance.jugador._infoArma.gameObject.SetActive(false);
        GameManager.Instance.jugador._barraRecarga.NuevoValor(0);
        GameManager.Instance.jugador._barraRecarga.gameObject.SetActive(false);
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
