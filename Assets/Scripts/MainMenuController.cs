using UnityEngine;

public class MainMenuController : MonoBehaviour
{
    [Header("Referências")]
    public GameObject menuCanvas; // Arraste o objeto "MainMenu_Canvas" aqui

    void Start()
    {
        // 1. CONGELA o tempo assim que o jogo abre
        Time.timeScale = 0f; 

        // 2. Garante que o menu esteja visível
        if (menuCanvas != null) 
        {
            menuCanvas.SetActive(true);
        }
    }

    // Esta função será chamada pelo botão
    public void StartGame()
    {
        // 1. DESCONGELA o tempo (o jogo começa a rodar)
        Time.timeScale = 1f;

        // 2. DESATIVA o Canvas do menu
        if (menuCanvas != null) 
        {
            menuCanvas.SetActive(false);
        }
    }
    public void QuitGame()
    {
        Debug.Log("Saindo do jogo..."); // Mensagem para você ver que funcionou
        
        Application.Quit(); // Fecha o jogo (Build)

        // Este trecho abaixo faz o botão parar o Play Mode dentro do Editor da Unity
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}