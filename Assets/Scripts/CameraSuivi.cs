using UnityEngine;
using UnityEngine.InputSystem;

public class CameraSuivi : MonoBehaviour
{
    public enum ModeCamera
    {
        Normale,
        Derriere
    }

    [Header("Cible & Mode")]
    public Transform cible;
    public ModeCamera modeActuel = ModeCamera.Normale;
    public float hauteurRegard = 1.5f;

    [Header("Distances & Angles de base")]
    public float distanceZoom = 12f;
    public float distanceMin = 4f;
    public float distanceMax = 25f;
    public float hauteurCamera = 9f;
    public float angleYaw = 0f; // Rotation horizontale autour de la cible

    [Header("Vitesses")]
    public float vitesseSuivi = 8f;
    public float vitesseRotation = 8f;
    public float vitesseYawClavier = 90f;
    public float vitesseZoom = 10f;

    [Header("Input Actions")]
    public InputActionReference actionSwitchCamera;
    public InputActionReference actionRotateCamera;
    public InputActionReference actionZoomCamera;

    private void OnEnable()
    {
        ActiverAction(actionSwitchCamera);
        ActiverAction(actionRotateCamera);
        ActiverAction(actionZoomCamera);

        if (actionSwitchCamera != null && actionSwitchCamera.action != null)
            actionSwitchCamera.action.performed += OnSwitchCamera;
    }

    private void OnDisable()
    {
        if (actionSwitchCamera != null && actionSwitchCamera.action != null)
            actionSwitchCamera.action.performed -= OnSwitchCamera;
    }

    private void ActiverAction(InputActionReference refAction)
    {
        if (refAction != null && refAction.action != null && !refAction.action.enabled)
            refAction.action.Enable();
    }

    private void OnSwitchCamera(InputAction.CallbackContext context)
    {
        modeActuel = (modeActuel == ModeCamera.Normale)
            ? ModeCamera.Derriere
            : ModeCamera.Normale;
    }

    private void Update()
    {
        if (cible == null) return;

        // 1. Rotation orbitale (1D Axis : -1 à +1)
        if (actionRotateCamera != null && actionRotateCamera.action != null)
        {
            float rotInput = actionRotateCamera.action.ReadValue<float>();
            if (Mathf.Abs(rotInput) > 0.01f)
            {
                // Si tu utilises Mouse Delta X, divise par ex. par 10f et retire Time.deltaTime
                angleYaw += rotInput * vitesseYawClavier * Time.deltaTime;
            }
        }

        // 2. Zoom (molette ou 1D Axis)
        if (actionZoomCamera != null && actionZoomCamera.action != null)
        {
            float zoomInput = actionZoomCamera.action.ReadValue<float>();
            if (Mathf.Abs(zoomInput) > 0.01f)
            {
                // Molette vers le haut = valeur positive -> rapproche la caméra
                float deltaZoom = zoomInput > 1f || zoomInput < -1f
                    ? Mathf.Sign(zoomInput) * vitesseZoom * Time.deltaTime
                    : zoomInput * vitesseZoom * Time.deltaTime;

                distanceZoom = Mathf.Clamp(distanceZoom - deltaZoom, distanceMin, distanceMax);
            }
        }
    }

    private void LateUpdate()
    {
        if (cible == null) return;

        float yawFinal = modeActuel == ModeCamera.Derriere
            ? cible.eulerAngles.y + angleYaw
            : angleYaw;

        Quaternion rotationOrbitale = Quaternion.Euler(0f, yawFinal, 0f);
        Vector3 offsetArriere = rotationOrbitale * (Vector3.back * distanceZoom);

        float hauteurVoulue = modeActuel == ModeCamera.Derriere
            ? Mathf.Clamp(distanceZoom * 0.45f, 2.5f, 12f)
            : hauteurCamera;

        Vector3 positionVoulue = cible.position + offsetArriere + Vector3.up * hauteurVoulue;

        transform.position = Vector3.Lerp(transform.position, positionVoulue, vitesseSuivi * Time.deltaTime);

        Vector3 pointRegard = cible.position + Vector3.up * hauteurRegard;
        Quaternion rotationRegard = Quaternion.LookRotation(pointRegard - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, rotationRegard, vitesseRotation * Time.deltaTime);
    }
}