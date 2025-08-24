using UnityEngine;
using TMPro;

public class TextMenu : MonoBehaviour
{
    public float amplitud = 10f;        
    public float frecuencia = 2f;        
    public float separacion = 0.5f;   
    public float velocidadDesplazamiento = 1f; 

    private TMP_Text texto;
    private Mesh mesh;
    private Vector3[] vertices;
    private TMP_TextInfo textInfo;
    private float tiempo;

    void Awake()
    {
        texto = GetComponent<TMP_Text>();
        texto.ForceMeshUpdate();
        textInfo = texto.textInfo;
    }

    void Update()
    {
        texto.ForceMeshUpdate();
        textInfo = texto.textInfo;
        mesh = texto.mesh;
        vertices = mesh.vertices;

        tiempo += Time.deltaTime * velocidadDesplazamiento;

        int characterCount = textInfo.characterCount;
        if (characterCount == 0) return;

        for (int i = 0; i < characterCount; i++)
        {
            TMP_CharacterInfo charInfo = textInfo.characterInfo[i];
            if (!charInfo.isVisible) continue;

            int vertexIndex = charInfo.vertexIndex;
            float offsetY = Mathf.Sin(tiempo * frecuencia + i * separacion) * amplitud;

            for (int j = 0; j < 4; j++)
            {
                vertices[vertexIndex + j].y += offsetY;
            }
        }

        mesh.vertices = vertices;
        texto.canvasRenderer.SetMesh(mesh);
    }
}
