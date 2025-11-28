using UnityEngine;

public class AnimationEventRelay : MonoBehaviour
{
    private MovementController movementController;

    void Start()
    {
        // Procura o script de movimento no objeto PAI (Character)
        movementController = GetComponentInParent<MovementController>();

        if (movementController == null)
        {
            Debug.LogError("AnimationEventRelay: Não encontrei o MovementController nos pais de " + gameObject.name);
        }
    }

    // Esta função precisa ter O MESMO NOME que você colocou no evento da animação
    public void OnFootstep()
    {
        if (movementController != null)
        {
            // Repassa o aviso para o controlador principal
            movementController.OnFootstep();
        }
    }
}