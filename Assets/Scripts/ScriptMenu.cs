using System.Collections.Generic;
using UnityEngine;

public class ScriptMenu : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject PrefabA;
    public GameObject PrefabB;

    [Header("Configuración de parejas")]
    public int cantidadParejas = 6;
    public float minVelocidad = 1f;
    public float maxVelocidad = 4f;
    public float minEscala = 0.5f;
    public float maxEscala = 1.5f;

    [Header("Separación entre A y B")]
    public float separacionMin = 0.3f;
    public float separacionMax = 1.2f;

    [Header("Límites de aparición vertical")]
    public float alturaMin = -1f;
    public float alturaMax = 2f;
    public float espacioVerticalMinimo = 0.5f;

    [Header("Límites horizontales")]
    public float limiteIzquierda = -12f;
    public float limiteDerecha = 12f;

    [Header("Desfase")]
    public float maxDelayInicio = 2f; 

    private class Pareja
    {
        public GameObject A;
        public GameObject B;
        public float velocidad;
        public int direccion;
        public float delay;
        public float escala;
    }

    private List<Pareja> parejas = new List<Pareja>();

    void Start()
    {
        List<float> alturasAsignadas = new List<float>();

        for (int i = 0; i < cantidadParejas; i++)
        {

            float escala = Random.Range(minEscala, maxEscala);
            int direccion = Random.value > 0.5f ? 1 : -1;

 
            float altura = ObtenerAltura(alturasAsignadas);
            alturasAsignadas.Add(altura);

            GameObject a = Instantiate(PrefabA, transform);
            GameObject b = Instantiate(PrefabB, transform);

            a.transform.localScale = Vector3.one * escala;
            b.transform.localScale = Vector3.one * escala;

            var srA = a.GetComponent<SpriteRenderer>();
            var srB = b.GetComponent<SpriteRenderer>();
            if (direccion == -1)
            {
                if (srA) srA.flipX = true;
                if (srB) srB.flipX = true;
            }

            int sortingOrder = Mathf.RoundToInt(escala * 100);
            if (srA) srA.sortingOrder = sortingOrder;
            if (srB) srB.sortingOrder = sortingOrder;

            float xInicial = direccion == 1 ? limiteIzquierda : limiteDerecha;

            float separacion = Random.Range(separacionMin, separacionMax);
            Vector3 posA = new Vector3(xInicial, altura, 0);
            Vector3 posB = new Vector3(xInicial - separacion * direccion, altura, 0);

            a.transform.position = posA;
            b.transform.position = posB;

            Pareja p = new Pareja
            {
                A = a,
                B = b,
                velocidad = Random.Range(minVelocidad, maxVelocidad),
                direccion = direccion,
                delay = Random.Range(0f, maxDelayInicio),
                escala = escala
            };

            parejas.Add(p);
        }
    }

    void Update()
    {
        foreach (var p in parejas)
        {

            if (p.delay > 0f)
            {
                p.delay -= Time.deltaTime;
                continue;
            }

            Vector3 movimiento = Vector3.right * p.velocidad * p.direccion * Time.deltaTime;
            p.A.transform.position += movimiento;
            p.B.transform.position += movimiento;

      
            if (p.direccion == 1)
            {
                if (p.A.transform.position.x > limiteDerecha + 2f)
                {
                    float altura = Random.Range(alturaMin, alturaMax);
                    p.A.transform.position = new Vector3(limiteIzquierda - 2f, altura, 0);
                    p.B.transform.position = new Vector3(limiteIzquierda - 2f - Random.Range(separacionMin, separacionMax), altura, 0);
                    p.delay = Random.Range(0f, maxDelayInicio);
                }
            }
            else 
            {
                if (p.A.transform.position.x < limiteIzquierda - 2f)
                {
                    float altura = Random.Range(alturaMin, alturaMax);
                    p.A.transform.position = new Vector3(limiteDerecha + 2f, altura, 0);
                    p.B.transform.position = new Vector3(limiteDerecha + 2f + Random.Range(separacionMin, separacionMax), altura, 0);
                    p.delay = Random.Range(0f, maxDelayInicio);
                }
            }
        }
    }

    private float ObtenerAltura(List<float> usadas)
    {
        const int maxIntentos = 10;
        for (int i = 0; i < maxIntentos; i++)
        {
            float candidato = Random.Range(alturaMin, alturaMax);
            bool ok = true;
            foreach (float a in usadas)
            {
                if (Mathf.Abs(a - candidato) < espacioVerticalMinimo)
                {
                    ok = false;
                    break;
                }
            }
            if (ok) return candidato;
        }
        return Random.Range(alturaMin, alturaMax);
    }
}