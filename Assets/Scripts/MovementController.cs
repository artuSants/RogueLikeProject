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

    [Header("Configuração de Passos")]
    [Tooltip("Se ativado, ignora o cálculo de distância e espera o evento 'OnFootstep' da animação.")]
    public bool useAnimationEvents = false;

    [Tooltip("Distância em metros para dar um passo (apenas se useAnimationEvents = false).")]
    public float stepDistance = 2.0f; 
    
    [Header("Variação de Tom")]
    [Range(0.8f, 1.5f)] public float minPitch = 0.9f; 
    [Range(0.8f, 1.5f)] public float maxPitch = 1.1f;
    
    private float distanceTraveled; 

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        // No Unity 6 / 2023+, rb.velocity pode ser rb.linearVelocity. 
        // Se der erro, troque de volta para rb.velocity

        if (footstepSource == null) footstepSource = GetComponent<AudioSource>();

        if (shootController == null)
            shootController = GetComponent<ShootController>();
        
        playerHealth = GetComponent<PlayerHealth>();
        
        if (rb == null)
            Debug.LogError("MovementController precisa de um Rigidbody no objeto " + gameObject.name);
    }

    void Update()
    {
        float vMove = Input.GetAxisRaw("Vertical");
        float hMove = Input.GetAxisRaw("Horizontal");

        movimentoInput = new Vector3(hMove, 0, vMove).normalized;

        // Só roda a lógica matemática se NÃO estivermos usando eventos da animação
        if (!useAnimationEvents)
        {
            HandleFootstepsMath();
        }
    }

    void FixedUpdate()
    {
        if (playerHealth != null && playerHealth.isDead)
        {
            if (rb != null) rb.linearVelocity = Vector3.zero; // Unity 6 (ou rb.velocity)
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

    // --- MÉTODO 1: Via Matemática (Seu antigo) ---
    void HandleFootstepsMath()
    {
        if (playerHealth != null && playerHealth.isDead) return;

        float currentRealSpeed = rb.linearVelocity.magnitude;

        if (currentRealSpeed < 0.1f)
        {
            distanceTraveled = stepDistance; 
            return;
        }

        distanceTraveled += currentRealSpeed * Time.deltaTime;

        if (distanceTraveled >= stepDistance)
        {
            PlayRandomFootstep();
            distanceTraveled -= stepDistance; 
        }
    }

    // --- MÉTODO 2: Via Animation Event (Novo e Recomendado) ---
    // Adicione um evento na aba Animation chamado "OnFootstep"
    public void OnFootstep()
    {
        if (playerHealth != null && playerHealth.isDead) return;
        
        // Verifica se está realmente movendo para não tocar som deslizando parado
        if (rb.linearVelocity.magnitude > 0.1f)
        {
            PlayRandomFootstep();
        }
    }

    void PlayRandomFootstep()
    {
        if (footstepSounds.Length == 0 || footstepSource == null) return;

        int index = Random.Range(0, footstepSounds.Length);

        footstepSource.pitch = Random.Range(minPitch, maxPitch);
        float vol = Random.Range(0.8f, 1.0f);

        footstepSource.PlayOneShot(footstepSounds[index], vol);
    }
}