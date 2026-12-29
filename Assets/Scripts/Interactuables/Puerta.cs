using System.Threading.Tasks;
using UnityEngine;

public class Puerta : MonoBehaviour, IInteractuable
{
    private bool _abierto = false;
    [SerializeField] private Transform _eje;
    [SerializeField] private float _velocidad = 180;
    private bool _moviendose = false;
    public void Interactuar()
    {
        if (!_moviendose)
        {
            _abierto = !_abierto;
            MoverPuerta();
        }
    }
    private async Task MoverPuerta()
    {
        _moviendose = true;
        float rotacion;
        if (_abierto)
        {
            rotacion = 360;
            while (rotacion > 270)
            {
                rotacion -= Time.deltaTime * _velocidad;
                _eje.localEulerAngles = _eje.up * rotacion;
                await Task.Delay((int)(Time.deltaTime * 1000));
            }
            _eje.localEulerAngles = Vector3.up * 270;
        } else
        {
            rotacion = 270;
            while (rotacion < 360)
            {
                rotacion += Time.deltaTime * _velocidad;
                _eje.localEulerAngles = _eje.up * rotacion;
                await Task.Delay((int)(Time.deltaTime * 1000));
            }
            _eje.localEulerAngles = Vector3.zero;
        }
        _moviendose = false;
    }
}
