
using UnityEngine;

public class SimulationManager : MonoBehaviour
{
    [Header("Controladores")]
    [SerializeField] private JumpController jumpController;
    [SerializeField] private InteractionController interactionController;

    // PLAY GENERAL
    public void PlayAll()
    {
        jumpController.PlayJump();
        interactionController.PlayInteraction();
    }

    // RESET GENERAL
    public void ResetAll()
    {
        jumpController.ResetJump();
        interactionController.ResetInteraction();
    }

    // CONTROL DEL SALTO
    public void PlayJump()
    {
        jumpController.PlayJump();
    }

    public void ResetJump()
    {
        jumpController.ResetJump();
    }

    // CONTROL DE LA INTERACCION
    public void PlayInteraction()
    {
        interactionController.PlayInteraction();
    }

    public void ResetInteraction()
    {
        interactionController.ResetInteraction();
    }
}
