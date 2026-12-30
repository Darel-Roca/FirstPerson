using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public enum Sitio
{
    Calle, Edificio, Tienda, Parque
}

[RequireComponent(typeof(CharacterController))]
public class Jugador : MonoBehaviour
{
    private PlayerInput _controles;
    [SerializeField] private float _maxVelocidad = 10;
    private CharacterController _cc;
    private float _velocidadVertical = 0;
    [SerializeField] private Transform _camara;
    private float _anguloVertical = 0;
    [SerializeField] private LayerMask _capaSuelo;
    [SerializeField] private Transform _mano;
    [SerializeField] private LayerMask _capaCosas;
    [SerializeField] private float _rangoMano = 2.5f;
    [SerializeField] private float _danoPuno = 0.5f;
    [SerializeField] private float _fuerzaLanzamiento = 6;
    [SerializeField] private BarraInterfaz _barraVida;
    public InfoArma _infoArma;
    public BarraInterfaz _barraRecarga;
    private Sitio _sitio = Sitio.Calle;
    public Sitio Sitio => _sitio;
    private String _nombreSitio = "";
    void Awake()
    {
        Cursor.lockState = CursorLockMode.Locked;
        _controles = new PlayerInput();
        _cc = GetComponent<CharacterController>();
    }

    private void OnEnable()
    {
        _controles.Principal.Enable();
        _controles.Principal.Pillar.performed += PillarCosa;
        _controles.Principal.Lanzar.performed += LanzarCosa;
        _controles.Principal.Accion.performed += UsarCosa;
        _controles.Principal.Interactuar.performed += Interactuar;
    }

    private void OnDisable()
    {
        _controles.Principal.Disable();
        _controles.Principal.Pillar.performed -= PillarCosa;
        _controles.Principal.Lanzar.performed -= LanzarCosa;
        _controles.Principal.Accion.performed -= UsarCosa;
        _controles.Principal.Interactuar.performed -= Interactuar;
    }

    private void Start()
    {
        GameManager.Instance.jugador = this;
        _barraRecarga.NuevoValor(0);
        _barraRecarga.gameObject.SetActive(false);
        _infoArma.gameObject.SetActive(false);
    }

    void Update()
    {
        MoverCamara();
        MoverJugador();
        MantenerObjeto();
    }

    void MoverCamara()
    {
        Vector2 rotacion = _controles.Principal.Camara.ReadValue<Vector2>() * GameManager.Instance.sensibilidad;
        transform.Rotate(0, rotacion.x, 0);
        _anguloVertical = Mathf.Clamp(_anguloVertical - rotacion.y, -80f, 80f);
        _camara.localEulerAngles = new Vector3(_anguloVertical, 0f, 0f);
    }

    void MoverJugador()
    {
        Vector2 movimiento = _controles.Principal.Movimiento.ReadValue<Vector2>() * _maxVelocidad;
        if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, 1.1f, _capaSuelo) || _cc.isGrounded)
        {
            _velocidadVertical = Physics.gravity.y * Time.deltaTime * 10;
        } else
        {
            _velocidadVertical += Physics.gravity.y * Time.deltaTime;
        }
        _cc.Move((movimiento.x * transform.right + _velocidadVertical * transform.up + movimiento.y * transform.forward) * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<TriggerEspacio>(out TriggerEspacio trigger))
        {
            CambiarSitio(trigger._sitio, trigger._nombre);
        }
        if (other.TryGetComponent<Enemigo>(out Enemigo enemigo))
        {
            RecibirDano(enemigo.Dano);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent<TriggerEspacio>(out TriggerEspacio trigger))
        {
            CambiarSitio(Sitio.Calle, "Random");
        }
    }

    void MantenerObjeto()
    {
        if (_mano.childCount > 0)
        {
            Transform objeto = _mano.GetChild(0);
            objeto.localPosition = Vector3.zero;
            objeto.localRotation = Quaternion.identity;
            if (objeto.TryGetComponent<Rigidbody>(out Rigidbody rb))
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
        }
    }

    void PillarCosa(InputAction.CallbackContext context)
    {
        if (_mano.childCount == 0)
        {
            if (Physics.Raycast(_camara.position, _camara.forward, out RaycastHit hit, _rangoMano, _capaCosas))
            {
                if (hit.transform.TryGetComponent<IObjeto>(out IObjeto iobj))
                {
                    hit.rigidbody.transform.SetParent(_mano);
                    iobj.Recoger();
                }
            }
        } else
        {
            Transform objeto = _mano.GetChild(0);
            objeto.SetParent(transform.parent);
            if (objeto.TryGetComponent<IObjeto>(out IObjeto iobj))
            {
                iobj.Lanzar();
            }
        }
    }

    void LanzarCosa(InputAction.CallbackContext context)
    {
        if (_mano.childCount > 0)
        {
            Transform objeto = _mano.GetChild(0);
            objeto.SetParent(transform.parent);
            if (objeto.TryGetComponent<Rigidbody>(out Rigidbody rb))
            {
                if (Physics.Raycast(_camara.position, _camara.forward, out RaycastHit hit))
                {
                    rb.AddForce(((hit.point+_camara.forward*3) - _mano.position).normalized * _fuerzaLanzamiento, ForceMode.Impulse);
                    rb.AddRelativeTorque(Vector3.right * _fuerzaLanzamiento * 0.1f, ForceMode.Impulse);
                } else
                {
                    rb.AddForce(_camara.transform.forward * _fuerzaLanzamiento, ForceMode.Impulse);
                    rb.AddRelativeTorque(Vector3.right * _fuerzaLanzamiento * 0.1f, ForceMode.Impulse);
                }
            }
            if (objeto.TryGetComponent<IObjeto>(out IObjeto iobj))
            {
                iobj.Lanzar();
            }
        }
    }

    void UsarCosa(InputAction.CallbackContext context)
    {
        if (_mano.childCount > 0)
        {
            Transform objeto = _mano.GetChild(0);
            if (objeto.transform.TryGetComponent<IObjeto>(out IObjeto iobj))
            {
                iobj.Usar();
            }
        } else
        {
            if (Physics.Raycast(_camara.transform.position, _camara.transform.forward, out RaycastHit hit, _rangoMano, LayerMask.GetMask("Mapa", "Enemigo")))
            {
                if (hit.transform.TryGetComponent<Enemigo>(out Enemigo enemigo))
                {
                    enemigo.RecibirDano(_danoPuno);
                }
            }
        }
    }

    void Interactuar(InputAction.CallbackContext context)
    {
        if (Physics.Raycast(_camara.position, _camara.forward, out RaycastHit hit, _rangoMano, _capaCosas))
        {
            if (hit.transform.TryGetComponent<IInteractuable>(out IInteractuable iint))
            {
                iint.Interactuar(true);
            }
        }
    }

    public void RecibirDano(float dano)
    {
        if (!_barraVida.RestarValor(dano))
        {
            GameManager.Instance.JugadorHaMuerto();
        }
    }

    public void CurarVida(float curacion)
    {
        _barraVida.SumarValor(curacion);
    }

    public void CambiarSitio(Sitio sitio, String nombre)
    {
        _sitio = sitio;
        _nombreSitio = nombre;
    }
}
