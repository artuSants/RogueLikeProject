using UnityEngine;

// Garante que o Rigidbody exista, se não, o Unity adiciona um
[RequireComponent(typeof(Rigidbody))]
public class MovementController : MonoBehaviour
{
    private float rotationSpeed = 50f;
    public ShootController shootController;

    // --- Novas Variáveis ---
    private Rigidbody rb;
    private Vector3 movimentoInput; // Guarda o input do Update
    private PlayerHealth playerHealth;

    // Awake roda antes do Start
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (shootController == null)
        {
            shootController = GetComponent<ShootController>();
        }
        playerHealth = GetComponent<PlayerHealth>();
        if (rb == null)
        {
            Debug.LogError("MovementController precisa de um Rigidbody no objeto " + gameObject.name);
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
}