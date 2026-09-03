using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class PlayerPiano : MonoBehaviour
{
    [Header("Configuración de Escala")]
    public int currentScaleIndex = 0; 
    private readonly int[] majorIntervals = { 0, 2, 4, 5, 7, 9, 11 };
    
    [Header("Audio y Referencias")]
    public AudioClip notaBaseDo;
    public BattleUIManager uiManager;
    public CombatManager combatManager;

    [Header("Visuales del Piano del Jugador")]
    [Tooltip("Arrastra aquí las 7 imágenes de las teclas del piano del jugador (Z/S/E, etc.)")]
    public Image[] teclasVisualesJugador = new Image[7];
    public Color colorNormal = new Color(1f, 0.75f, 0.5f); 
    public Color colorPresionado = new Color(0.2f, 0.4f, 0.8f); 

    private Dictionary<Key, AudioSource> notasActivas = new Dictionary<Key, AudioSource>();

    void Start()
    {
        ActualizarUI();
    }

    void Update()
    {
        ProcesarEscalas();
        ProcesarTeclado();
    }

    private void ProcesarEscalas()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        if (kb.qKey.wasPressedThisFrame) CambiarEscala(-1);
        if (kb.wKey.wasPressedThisFrame) CambiarEscala(1);
    }

    private void CambiarEscala(int dir)
    {
        currentScaleIndex += dir;
        if (currentScaleIndex >= 12) currentScaleIndex = 0;
        if (currentScaleIndex < 0) currentScaleIndex = 11;
        ActualizarUI();
    }

    private void ActualizarUI()
    {
        if (uiManager == null) return; 
        var scaleData = ScaleDatabase.scales[currentScaleIndex];
        uiManager.ActualizarTextosPiano(scaleData.scaleName, scaleData.noteNames, true);
    }

    private void ProcesarTeclado()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        // Octava Baja (-1)
        RevisarTecla(kb.zKey, 0, -1, 0); RevisarTecla(kb.xKey, 1, -1, 1); RevisarTecla(kb.cKey, 2, -1, 2);
        RevisarTecla(kb.vKey, 3, -1, 3); RevisarTecla(kb.bKey, 4, -1, 4); RevisarTecla(kb.nKey, 5, -1, 5); RevisarTecla(kb.mKey, 6, -1, 6);

        // Octava Central (0)
        RevisarTecla(kb.sKey, 0, 0, 0); RevisarTecla(kb.dKey, 1, 0, 1); RevisarTecla(kb.fKey, 2, 0, 2);
        RevisarTecla(kb.gKey, 3, 0, 3); RevisarTecla(kb.hKey, 4, 0, 4); RevisarTecla(kb.jKey, 5, 0, 5); RevisarTecla(kb.kKey, 6, 0, 6);

        // Octava Alta (+1)
        RevisarTecla(kb.eKey, 0, 1, 0); RevisarTecla(kb.rKey, 1, 1, 1); RevisarTecla(kb.tKey, 2, 1, 2);
        RevisarTecla(kb.yKey, 3, 1, 3); RevisarTecla(kb.uKey, 4, 1, 4); RevisarTecla(kb.iKey, 5, 1, 5); RevisarTecla(kb.oKey, 6, 1, 6);
    }

    private void RevisarTecla(UnityEngine.InputSystem.Controls.KeyControl tecla, int grado, int offsetOctava, int indiceVisual)
    {
        if (tecla.wasPressedThisFrame)
        {
            DispararNota(grado, offsetOctava, tecla.keyCode);
            IluminarTecla(indiceVisual, true);
            
            if (combatManager != null) 
            {
                // Dispara el proyectil azul y evalúa mitigación o jameo
                combatManager.DispararProyectilJugador(grado, currentScaleIndex);
            }
        }
        
        if (tecla.wasReleasedThisFrame)
        {
            IluminarTecla(indiceVisual, false);
            if (notasActivas.ContainsKey(tecla.keyCode))
            {
                StartCoroutine(FadeOutYDestruir(notasActivas[tecla.keyCode]));
                notasActivas.Remove(tecla.keyCode);
            }
        }
    }

    private void IluminarTecla(int indice, bool presionado)
    {
        if (teclasVisualesJugador != null && indice < teclasVisualesJugador.Length && teclasVisualesJugador[indice] != null)
        {
            teclasVisualesJugador[indice].color = presionado ? colorPresionado : colorNormal;
        }
    }

    private void DispararNota(int grado, int offsetOctava, Key key)
    {
        int rootOffset = ScaleDatabase.scales[currentScaleIndex].rootMidiOffset;
        int semitonos = rootOffset + majorIntervals[grado] + (offsetOctava * 12);
        
        GameObject tempAudio = new GameObject($"PlayerNote_{grado}");
        AudioSource source = tempAudio.AddComponent<AudioSource>();
        source.clip = notaBaseDo;
        source.pitch = Mathf.Pow(2f, semitonos / 12f);
        source.Play();

        if (notasActivas.ContainsKey(key)) Destroy(notasActivas[key].gameObject);
        notasActivas[key] = source;
    }

    private IEnumerator FadeOutYDestruir(AudioSource source)
    {
        if (source == null) yield break;
        float t = 0; float startVol = source.volume;
        while (t < 0.15f && source != null)
        {
            t += Time.deltaTime;
            source.volume = Mathf.Lerp(startVol, 0, t / 0.15f);
            yield return null;
        }
        if (source != null) Destroy(source.gameObject);
    }
}