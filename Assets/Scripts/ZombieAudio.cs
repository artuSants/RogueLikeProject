using UnityEngine;
using System.Collections;

public class ZombieAudio : MonoBehaviour
{
    [Header("Sons")]
    public AudioSource audioSource;
    public AudioClip[] zombieSounds; // Arraste seus 3 áudios para cá

    [Header("Configuração")]
    public float minInterval = 5f;  // Mínimo de tempo entre gemidos
    public float maxInterval = 15f; // Máximo de tempo
    [Range(0, 1)] public float playChance = 0.6f; // 60% de chance de tocar quando der o tempo
    
    [Header("Otimização")]
    public float maxDistanceToHear = 20f; // Se o player estiver longe, não toca
    private Transform player;

    void Start()
    {
        // Se esqueceu de arrastar, pega automático
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
        
        // Configurações obrigatórias para som 3D
        audioSource.spatialBlend = 1.0f; // 100% 3D
        audioSource.maxDistance = maxDistanceToHear;
        audioSource.rolloffMode = AudioRolloffMode.Linear;

        // Encontra o player para medir a distância
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;

        // Começa o ciclo
        StartCoroutine(ZombieSoundLoop());
    }

    IEnumerator ZombieSoundLoop()
    {
        // 1. Atraso Inicial Aleatório:
        // Isso impede que todos os zumbis gemam juntos assim que spawnarem
        yield return new WaitForSeconds(Random.Range(0f, 5f));

        while (true)
        {
            // 2. Espera um tempo aleatório até o próximo som
            float waitTime = Random.Range(minInterval, maxInterval);
            yield return new WaitForSeconds(waitTime);

            // 3. Verificações antes de tocar
            if (CanPlaySound())
            {
                PlayRandomSound();
            }
        }
    }

    bool CanPlaySound()
    {
        // O zumbi está morto ou desativado? (Safety check)
        if (!gameObject.activeInHierarchy) return false;
        
        // O player existe?
        if (player == null) return false;

        // Está muito longe? (Otimização principal)
        float distance = Vector3.Distance(transform.position, player.position);
        if (distance > maxDistanceToHear) return false;

        // Sorteio (Chance de ficar quieto)
        // Random.value retorna entre 0.0 e 1.0
        if (Random.value > playChance) return false;

        // Se o audioSource já estiver tocando algo (ex: som de ataque), não interrompa
        if (audioSource.isPlaying) return false;

        return true;
    }

    void PlayRandomSound()
    {
        if (zombieSounds.Length > 0)
        {
            // Escolhe um dos 3 sons aleatoriamente
            int index = Random.Range(0, zombieSounds.Length);
            
            // Varia levemente o Pitch (agudo/grave) para parecerem zumbis diferentes
            audioSource.pitch = Random.Range(0.8f, 1.1f);
            
            audioSource.PlayOneShot(zombieSounds[index]);
        }
    }
}