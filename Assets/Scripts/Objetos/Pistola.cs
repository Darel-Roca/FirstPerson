using UnityEngine;

public class Pistola : MonoBehaviour, IObjeto
{
    private Camera _camara;
    [SerializeField] private LayerMask _sueloYEnemigos;
    [SerializeField] private float _danoArma = 1;

    private void Start()
    {
        _camara = Camera.main;
    }

    public void Recoger()
    {
    }

    public void Usar()
    {
        if (Physics.Raycast(_camara.transform.position, _camara.transform.forward, out RaycastHit hit, Mathf.Infinity, _sueloYEnemigos))
        {
            if (hit.transform.TryGetComponent<Enemigo>(out Enemigo enemigo))
            {
                enemigo.RecibirDano(_danoArma);
            }
        }
    }

    public void Lanzar()
    {
    }
}
