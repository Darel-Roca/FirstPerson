using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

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
    [SerializeField] private LayerMask _capaObjeto;
    [SerializeField] private float RangoMano = 2;
    void Awake()
    {
        Cursor.lockState = CursorLockMode.Locked;
        _controles = new PlayerInput();
        _cc = GetComponent<CharacterController>();
    }

    private void OnEnable()
    {
        _controles.Principal.Enable();
        _controles.Principal.AccionSecundaria.performed += PillarCosa;
    }

    private void OnDisable()
    {
        _controles.Principal.Disable();
        _controles.Principal.AccionSecundaria.performed -= PillarCosa;
    }

    private void Start()
    {
        GameManager.Instance.jugador = this;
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
        if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, 1.1f, _capaSuelo))
        {
            _velocidadVertical = Physics.gravity.y * Time.deltaTime * 10;
        } else
        {
            _velocidadVertical += Physics.gravity.y * Time.deltaTime;
        }
        _cc.Move((movimiento.x * transform.right + _velocidadVertical * transform.up + movimiento.y * transform.forward) * Time.deltaTime);
    }

    void MantenerObjeto()
    {
        for (int i = 0; i < _mano.childCount; i++)
        {
            Transform hijo = _mano.GetChild(i);
            hijo.localPosition = Vector3.zero;
            hijo.localRotation = Quaternion.identity;
            if (hijo.TryGetComponent<Rigidbody>(out Rigidbody rb))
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
            if (Physics.Raycast(_camara.position, _camara.forward, out RaycastHit hit, Mathf.Infinity, _capaObjeto))
            {
                hit.rigidbody.transform.SetParent(_mano);
            }
        } else
        {
            _mano.GetChild(0).SetParent(transform.parent);
        }
    }
}
