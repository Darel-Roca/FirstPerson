using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class BarraInterfaz : MonoBehaviour
{
    private RectTransform _rt;
    private float _anchoMaximo;
    public float _valorMaximo = 1;
    private float _valor;

    void Start()
    {
        _rt = GetComponent<RectTransform>();
        _anchoMaximo = _rt.localScale.x;
        _valor = _valorMaximo;
    }

    public void NuevoValor(float valor)
    {
        _valor = Mathf.Clamp(valor, 0, _valorMaximo);
        NuevoAncho();
    }

    public void SumarValor(float valor)
    {
        _valor += valor;
        if (_valor > _valorMaximo) _valor = _valorMaximo;
        NuevoAncho();
    }

    public bool RestarValor(float valor)
    {
        _valor -= valor;
        if (_valor <= 0) 
        {
            _valor = 0;
            NuevoAncho();
            return false;
        }
        NuevoAncho();
        return true;
    }

    private void NuevoAncho()
    {
        _rt.localScale = new Vector2(_anchoMaximo * (_valor / _valorMaximo), _rt.localScale.y);
    }
}
