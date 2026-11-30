
using UnityEngine;
using DG.Tweening;

public class MovimientoNube : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float velocidad = 5f;
    [SerializeField] private float posicionInicial = -12f;
    [SerializeField] private float posicionFinal = 12f;

    private void Start()
    {
        transform.position = new Vector3(
            posicionInicial,
            transform.position.y,
            transform.position.z
        );

        MoverNube();
    }

    private void MoverNube()
    {
        transform.DOMoveX(posicionFinal, velocidad)
            .SetEase(Ease.Linear)
            .OnComplete(() =>
            {
                transform.position = new Vector3(
                    posicionInicial,
                    transform.position.y,
                    transform.position.z
                );

                MoverNube();
            });
    }
}
