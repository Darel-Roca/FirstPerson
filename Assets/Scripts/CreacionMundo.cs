using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshSurface))]
public class CreacionMundo : MonoBehaviour
{
    [SerializeField] private GameObject[] _locales;
    [SerializeField] private GameObject[] _bases;
    [SerializeField] private GameObject[] _pisos;
    [SerializeField] private GameObject[] _espacios;
    private int _maxAltura = 5;

    private void OnEnable()
    {
        int manzana = 40;
        int tamano = GameManager.Instance.tamanoMapa;
        for (int i = 0; i < tamano; i++)
        {
            for (int j = 0; j < tamano; j++)
            {
                Quaternion rotacion = Quaternion.Euler(0, Random.Range(0, 3)*90, 0);
                int altura = Random.Range(0, _maxAltura);
                switch (altura)
                {
                    case 0:
                        GameObject goEspacio = Instantiate(_espacios[Random.Range(0, _espacios.Length - 1)], new Vector3((i - tamano / 2) * manzana, 0, (j - tamano / 2) * manzana), rotacion);
                        goEspacio.transform.SetParent(transform);
                        break;
                    case 1:
                        GameObject goLocal = Instantiate(_locales[Random.Range(0, _espacios.Length - 1)], new Vector3((i - tamano / 2) * manzana, 0, (j - tamano / 2) * manzana), rotacion);
                        goLocal.transform.SetParent(transform);
                        break;
                    default:
                        GameObject goBase = Instantiate(_bases[Random.Range(0, _bases.Length - 1)], new Vector3((i - tamano / 2) * manzana, 0, (j - tamano / 2) * manzana), rotacion);
                        goBase.transform.SetParent(transform);
                        for (int k = 1; k < altura; k++)
                        {
                            GameObject goPiso = Instantiate(_pisos[Random.Range(0, _pisos.Length - 1)], new Vector3((i - tamano / 2) * manzana, k * 10, (j - tamano / 2) * manzana), rotacion);
                            goPiso.transform.SetParent(transform);
                        }
                        break;
                }
            }
        }
        GetComponent<NavMeshSurface>().BuildNavMesh();
        foreach (var enemigo in GameObject.FindGameObjectsWithTag("Enemigo"))
        {
            enemigo.AddComponent<NavMeshAgent>();
        }
    }
}
