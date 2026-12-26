using UnityEngine;

[CreateAssetMenu(fileName = "ArmaSO", menuName = "Scriptable Objects/Tipo de arma")]
public class ArmaSO : ScriptableObject
{
    public float dano = 1;
    public float rango = Mathf.Infinity;
    public int municion = 15;
    public int cargadores = 3;
    public float recarga = 2;
    public bool semiautomatica = false;
    public float cadencia = 0.1f;
    public int rafaga = 5;
}
