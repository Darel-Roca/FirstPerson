using System.Net.Sockets;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

[RequireComponent(typeof(CharacterController))]
public class Jugador : MonoBehaviour
{
    private PlayerInput _controles;
    [SerializeField] private float _maxVelocidad = 10;
    private CharacterController _cc;
    private Vector3 _velocidad = Vector3.zero;
    [SerializeField] private Transform _camara;
    private float _anguloVertical = 0;
    void Awake()
    {
        Cursor.lockState = CursorLockMode.Locked;
        _controles = new PlayerInput();
        _cc = GetComponent<CharacterController>();
    }

    private void OnEnable()
    {
        _controles.Principal.Enable();
    }

    private void OnDisable()
    {
        _controles.Principal.Disable();
    }

    private void Start()
    {
        GameManager.Instance.jugador = this;
    }

    void Update()
    {
        Look();
        Move();
    }

    void Look()
    {
        Vector2 rotacion = _controles.Principal.Camara.ReadValue<Vector2>() * GameManager.Instance.sensibilidad;
        transform.Rotate(0, rotacion.x, 0);
        _anguloVertical = Mathf.Clamp(_anguloVertical - rotacion.y, -80f, 80f);
        _camara.localEulerAngles = new Vector3(_anguloVertical, 0f, 0f);
    }

    void Move()
    {
        Vector2 movimiento = _controles.Principal.Movimiento.ReadValue<Vector2>();
        _velocidad.x = movimiento.x * _maxVelocidad;
        _velocidad.z = movimiento.y * _maxVelocidad;
        _cc.Move((_velocidad.x * transform.right + _velocidad.y * transform.up + _velocidad.z * transform.forward) * Time.deltaTime);
    }
}
