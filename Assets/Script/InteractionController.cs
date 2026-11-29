
using UnityEngine;
using DG.Tweening;

public class InteractionController : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Transform cuboAzul;
    [SerializeField] private Transform cuboRojo;

    [SerializeField] private Renderer rendererAzul;
    [SerializeField] private Renderer rendererRojo;

    [Header("Movimiento")]
    [SerializeField] private float retrocesoRojo = 1.5f;

    [Header("Duraciones")]
    [SerializeField] private float duracionCarga = 0.2f;
    [SerializeField] private float duracionAtaque = 0.45f;
    [SerializeField] private float duracionImpacto = 0.35f;
    [SerializeField] private float duracionRecuperacion = 0.4f;

    [Header("Efectos")]
    [SerializeField] private float intensidadCarga = 0.75f;
    [SerializeField] private float intensidadImpacto = 0.7f;

    [Header("Efectos de impacto")]
    [SerializeField] private float intensidadTemblor = 0.12f;
    [SerializeField] private float intensidadRotacion = 12f;

    [Header("Time Dilation")]
    [SerializeField, Range(0.1f, 1f)]
    private float velocidadTiempo = 0.35f;

    [SerializeField] private float duracionEntradaLenta = 0.08f;
    [SerializeField] private float duracionLenta = 0.12f;
    [SerializeField] private float duracionRecuperacionTiempo = 0.25f;

    private Vector3 posicionInicialAzul;
    private Vector3 posicionInicialRojo;

    private Vector3 escalaInicialAzul;
    private Vector3 escalaInicialRojo;

    private Quaternion rotacionInicialAzul;
    private Quaternion rotacionInicialRojo;

    private Color colorInicialAzul;
    private Color colorInicialRojo;

    private Material materialAzul;
    private Material materialRojo;

    private Sequence interactionSequence;
    private Sequence timeDilationSequence;

    private float tiempoEscalaOriginal;

    private void Awake()
    {
        posicionInicialAzul = cuboAzul.position;
        posicionInicialRojo = cuboRojo.position;

        escalaInicialAzul = cuboAzul.localScale;
        escalaInicialRojo = cuboRojo.localScale;

        rotacionInicialAzul = cuboAzul.rotation;
        rotacionInicialRojo = cuboRojo.rotation;

        materialAzul = rendererAzul.material;
        materialRojo = rendererRojo.material;

        colorInicialAzul = materialAzul.color;
        colorInicialRojo = materialRojo.color;

        tiempoEscalaOriginal = Time.timeScale;
    }

    public void PlayInteraction()
    {
        if (interactionSequence != null && interactionSequence.IsActive())
            return;

        float distanciaContacto =
            (escalaInicialAzul.x + escalaInicialRojo.x) / 2f - 0.05f;

        Vector3 posicionAtaque = posicionInicialRojo
            - Vector3.right * distanciaContacto;

        Vector3 posicionRetroceso = posicionInicialRojo
            + Vector3.right * retrocesoRojo;

        Vector3 escalaCargaAzul = new Vector3(
            escalaInicialAzul.x * 1.2f,
            escalaInicialAzul.y * intensidadCarga,
            escalaInicialAzul.z * 1.2f
        );

        Vector3 escalaImpactoRojo = new Vector3(
            escalaInicialRojo.x * 1.2f,
            escalaInicialRojo.y * intensidadImpacto,
            escalaInicialRojo.z * 1.2f
        );

        interactionSequence = DOTween.Sequence();

        // ACCION 1: El cubo azul se prepara
        interactionSequence.Append(
            cuboAzul.DOScale(escalaCargaAzul, duracionCarga)
                .SetEase(Ease.OutQuad)
        );

        // ACCION 2: El cubo azul se lanza hacia el rojo
        interactionSequence.Append(
            cuboAzul.DOMove(posicionAtaque, duracionAtaque)
                .SetEase(Ease.InQuad)
        );

        // ACCION 3: El cubo azul gira durante el ataque
        interactionSequence.Join(
            cuboAzul.DORotate(
                rotacionInicialAzul.eulerAngles + new Vector3(0, 360, 0),
                duracionAtaque,
                RotateMode.FastBeyond360
            ).SetEase(Ease.OutQuad)
        );

        // TIME DILATION: Ralentizamos el tiempo justo antes del impacto
        interactionSequence.AppendCallback(StartTimeDilation);

        // ACCION 4: El cubo rojo recibe el impacto y retrocede
        interactionSequence.Append(
            cuboRojo.DOMove(posicionRetroceso, duracionImpacto)
                .SetEase(Ease.OutBack)
        );

        // Compresion del cubo rojo
        interactionSequence.Join(
            cuboRojo.DOScale(
                escalaImpactoRojo,
                duracionImpacto * 0.4f
            ).SetEase(Ease.OutQuad)
        );

        // Temblor al recibir el golpe
        interactionSequence.Join(
            cuboRojo.DOShakePosition(
                duracionImpacto,
                intensidadTemblor,
                12,
                90,
                false,
                true
            )
        );

        // Reaccion de rotacion
        interactionSequence.Join(
            cuboRojo.DOPunchRotation(
                new Vector3(0, 0, intensidadRotacion),
                duracionImpacto,
                5,
                0.7f
            )
        );

        // ACCION 5: Destello blanco de ambos cubos
        interactionSequence.Join(
            materialAzul.DOColor(Color.white, 0.1f)
        );

        interactionSequence.Join(
            materialRojo.DOColor(Color.white, 0.1f)
        );

        // Recuperacion de los colores
        interactionSequence.Append(
            materialAzul.DOColor(colorInicialAzul, 0.2f)
        );

        interactionSequence.Join(
            materialRojo.DOColor(colorInicialRojo, 0.2f)
        );

        // ACCION 6: Recuperacion de escalas y rotaciones
        // Las posiciones se conservan al terminar
        interactionSequence.Append(
            cuboAzul.DOScale(escalaInicialAzul, duracionRecuperacion)
                .SetEase(Ease.OutBack)
        );

        interactionSequence.Join(
            cuboRojo.DOScale(escalaInicialRojo, duracionRecuperacion)
                .SetEase(Ease.OutBack)
        );

        interactionSequence.Join(
            cuboAzul.DORotate(
                rotacionInicialAzul.eulerAngles,
                duracionRecuperacion
            )
        );

        interactionSequence.Join(
            cuboRojo.DORotate(
                rotacionInicialRojo.eulerAngles,
                duracionRecuperacion
            )
        );
    }

    private void StartTimeDilation()
    {
        if (timeDilationSequence != null &&
            timeDilationSequence.IsActive())
        {
            timeDilationSequence.Kill();
        }

        timeDilationSequence = DOTween.Sequence();

        // Esta secuencia utiliza tiempo independiente
        timeDilationSequence.SetUpdate(true);

        // Entrada progresiva en camara lenta
        timeDilationSequence.Append(
            DOTween.To(
                () => Time.timeScale,
                valor => Time.timeScale = valor,
                tiempoEscalaOriginal * velocidadTiempo,
                duracionEntradaLenta
            )
        );

        // Mantenemos brevemente la camara lenta
        timeDilationSequence.AppendInterval(duracionLenta);

        // Recuperamos la velocidad normal
        timeDilationSequence.Append(
            DOTween.To(
                () => Time.timeScale,
                valor => Time.timeScale = valor,
                tiempoEscalaOriginal,
                duracionRecuperacionTiempo
            )
        );

        timeDilationSequence.OnComplete(() =>
        {
            Time.timeScale = tiempoEscalaOriginal;
        });
    }

    public void ResetInteraction()
    {
        if (interactionSequence != null)
        {
            interactionSequence.Kill();
            interactionSequence = null;
        }

        if (timeDilationSequence != null)
        {
            timeDilationSequence.Kill();
            timeDilationSequence = null;
        }

        // Restauramos siempre la velocidad del tiempo
        Time.timeScale = tiempoEscalaOriginal;

        cuboAzul.position = posicionInicialAzul;
        cuboRojo.position = posicionInicialRojo;

        cuboAzul.localScale = escalaInicialAzul;
        cuboRojo.localScale = escalaInicialRojo;

        cuboAzul.rotation = rotacionInicialAzul;
        cuboRojo.rotation = rotacionInicialRojo;

        materialAzul.color = colorInicialAzul;
        materialRojo.color = colorInicialRojo;
    }
}
