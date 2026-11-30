
using UnityEngine;

public class SimulationManager : MonoBehaviour
{
    [Header("Controladores")]
    [SerializeField] private JumpController jumpController;
    [SerializeField] private InteractionController interactionController;

    
    public void PlayAll()
    {
        jumpController.PlayJump();
        interactionController.PlayInteraction();
    }

    
    public void ResetAll()
    {
        jumpController.ResetJump();
        interactionController.ResetInteraction();
    }

    
    public void PlayJump()
    {
        jumpController.PlayJump();
    }

    public void ResetJump()
    {
        jumpController.ResetJump();
    }

    
    public void PlayInteraction()
    {
        interactionController.PlayInteraction();
    }

    public void ResetInteraction()
    {
        interactionController.ResetInteraction();
    }
}
