using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class BattleUIManager : MonoBehaviour
{
    [Header("Retratos Jugador")]
    public Image retratoJugador;
    public Sprite p_Idle, p_Hurt, p_Attack;
    public Slider hpJugador;

    [Header("Retratos Enemigo")]
    public Image retratoEnemigo;
    public Sprite e_Idle, e_Hurt, e_Attack;
    public Slider hpEnemigo;

    [Header("Textos Piano Jugador")]
    public TextMeshProUGUI txtTonalidadJugador;
    public TextMeshProUGUI[] txtTeclasJugador; 

    [Header("Textos Piano Enemigo")]
    public TextMeshProUGUI txtTonalidadEnemigo;

    public void ActualizarTextosPiano(string nombreEscala, string[] notas, bool esJugador)
    {
        if (esJugador)
        {
            if (txtTonalidadJugador != null) txtTonalidadJugador.text = $"Escala Actual:\n{nombreEscala}";
            for (int i = 0; i < 7 && i < txtTeclasJugador.Length; i++)
            {
                if (txtTeclasJugador[i] != null) txtTeclasJugador[i].text = notas[i];
            }
        }
        else
        {
            if (txtTonalidadEnemigo != null) txtTonalidadEnemigo.text = $"Enemigo tocando en:\n{nombreEscala}";
        }
    }

    public void CambiarEstadoRetrato(bool esJugador, string estado)
    {
        StopAllCoroutines();
        StartCoroutine(RutinaRetrato(esJugador, estado));
    }

    private IEnumerator RutinaRetrato(bool esJugador, string estado)
    {
        Image targetImage = esJugador ? retratoJugador : retratoEnemigo;
        if (targetImage == null) yield break;

        if (estado == "Hurt") targetImage.sprite = esJugador ? p_Hurt : e_Hurt;
        else if (estado == "Attack") targetImage.sprite = esJugador ? p_Attack : e_Attack;

        yield return new WaitForSeconds(0.5f);
        
        targetImage.sprite = esJugador ? p_Idle : e_Idle;
    }
}