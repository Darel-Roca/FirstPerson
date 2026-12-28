using UnityEngine;

public class BarraPlano : MonoBehaviour
{
    private float _anchoMaximo;
    public float _valorMaximo;
    private float _valor;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _anchoMaximo = transform.localScale.x;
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
        transform.localScale = new Vector3(_anchoMaximo * (_valor / _valorMaximo), transform.localScale.y, transform.localScale.z);
    }
}
