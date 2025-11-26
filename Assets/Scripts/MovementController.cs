using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(AudioSource))]
public class MovementController : MonoBehaviour
{
    private float rotationSpeed = 50f;
    public ShootController shootController;

    // --- Variáveis de Movimento ---
    private Rigidbody rb;
    private Vector3 movimentoInput; 
    private PlayerHealth playerHealth;

    [Header("Áudio de Passos")]
    public AudioSource footstepSource; 
    public AudioClip[] footstepSounds; 

    // --- MUDANÇA: De Tempo para Distância ---
    [Tooltip("Distância em metros que o personagem percorre para dar um passo. Aumente se o som estiver muito rápido.")]
    public float stepDistance = 2.0f; // Valor inicial recomendado (ajuste na Unity)
    
    [Header("Variação de Tom")]
    [Range(0.8f, 1.5f)] public float minPitch = 0.9f; // Mínimo (0.9 é um pouco mais grave)
    [Range(0.8f, 1.5f)] public float maxPitch = 1.1f;
    
    private float distanceTraveled; // Acumulador de distância

    void Start()
    {
        rb = GetComponent<Rigidbody>();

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
        // Removemos a captura de baseMoveSpeed, pois não precisamos mais dela!
    }

    void Update()
    {
        float vMove = Input.GetAxisRaw("Vertical");
        float hMove = Input.GetAxisRaw("Horizontal");

        movimentoInput = new Vector3(hMove, 0, vMove).normalized;

        HandleFootsteps();
    }

    void FixedUpdate()
    {
        if (playerHealth != null && playerHealth.isDead)
        {
            if (rb != null) rb.linearVelocity = Vector3.zero;
            return;
        }
        
        Vector3 targetVelocity = movimentoInput * StatsManager.Instance.moveSpeed;
        rb.linearVelocity = new Vector3(targetVelocity.x, 0, targetVelocity.z);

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
        // Se morto, não faz nada
        if (playerHealth != null && playerHealth.isDead) return;

        // --- LÓGICA DE DISTÂNCIA (STRIDE) ---
        
        // Usamos a velocidade REAL do Rigidbody. 
        // Isso é melhor que usar 'moveSpeed' porque se você correr contra uma parede,
        // a velocidade do RB será 0 e o som não vai tocar (o que é correto).
        float currentRealSpeed = rb.linearVelocity.magnitude;

        // Se estiver quase parado, zera o acumulador para recomeçar o ciclo do passo
        if (currentRealSpeed < 0.1f)
        {
            
            distanceTraveled = stepDistance; 
            
            return;
        }

        // Acumula a distância percorrida neste frame (Velocidade * Tempo = Distância)
        distanceTraveled += currentRealSpeed * Time.deltaTime;

        // Se a distância acumulada passou do tamanho do passo...
        if (distanceTraveled >= stepDistance)
        {
            PlayRandomFootstep();
            
            // Reduz o acumulador (não zeramos para manter a precisão matemática sobrando)
            distanceTraveled -= stepDistance; 
        }
    }

    void PlayRandomFootstep()
    {
        if (footstepSounds.Length == 0 || footstepSource == null) return;

        // Escolhe um som aleatório
        int index = Random.Range(0, footstepSounds.Length);

        // --- MUDANÇA AQUI ---
        // Agora o pitch sorteia um valor exato entre o Mínimo e o Máximo que você definiu
        footstepSource.pitch = Random.Range(minPitch, maxPitch);
        // --------------------

        // Muda levemente o volume
        float vol = Random.Range(0.8f, 1.0f);

        footstepSource.PlayOneShot(footstepSounds[index], vol);
    }
}