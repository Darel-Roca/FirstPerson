using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BolaTenis : MonoBehaviour, IObjeto
{
    private Rigidbody _rb;

    private void OnEnable()
    {
        _rb = GetComponent<Rigidbody>();
    }

    public void Lanzar()
    {
    }

    public void Recoger()
    {
    }

    public void Usar()
    {
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (_rb.linearVelocity.magnitude > 2.5f)
        {
            if (collision.transform.TryGetComponent<Enemigo>(out Enemigo enemigo))
            {
                enemigo.RecibirDano(1);
            }
        }
    }
}
