using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class WinPopupUI : MonoBehaviour
{
    [SerializeField] private MissionState missionState;
    [SerializeField] private AirlockController airlockController;
    [SerializeField] private GameObject popupRoot;
    [SerializeField] private Text resultText;
    [SerializeField] private Button restartButton;
    [SerializeField] private GameObject astronautVisual;
    [SerializeField] private int confettiBurstCount = 700;
    [SerializeField] private int explosionBurstCount = 180;

    private ParticleSystem confettiParticles;
    private ParticleSystem explosionParticles;
    private bool celebrationCreated;

    private void Awake()
    {
        if (missionState == null || airlockController == null ||
            popupRoot == null || resultText == null || restartButton == null ||
            astronautVisual == null)
        {
            Debug.LogError("WinPopupUI is missing required scene references.", this);
            enabled = false;
            return;
        }

        popupRoot.SetActive(false);
    }

    private void OnEnable()
    {
        if (airlockController != null)
        {
            airlockController.AirlockReached += Show;
        }

        if (restartButton != null)
        {
            restartButton.onClick.AddListener(Restart);
        }
    }

    private void OnDisable()
    {
        if (airlockController != null)
        {
            airlockController.AirlockReached -= Show;
        }

        if (restartButton != null)
        {
            restartButton.onClick.RemoveListener(Restart);
        }
    }

    private void Update()
    {
        if (popupRoot.activeSelf &&
            Keyboard.current != null &&
            Keyboard.current.rKey.wasPressedThisFrame)
        {
            Restart();
        }
    }

    private void Show()
    {
        if (missionState.DebrisCount != 3)
        {
            return;
        }

        resultText.text = $"Code debris collected: {missionState.DebrisCount}/3";
        popupRoot.SetActive(true);

        Vector3 effectPosition = astronautVisual.transform.position;
        astronautVisual.SetActive(false);
        CreateCelebrationEffects();
        confettiParticles.transform.position = effectPosition;
        explosionParticles.transform.position = effectPosition;
        confettiParticles.Emit(confettiBurstCount);
        explosionParticles.Emit(explosionBurstCount);
    }

    private void CreateCelebrationEffects()
    {
        if (celebrationCreated)
        {
            return;
        }

        confettiParticles = CreateParticleSystem("WinConfetti", false);
        explosionParticles = CreateParticleSystem("BotExplosion", true);
        celebrationCreated = true;
    }

    private ParticleSystem CreateParticleSystem(string systemName, bool isExplosion)
    {
        GameObject systemObject = new GameObject(systemName);
        systemObject.transform.SetParent(transform);
        ParticleSystem particles = systemObject.AddComponent<ParticleSystem>();
        ParticleSystem.MainModule main = particles.main;
        main.loop = false;
        main.playOnAwake = false;
        main.startLifetime = isExplosion
            ? new ParticleSystem.MinMaxCurve(0.4f, 1.1f)
            : new ParticleSystem.MinMaxCurve(2.5f, 4.5f);
        main.startSpeed = isExplosion
            ? new ParticleSystem.MinMaxCurve(5f, 10f)
            : new ParticleSystem.MinMaxCurve(3f, 7f);
        main.startSize = isExplosion
            ? new ParticleSystem.MinMaxCurve(0.12f, 0.35f)
            : new ParticleSystem.MinMaxCurve(0.08f, 0.18f);
        main.startRotation = new ParticleSystem.MinMaxCurve(
            -Mathf.PI,
            Mathf.PI);
        main.maxParticles = isExplosion
            ? Mathf.Max(explosionBurstCount * 2, 360)
            : Mathf.Max(confettiBurstCount * 2, 1400);
        main.startColor = isExplosion
            ? new ParticleSystem.MinMaxGradient(
                new Color(1f, 0.95f, 0.25f),
                new Color(1f, 0.15f, 0.05f))
            : new ParticleSystem.MinMaxGradient(
                new Color(0.78f, 0.35f, 1f),
                new Color(0.15f, 0.85f, 1f));

        ParticleSystem.EmissionModule emission = particles.emission;
        emission.enabled = false;

        ParticleSystem.ShapeModule shape = particles.shape;
        shape.enabled = true;
        if (isExplosion)
        {
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.2f;
        }
        else
        {
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 28f;
            shape.radius = 0.35f;
        }

        ParticleSystem.RotationOverLifetimeModule rotation = particles.rotationOverLifetime;
        rotation.enabled = true;
        rotation.z = isExplosion
            ? new ParticleSystem.MinMaxCurve(0f)
            : new ParticleSystem.MinMaxCurve(-6f, 6f);

        ParticleSystemRenderer renderer = particles.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        renderer.sharedMaterial = new Material(Shader.Find("Sprites/Default"));

        return particles;
    }

    private void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
