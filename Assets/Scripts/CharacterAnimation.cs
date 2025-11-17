using UnityEngine;

public class CharacterAnimation : MonoBehaviour
{
    [Header("Referências Automáticas")]
    public Animator animator; // O Animator do filho
    public Rigidbody rb;      // O Rigidbody deste objeto (Pai)

    // O nome do parâmetro que criamos no Animator
    private string speedParam = "Speed";
    private string aimParam = "isAiming"; // NOVO: Crie um Trigger com este nome
    private string deadParam = "isDead";
    private string fireRateParam = "FireRate";

    void Start()
    {
        // Pega o Rigidbody do próprio objeto
        rb = GetComponent<Rigidbody>();

        // PROCURA o Animator nos objetos filhos (já que o script tá no pai)
        // Isso é crucial porque o Animator está no modelo 3D (Soldier_Male)
        animator = GetComponentInChildren<Animator>();

        if (animator == null) Debug.LogError("Não achei o Animator nos filhos!");
    }

    void Update()
    {
        if (animator != null && rb != null)
        {
            // Calcula a velocidade horizontal (ignorando subidas/descidas)
            // Se estiver usando Unity antiga use rb.velocity, na nova é rb.linearVelocity
            Vector3 horizontalSpeed = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
            
            // Pega o valor numérico da velocidade (ex: 0, 5.5, 10...)
            float currentSpeed = horizontalSpeed.magnitude;

            // Envia para o Animator com uma suavização (DampTime) de 0.1s
            animator.SetFloat(speedParam, currentSpeed, 0.1f, Time.deltaTime);
        }
    }

    public void SetAiming(bool isAiming)
    {
        if (animator) animator.SetBool(aimParam, isAiming);
    }
    public void UpdateFireRate(float rate)
    {
        // Se a cadência for 0, usa 1 (padrão) para não parar a animação
        if (rate <= 0) rate = 1f; 
        
        if (animator) animator.SetFloat(fireRateParam, rate);
    }
    public void PlayDeath()
    {
        // Usamos um Bool para "travar" o personagem no estado de morte
        if (animator) animator.SetBool(deadParam, true); 
    }
}