using UnityEngine;

// Garante que o Rigidbody exista, se não, o Unity adiciona um
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(AudioSource))]
public class MovementController : MonoBehaviour
{
    private float rotationSpeed = 50f;
    public ShootController shootController;

    // --- Novas Variáveis ---
    private Rigidbody rb;
    private Vector3 movimentoInput; // Guarda o input do Update
    private PlayerHealth playerHealth;

    [Header("Áudio de Passos")]
    public AudioSource footstepSource; // Arraste o AudioSource aqui (ou deixa null que ele pega auto)
    public AudioClip[] footstepSounds; // Arraste os sons de grama aqui
    private float baseMoveSpeed;
    [Tooltip("Tempo entre cada passo (em segundos). Diminua se ele correr muito rápido.")]
    public float stepInterval = 0.4f;
    [Range(0.8f, 1.2f)] public float pitchVariation = 0.1f; // Variação para não ficar robótico
    private float stepTimer;
    // Awake roda antes do Start
    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // Pega o AudioSource automaticamente se não foi arrastado
        if (footstepSource == null) footstepSource = GetComponent<AudioSource>();

        if (shootController == null)
        {
            shootController = GetComponent<ShootController>();
        }
        playerHealth = GetComponent<PlayerHealth>();
        if (rb == null)
        {
            Debug.LogError("MovementController precisa de um Rigidbody no objeto " + gameObject.name);
        }
        if (StatsManager.Instance != null)
        {
            baseMoveSpeed = StatsManager.Instance.moveSpeed;
        }
    }

    // Update é o melhor lugar para ler Inputs (teclado/mouse)
    void Update()
    {
        // 1. Captura o input do jogador
        float vMove = Input.GetAxisRaw("Vertical");
        float hMove = Input.GetAxisRaw("Horizontal");

        // 2. Calcula e normaliza o vetor de direção
        // (Não multiplicamos pela velocidade aqui, só guardamos a direção)
        movimentoInput = new Vector3(hMove, 0, vMove).normalized;

        HandleFootsteps();
    }

    // FixedUpdate é o único lugar onde se deve aplicar física (movimento de Rigidbody)
    void FixedUpdate()
    {
        // Se o jogador está morto, impede qualquer movimento
        if (playerHealth != null && playerHealth.isDead)
        {
            if (rb != null) rb.linearVelocity = Vector3.zero;
            return;
        }
        // 3. CALCULA A VELOCIDADE ALVO
        // Nós queremos que a velocidade do Rigidbody seja esta:
        Vector3 targetVelocity = movimentoInput * StatsManager.Instance.moveSpeed;

        // 4. APLICA A VELOCIDADE
        // Em vez de 'MovePosition', nós definimos 'velocity'.
        // O motor de física vai pegar esse valor e lidar com
        // as colisões por conta própria.
        // (Nós mantemos o Y em 0, pois 'Freeze Y' está ativado)
        rb.linearVelocity = new Vector3(targetVelocity.x, 0, targetVelocity.z);


        // 5. APLICA A ROTAÇÃO (Exatamente como antes)
        if (shootController.nearestEnemy == null)
        {
            if (movimentoInput.magnitude > 0.1f)
            {
                Quaternion lookRotation = Quaternion.LookRotation(movimentoInput);
                transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.fixedDeltaTime * rotationSpeed);
            }
        }
    }
    void HandleFootsteps()
    {
        // Se o jogador não está se movendo ou está morto, não toca som
        if (movimentoInput.magnitude < 0.1f || (playerHealth != null && playerHealth.isDead))
        {
            // Reseta o timer para que, ao voltar a andar, o som toque quase imediatamente
            stepTimer = stepInterval * 0.8f;
            return;
        }
        // --- LÓGICA DINÂMICA DE INTERVALO ---
        float currentSpeed = StatsManager.Instance.moveSpeed;

        // Se a velocidade dobrou (40), o intervalo cai pela metade (0.2)
        // O Mathf.Max evita divisão por zero ou intervalo negativo
        float dynamicInterval = stepInterval * (baseMoveSpeed / Mathf.Max(currentSpeed, 1f));
        // ------------------------------------
        // Conta o tempo
        stepTimer -= Time.deltaTime;

        // Hora de tocar o passo!
        if (stepTimer <= 0f)
        {
            PlayRandomFootstep();
            stepTimer = dynamicInterval; // Usa o intervalo calculado
        }
    }

    void PlayRandomFootstep()
    {
        if (footstepSounds.Length == 0 || footstepSource == null) return;

        // Escolhe um som aleatório
        int index = Random.Range(0, footstepSounds.Length);

        // Muda levemente o tom (Pitch) para dar naturalidade
        footstepSource.pitch = 1f + Random.Range(-pitchVariation, pitchVariation);

        // Muda levemente o volume
        float vol = Random.Range(0.8f, 1.0f);

        footstepSource.PlayOneShot(footstepSounds[index], vol);
    }
}