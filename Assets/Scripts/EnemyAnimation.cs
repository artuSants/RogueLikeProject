using UnityEngine;

public class EnemyAnimation : MonoBehaviour
{
    [Header("Referências Automáticas")]
    public Animator animator; // O Animator do filho
    public Rigidbody rb;      // O Rigidbody deste objeto (Pai)
    private string deadParam = "isDead";

    void Start()
    {
        // Pega o Rigidbody do próprio objeto
        rb = GetComponent<Rigidbody>();

        // PROCURA o Animator nos objetos filhos (já que o script tá no pai)
        // Isso é crucial porque o Animator está no modelo 3D (Soldier_Male)
        animator = GetComponentInChildren<Animator>();

        if (animator == null) Debug.LogError("Não achei o Animator nos filhos!");
    }

     
    public void PlayDeath()
    {
        // Usamos um Bool para "travar" o personagem no estado de morte
        if (animator)
        {
            animator.SetBool(deadParam, true);
            Debug.Log($"EnemyAnimation: PlayDeath called on {gameObject.name}");
        }
        else
        {
            Debug.LogWarning($"EnemyAnimation: no Animator found to play death on {gameObject.name}");
        }
    }
}