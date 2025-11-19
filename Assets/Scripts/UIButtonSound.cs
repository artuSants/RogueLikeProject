using UnityEngine;
using UnityEngine.EventSystems; // <--- Necessário para eventos de UI

// Estas interfaces (IPointer...) permitem que o script "sinta" o mouse
public class UIButtonSound : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
{
    [Header("Configuração")]
    public AudioSource audioSource; // Arraste um AudioSource (pode ser o da música ou um novo)

    [Header("Sons")]
    public AudioClip hoverSound;    // Som de "bip" ao passar o mouse
    public AudioClip clickSound;    // Som de confirmar ao clicar

    void Start()
    {
        if (audioSource == null)
        {
            // Procura na cena um objeto chamado "AudioManager"
            GameObject audioObj = GameObject.Find("SFX_Manager");

            if (audioObj != null)
            {
                audioSource = audioObj.GetComponent<AudioSource>();
            }
            else
            {
                Debug.LogWarning("O botão " + gameObject.name + " não achou o AudioManager!");
            }
        }
    }
    // Dispara automaticamente quando o mouse ENTRA no botão
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (hoverSound != null && audioSource != null)
        {
            // PlayOneShot é ideal para UI, pois não corta outros sons
            audioSource.PlayOneShot(hoverSound);
        }
    }

    // Dispara automaticamente quando CLICA no botão
    public void OnPointerClick(PointerEventData eventData)
    {
        if (clickSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(clickSound);
        }
    }
}