using UnityEngine;

public class MirarCamara : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
        transform.LookAt(GameManager.Instance.camara.transform);
    }
}
