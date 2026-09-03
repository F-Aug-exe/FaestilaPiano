using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CombatManager : MonoBehaviour
{
    public BattleUIManager uiManager;
    public EnemyJazzAI enemigo;
    
    public int saludJugador = 100;
    public int saludEnemigo = 100;
    public bool enModoJamming = false;
    
    private class ActiveProjectile
    {
        public int grado;
        public GameObject obj;
    }
    private List<ActiveProjectile> proyectilesEnemigosActivos = new List<ActiveProjectile>();

    public void RegistrarNotaEnemigaCascada(int grado, float tiempoViaje)
    {
        GameObject proj = CrearProyectilVisual(grado, true, out RectTransform rect);
        ActiveProjectile ap = new ActiveProjectile { grado = grado, obj = proj };
        proyectilesEnemigosActivos.Add(ap);

        NoteProjectile mov = proj.AddComponent<NoteProjectile>();
        float posX = (grado - 3) * 75f;
        mov.Initialize(new Vector2(posX, -250f), tiempoViaje, () => {
            if (proyectilesEnemigosActivos.Contains(ap))
            {
                proyectilesEnemigosActivos.Remove(ap);
                if (proj != null) Destroy(proj);
                AplicarDañoJugador();
            }
        });
    }

    public void DispararProyectilJugador(int grado, int escalaJugadorActual)
    {
        GameObject proj = CrearProyectilVisual(grado, false, out RectTransform rect);
        NoteProjectile mov = proj.AddComponent<NoteProjectile>();
        float posX = (grado - 3) * 75f; 
        mov.Initialize(new Vector2(posX, 250f), 0.6f, () => {});

        if (enModoJamming)
        {
            CausarDañoAlEnemigo(6);
            return;
        }

        if (enemigo != null && escalaJugadorActual == enemigo.currentScaleIndex)
        {
            ActiveProjectile match = proyectilesEnemigosActivos.Find(p => p.grado == grado);
            if (match != null)
            {
                proyectilesEnemigosActivos.Remove(match);
                if (match.obj != null) Destroy(match.obj);
                
                if (proyectilesEnemigosActivos.Count == 0)
                {
                    enModoJamming = true;
                    if (uiManager != null) uiManager.CambiarEstadoRetrato(true, "Attack");
                    CancelInvoke(nameof(TerminarJamming));
                    Invoke(nameof(TerminarJamming), 2.0f);
                }
            }
        }
    }

    // Método que reclamaba el EnemyJazzAI para cerrar el ciclo de turno
    public void EvaluarFinDeTurnoEnemigo()
    {
        proyectilesEnemigosActivos.Clear();
    }

    private GameObject CrearProyectilVisual(int grado, bool esRojoEnemigo, out RectTransform rectOut)
    {
        GameObject proyectil = new GameObject(esRojoEnemigo ? "CascadaRoja" : "CascadaAzul");
        RectTransform rect = proyectil.AddComponent<RectTransform>();
        
        Canvas canvasFind = Object.FindAnyObjectByType<Canvas>();
        if (canvasFind != null) proyectil.transform.SetParent(canvasFind.transform, false);

        rect.sizeDelta = new Vector2(55, 75);
        float posX = (grado - 3) * 75f; 
        rect.anchoredPosition = new Vector2(posX, esRojoEnemigo ? 250f : -250f);

        Image img = proyectil.AddComponent<Image>();
        img.color = esRojoEnemigo ? new Color(0.9f, 0.2f, 0.2f, 0.95f) : new Color(0.2f, 0.6f, 0.9f, 0.95f);

        rectOut = rect;
        return proyectil;
    }

    private void AplicarDañoJugador()
    {
        saludJugador -= 15;
        if (uiManager != null)
        {
            if (uiManager.hpJugador != null) uiManager.hpJugador.value = saludJugador;
            uiManager.CambiarEstadoRetrato(true, "Hurt");
            uiManager.CambiarEstadoRetrato(false, "Attack");
        }
    }

    private void CausarDañoAlEnemigo(int cant)
    {
        saludEnemigo -= cant;
        if (uiManager != null)
        {
            if (uiManager.hpEnemigo != null) uiManager.hpEnemigo.value = saludEnemigo;
            uiManager.CambiarEstadoRetrato(false, "Hurt");
        }
    }

    private void TerminarJamming() => enModoJamming = false;
}