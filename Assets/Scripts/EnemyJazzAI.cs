using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemyJazzAI : MonoBehaviour
{
    [Header("Referencias")]
    public CombatManager combatManager;
    public AudioClip notaBaseDo;
    public AudioClip audioLoopJazzWav; 
    public int currentScaleIndex = 0;

    [Header("Visuales del Piano Enemigo")]
    public Image[] teclasVisualesEnemigo; 
    public Color colorNormal = new Color(1f, 0.75f, 0.5f);
    public Color colorPresionado = Color.red;

    private List<JazzLick> bancoLicks = new List<JazzLick>();
    private AudioSource sourceBateriaSwing;

    public struct JazzLick
    {
        public int[] grados;
        public float[] duraciones;

        public JazzLick(int[] g, float[] d)
        {
            grados = g;
            duraciones = d;
        }
    }

    void Start()
    {
        GenerarLicksJazz70BPM();
        ConfigurarBateriaWav();
        StartCoroutine(RutinaCombateJazzControlado());
    }

    void GenerarLicksJazz70BPM()
    {
        int[] patronBebop = { 0, 2, 4, 5, 7, 4, 2, 0 };
        float beat = 0.857f; 
        float[] duracionesOpcion = { beat * 0.5f, beat, beat * 1.5f };

        for (int i = 0; i < 40; i++)
        {
            int len = Random.Range(3, 5); 
            int[] g = new int[len];
            float[] d = new float[len];

            for (int j = 0; j < len; j++)
            {
                // Aseguramos estrictamente que el grado esté entre 0 y 6 (las 7 notas de la escala)
                g[j] = Mathf.Abs(patronBebop[(i + j) % patronBebop.Length]) % 7;
                d[j] = duracionesOpcion[Random.Range(0, duracionesOpcion.Length)];
            }
            bancoLicks.Add(new JazzLick(g, d));
        }
    }

    void ConfigurarBateriaWav()
    {
        if (audioLoopJazzWav != null)
        {
            sourceBateriaSwing = gameObject.AddComponent<AudioSource>();
            sourceBateriaSwing.clip = audioLoopJazzWav;
            sourceBateriaSwing.loop = true;
            sourceBateriaSwing.volume = 0.5f;
            sourceBateriaSwing.Play();
        }
    }

    IEnumerator RutinaCombateJazzControlado()
    {
        yield return new WaitForSeconds(2.0f);

        while (true)
        {
            while (combatManager != null && combatManager.enModoJamming)
            {
                yield return null; 
            }

            // Aseguramos que la escala de la IA esté siempre entre 0 y 11
            currentScaleIndex = Random.Range(0, 12);
            if (combatManager != null && combatManager.uiManager != null)
            {
                combatManager.uiManager.ActualizarTextosPiano(ScaleDatabase.scales[currentScaleIndex].scaleName, ScaleDatabase.scales[currentScaleIndex].noteNames, false);
            }

            JazzLick lickElegido = bancoLicks[Random.Range(0, bancoLicks.Count)];

            for (int i = 0; i < lickElegido.grados.Length; i++)
            {
                int grado = Mathf.Clamp(lickElegido.grados[i], 0, 6);
                float dur = lickElegido.duraciones[i];

                TocarNotaEnemiga(grado);
                if (combatManager != null) combatManager.RegistrarNotaEnemigaCascada(grado, 3.5f);
                
                StartCoroutine(IluminarTeclaTemporalEnemiga(grado, dur));
                yield return new WaitForSeconds(dur + 0.2f);
            }

            yield return new WaitForSeconds(3.5f);

            if (combatManager != null)
            {
                combatManager.EvaluarFinDeTurnoEnemigo();
            }

            yield return new WaitForSeconds(4.0f);
        }
    }

    private void TocarNotaEnemiga(int grado)
    {
        if (notaBaseDo == null) return;
        
        grado = Mathf.Clamp(grado, 0, 6); // Blindaje extra
        int rootOffset = ScaleDatabase.scales[currentScaleIndex].rootMidiOffset;
        int[] intervals = { 0, 2, 4, 5, 7, 9, 11 };
        float pitch = Mathf.Pow(2f, (rootOffset + intervals[grado]) / 12f);
        
        GameObject temp = new GameObject("EnemyNoteSound");
        AudioSource s = temp.AddComponent<AudioSource>();
        s.clip = notaBaseDo; 
        s.pitch = pitch; 
        s.Play();
        Destroy(temp, 1.5f);
    }

    private IEnumerator IluminarTeclaTemporalEnemiga(int grado, float duracion)
    {
        grado = Mathf.Clamp(grado, 0, 6);
        if (teclasVisualesEnemigo != null && grado < teclasVisualesEnemigo.Length && teclasVisualesEnemigo[grado] != null)
        {
            teclasVisualesEnemigo[grado].color = colorPresionado;
            yield return new WaitForSeconds(duracion * 0.8f);
            teclasVisualesEnemigo[grado].color = colorNormal;
        }
    }
}