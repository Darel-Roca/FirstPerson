using Unity.VisualScripting;
using UnityEngine;

public class Minimapa : MonoBehaviour
{
    [SerializeField] private float _velocidad = 4;
    void Update()
    {
        Vector3 pPos = GameManager.Instance.jugador.transform.position;
        if (Mathf.Abs((pPos.x-20) % 40) > 10 && Mathf.Abs((pPos.x - 20) % 40) < 30 && Mathf.Abs((pPos.z - 20) % 40) > 10 && Mathf.Abs((pPos.z - 20) % 40) < 30)
        {
            if (transform.eulerAngles.x < 90)
            {
                transform.eulerAngles = new Vector3(Mathf.LerpAngle(transform.eulerAngles.x, 90, Time.deltaTime*_velocidad),0,0);
                if (transform.eulerAngles.x > 89)
                    transform.eulerAngles = Vector3.right * 90;
            }
            transform.position = new Vector3(Mathf.Lerp(transform.position.x, Mathf.Round(pPos.x/40)*40, Time.deltaTime * _velocidad), Mathf.Lerp(transform.position.y, 20, Time.deltaTime*_velocidad), Mathf.Lerp(transform.position.z, Mathf.Round(pPos.z / 40)*40, Time.deltaTime * _velocidad));
        } else
        {
            if (transform.eulerAngles.x > 0)
            {
                transform.eulerAngles = new Vector3(Mathf.LerpAngle(transform.eulerAngles.x, 0, Time.deltaTime*_velocidad), 0, 0);
                if (transform.eulerAngles.x < 1 || transform.eulerAngles.x > 180)
                    transform.eulerAngles = Vector3.zero;
            }
            transform.position = new Vector3(Mathf.Lerp(transform.position.x, pPos.x, Time.deltaTime*_velocidad), Mathf.Lerp(transform.position.y, 0, Time.deltaTime * _velocidad), Mathf.Lerp(transform.position.z, pPos.z, Time.deltaTime * _velocidad));
        }
    }
}
