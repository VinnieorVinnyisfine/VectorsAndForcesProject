using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class CustomSlingshotPlayer : MonoBehaviour
{
    [Header("References")]
    public Transform anchor;
    public PlatformData platform;
    public TextMeshProUGUI powerText;
    public TextMeshProUGUI angleText;
    public TextMeshProUGUI statusText;

    [Header("Launch Settings")]
    public float powerScale = 8f;
    public float maxDragDistance = 3f;

    [Header("Custom Physics")]
    public Vector2 gravity = new Vector2(0f, -12f);
    public float kineticFrictionMu = 0.30f;
    public float stopEpsilon = 0.05f;
    public float playerRadius = 0.5f;

    [Header("Lose Conditions")]
    public float loseY = -6f;

    private bool isDragging = false;
    private bool launched = false;
    private bool landed = false;
    private bool ended = false;

    private Vector2 velocity = Vector2.zero;
    private Vector2 prevPos;
    private Vector2 curPos;

    private void Start()
    {
        curPos = transform.position;
        prevPos = curPos;

        if (statusText != null) statusText.text = "Drag to aim, release to launch";
        UpdateHUD(0f, 0f);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            return;
        }
        if (ended) return;
        HandleDragInput();
        if (launched && !isDragging)
        {
            SimulateCustomPhysics(Time.deltaTime);
            CheckWinLose();
        }
    }
    private void HandleDragInput()
    {
        if (launched) return;
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            float distToPlayer = Vector2.Distance(mouseWorld, curPos);
            if (distToPlayer <= 1.0f)
            {
                isDragging = true;
                if (statusText != null) statusText.text = "Release to launch";
            }
        }
        if (isDragging && Input.GetMouseButton(0))
        {
            Vector2 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector2 dragVector = mouseWorld - (Vector2)anchor.position;

            if (dragVector.magnitude > maxDragDistance)
                dragVector = dragVector.normalized * maxDragDistance;
            curPos = (Vector2)anchor.position + dragVector;
            transform.position = curPos;
            float power = dragVector.magnitude * powerScale;
            Vector2 launchDir = ((Vector2)anchor.position - curPos).normalized;
            float angleDeg = Mathf.Atan2(launchDir.y, launchDir.x) * Mathf.Rad2Deg;
            UpdateHUD(power, angleDeg);
        }
        if (isDragging && Input.GetMouseButtonUp(0))
        {
            isDragging = false;
            Vector2 launchDir = ((Vector2)anchor.position - curPos);
            float dragDist = Mathf.Clamp(launchDir.magnitude, 0f, maxDragDistance);
            Vector2 dir = launchDir.normalized;
            float power = dragDist * powerScale;
            velocity = dir * power;
            launched = true;
            prevPos = curPos;
            if (statusText != null) statusText.text = "Flying...";
        }
    }
    private void SimulateCustomPhysics(float dt)
    {
        prevPos = curPos;
        if (!landed)
        {
            velocity += gravity * dt;
        }
        curPos += velocity * dt;
        transform.position = curPos;
        if (!landed)
        {
            TryLandingOnPlatform();
        }
        else
        {
            ApplyFriction(dt);
        }
    }
    private void TryLandingOnPlatform()
    {
        float platformY = platform.surfaceY;
        float halfW = platform.platformWidth * 0.5f;
        float px = platform.transform.position.x;
        bool crossedSurface =
            (prevPos.y - playerRadius > platformY) &&
            (curPos.y - playerRadius <= platformY);
        bool withinX =
            (curPos.x >= px - halfW) &&
            (curPos.x <= px + halfW);
        if (crossedSurface && withinX)
        {
            curPos = new Vector2(curPos.x, platformY + playerRadius);
            transform.position = curPos;
            velocity = new Vector2(velocity.x, 0f);
            landed = true;
            if (statusText != null)
                statusText.text = "Landed! Friction slowing you down...";
        }
    }
    private void ApplyFriction(float dt)
    {
        float normal = Mathf.Abs(gravity.y);
        float frictionAcc = kineticFrictionMu * normal;
        if (Mathf.Abs(velocity.x) <= stopEpsilon)
        {
            velocity = new Vector2(0f, 0f);
            return;
        }
        if (velocity.x > 0f)
            velocity.x -= frictionAcc * dt;
        else if (velocity.x < 0f)
            velocity.x += frictionAcc * dt;
        if (Mathf.Abs(velocity.x) < stopEpsilon)
            velocity.x = 0f;
    }
    private void CheckWinLose()
    {
        float halfW = platform.platformWidth * 0.5f;
        float px = platform.transform.position.x;
        bool onPlatform =
            (curPos.x >= px - halfW) &&
            (curPos.x <= px + halfW);

        if (!landed && curPos.y < loseY)
        {
            if (statusText != null) statusText.text = "MISSED! YOU LOSE";
            ended = true;
            return;
        }
        if (landed && !onPlatform)
        {
            if (statusText != null) statusText.text = "FELL OFF! YOU LOSE";
            ended = true;
            return;
        }
        if (landed && onPlatform && Mathf.Abs(velocity.x) <= stopEpsilon)
        {
            if (statusText != null) statusText.text = "MISSION COMPLETED!";
            ended = true;
        }
    }
    private void UpdateHUD(float power, float angleDeg)
    {
        if (powerText != null) powerText.text = $"Power: {power:0}";
        if (angleText != null) angleText.text = $"Angle: {angleDeg:0}";
    }
}