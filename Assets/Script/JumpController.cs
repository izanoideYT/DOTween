
using UnityEngine;
using DG.Tweening;

public class JumpController : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Transform destino;
    [SerializeField] private Renderer rendererCubo;
    [SerializeField] private Renderer rendererDestino;

    [Header("Salto")]
    [SerializeField] private float duracionSalto = 1.5f;
    [SerializeField] private float alturaSalto = 2f;

    [Header("Anticipacion y carga")]
    [SerializeField] private float duracionCarga = 0.25f;
    [SerializeField] private float duracionRecuperacion = 0.15f;
    [SerializeField] private float compresion = 0.7f;
    [SerializeField] private float ensanchamiento = 1.2f;

    [Header("Estiramiento en el aire")]
    [SerializeField] private float factorEstiramiento = 1.3f;
    [SerializeField] private float factorCompresionAire = 0.85f;
    [SerializeField] private float duracionEstiramiento = 0.15f;
    [SerializeField] private float recuperacionAire = 0.3f;

    [Header("Rotacion en el aire")]
    [SerializeField] private float inclinacionX = 12f;
    [SerializeField] private float inclinacionZ = 10f;
    [SerializeField, Range(0f, 1f)]
    private float momentoInicioRotacion = 0.7f;

    [Header("Impacto en plataforma")]
    [SerializeField] private float compresionPlataforma = 0.96f;
    [SerializeField] private float duracionImpactoPlataforma = 0.08f;

    private Vector3 posicionInicial;
    private Vector3 escalaInicial;
    private Quaternion rotacionInicial;

    private Vector3 escalaDestinoInicial;

    private Material materialCubo;
    private Material materialDestino;

    private Color colorInicialCubo;
    private Color colorInicialDestino;

    private Sequence saltoSequence;

    private void Awake()
    {
        posicionInicial = transform.position;
        escalaInicial = transform.localScale;
        rotacionInicial = transform.rotation;

        escalaDestinoInicial = destino.localScale;

        materialCubo = rendererCubo.material;
        materialDestino = rendererDestino.material;

        colorInicialCubo = materialCubo.color;
        colorInicialDestino = materialDestino.color;
    }

    public void PlayJump()
    {
        if (saltoSequence != null && saltoSequence.IsActive())
            return;

        Vector3 posicionAterrizaje = new Vector3(
            destino.position.x,
            destino.position.y
                + (destino.localScale.y / 2f)
                + (escalaInicial.y / 2f),
            destino.position.z
        );

        Vector3 escalaCarga = new Vector3(
            escalaInicial.x * ensanchamiento,
            escalaInicial.y * compresion,
            escalaInicial.z * ensanchamiento
        );

        Vector3 escalaEstirada = new Vector3(
            escalaInicial.x * factorCompresionAire,
            escalaInicial.y * factorEstiramiento,
            escalaInicial.z * factorCompresionAire
        );

        Vector3 rotacionAire = rotacionInicial.eulerAngles
            + new Vector3(inclinacionX, 360f, inclinacionZ);

        saltoSequence = DOTween.Sequence();

        // ACCION 1: Anticipacion y compresion
        saltoSequence.Append(
            transform.DOScale(escalaCarga, duracionCarga)
                .SetEase(Ease.OutQuad)
        );

        // ACCION 2: Recuperacion antes del salto
        saltoSequence.Append(
            transform.DOScale(escalaInicial, duracionRecuperacion)
                .SetEase(Ease.OutBack)
        );

        // ACCION 3: Salto hacia la plataforma
        saltoSequence.Append(
            transform.DOJump(
                posicionAterrizaje,
                alturaSalto,
                1,
                duracionSalto
            ).SetEase(Ease.OutQuad)
        );

        // ACCION 4: Estiramiento durante el despegue
        saltoSequence.Join(
            transform.DOScale(
                escalaEstirada,
                duracionEstiramiento
            ).SetEase(Ease.OutQuad)
        );

        // ACCION 5: Recuperacion de escala durante el vuelo
        saltoSequence.Insert(
            duracionCarga
                + duracionRecuperacion
                + duracionEstiramiento,
            transform.DOScale(escalaInicial, recuperacionAire)
                .SetEase(Ease.OutBack)
        );

        // ACCION 6: Rotacion al acercarse a la plataforma
        float inicioRotacion = duracionSalto * momentoInicioRotacion;

        saltoSequence.Insert(
            duracionCarga + duracionRecuperacion + inicioRotacion,
            transform.DORotate(
                rotacionAire,
                duracionSalto * (1f - momentoInicioRotacion),
                RotateMode.FastBeyond360
            ).SetEase(Ease.OutQuad)
        );

        // ACCION 7: Recuperacion de la rotacion al aterrizar
        saltoSequence.Append(
            transform.DORotate(
                rotacionInicial.eulerAngles,
                0.2f
            ).SetEase(Ease.OutBack)
        );

        Vector3 escalaAterrizaje = new Vector3(
            escalaInicial.x * 1.3f,
            escalaInicial.y * 0.55f,
            escalaInicial.z * 1.3f
        );

        Vector3 escalaOvershoot = new Vector3(
            escalaInicial.x * 0.9f,
            escalaInicial.y * 1.2f,
            escalaInicial.z * 0.9f
        );

        Vector3 escalaImpactoDestino = escalaDestinoInicial
            * compresionPlataforma;

        // ACCION 8: Impacto visual en la plataforma
        saltoSequence.Append(
            destino.DOScale(
                escalaImpactoDestino,
                duracionImpactoPlataforma
            ).SetEase(Ease.OutQuad)
        );

        // ACCION 9: Compresion del cubo al aterrizar
        saltoSequence.Join(
            transform.DOScale(escalaAterrizaje, 0.18f)
                .SetEase(Ease.OutQuad)
        );

        // ACCION 10: Destello del cubo y de la plataforma
        saltoSequence.Join(
            materialCubo.DOColor(Color.white, 0.08f)
        );

        saltoSequence.Join(
            materialDestino.DOColor(Color.white, 0.08f)
        );

        // ACCION 11: Recuperacion de la plataforma y colores
        saltoSequence.Append(
            destino.DOScale(escalaDestinoInicial, 0.18f)
                .SetEase(Ease.OutBack)
        );

        saltoSequence.Join(
            materialCubo.DOColor(colorInicialCubo, 0.18f)
        );

        saltoSequence.Join(
            materialDestino.DOColor(colorInicialDestino, 0.18f)
        );

        // ACCION 12: Primer rebote
        saltoSequence.Append(
            transform.DOScale(escalaOvershoot, 0.15f)
                .SetEase(Ease.OutQuad)
        );

        // ACCION 13: Estabilizacion
        saltoSequence.Append(
            transform.DOScale(escalaInicial, 0.2f)
                .SetEase(Ease.OutBack)
        );

        // ACCION 14: Segundo rebote
        saltoSequence.Append(
            transform.DOScale(
                escalaAterrizaje = new Vector3(1f, 0.8f, 1f),
                0.1f
            ).SetEase(Ease.OutQuad)
        );

        saltoSequence.Append(
            transform.DOScale(escalaInicial, 0.15f)
                .SetEase(Ease.OutBack)
        );

        // ACCION 15: Ultimo rebote y estabilizacion final
        saltoSequence.Append(
            transform.DOScale(
                escalaInicial = new Vector3(1.05f, 0.95f, 1.05f),
                0.1f
            ).SetEase(Ease.OutQuad)
        );

        saltoSequence.Append(
            transform.DOScale(escalaInicial, 0.2f)
                .SetEase(Ease.OutBounce)
        );
    }

    public void ResetJump()
    {
        if (saltoSequence != null)
        {
            saltoSequence.Kill();
            saltoSequence = null;
        }

        transform.position = posicionInicial;
        transform.localScale = escalaInicial;
        transform.rotation = rotacionInicial;

        destino.localScale = escalaDestinoInicial;

        materialCubo.color = colorInicialCubo;
        materialDestino.color = colorInicialDestino;
    }
}
