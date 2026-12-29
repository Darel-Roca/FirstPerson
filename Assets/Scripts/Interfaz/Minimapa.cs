using Unity.VisualScripting;
using UnityEngine;

public class Minimapa : MonoBehaviour
{
    [SerializeField] private float _velocidad = 4;
    [SerializeField] private Camera _camara;
    void Update()
    {
        Vector3 pPos = GameManager.Instance.jugador.transform.position;
        if (Mathf.Abs((pPos.x-20) % 40) > 10 && Mathf.Abs((pPos.x - 20) % 40) < 30 && Mathf.Abs((pPos.z - 20) % 40) > 10 && Mathf.Abs((pPos.z - 20) % 40) < 30)
        {
            transform.position = new Vector3(Mathf.Lerp(transform.position.x, Mathf.Round(pPos.x/40)*40, Time.deltaTime * _velocidad), Mathf.Lerp(transform.position.y, 20, Time.deltaTime*_velocidad), Mathf.Lerp(transform.position.z, Mathf.Round(pPos.z / 40)*40, Time.deltaTime * _velocidad));
            if (GameManager.Instance.jugador.Sitio != Sitio.Parque)
            {
                _camara.nearClipPlane = 40;
                _camara.farClipPlane = 65;
                transform.eulerAngles = new Vector3(Mathf.LerpAngle(transform.eulerAngles.x, 90, Time.deltaTime * _velocidad), 0, 0);
            }
        } else
        {
            _camara.nearClipPlane = 0.3f;
            _camara.farClipPlane = 1000;
            transform.eulerAngles = new Vector3(Mathf.LerpAngle(transform.eulerAngles.x, 0, Time.deltaTime*_velocidad), 0, 0);
            transform.position = new Vector3(Mathf.Lerp(transform.position.x, pPos.x, Time.deltaTime*_velocidad), Mathf.Lerp(transform.position.y, 0, Time.deltaTime * _velocidad), Mathf.Lerp(transform.position.z, pPos.z, Time.deltaTime * _velocidad));
        }
    }
}
