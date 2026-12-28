using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class InfoArma : MonoBehaviour
{
    private TMP_Text _tmp;
    void Awake()
    {
        _tmp = GetComponent<TMP_Text>();
    }

    public void cambiarInfo(int balas, int cargadores)
    {
        _tmp.text = balas.ToString()+" / "+cargadores.ToString();
    }
}
