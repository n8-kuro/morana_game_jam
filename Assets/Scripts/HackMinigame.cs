using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HackMinigame : MonoBehaviour
{
    [Header("UI links")]
    public GameObject hackPanel;
    public RectTransform arena;
    public RectTransform playerShip;
    public RectTransform coreTarget;

    [Header("balance config")]
    public float playerSpeed = 380f;
    public float bulletSpeed = 700f;
    public float fireCooldown = 0.14f;
    public int coreMaxHp = 10;
    public float enemyFireInterval = 1.5f;
    public float enemyBulletSpeed = 160f;

    [Header("link with game")]
    public PlayerMovement playerMovement;

    [Header("minigame audio")]
    public AudioSource sfxSource;
    public AudioClip shootClip;
    public AudioClip winHackClip;

    private TotemItem activeTotem;
    private int currentCoreHp;
    private float fireTimer;
    private float enemyFireTimer;
    private bool isPlaying;
    private Image coreImage;

    private readonly List<RectTransform> playerBullets = new();
    private readonly List<(RectTransform rect, Vector2 dir)> enemyBullets = new();

    private void Start()
    {
        if (hackPanel != null) hackPanel.SetActive(false);
        if (coreTarget != null) coreImage = coreTarget.GetComponent<Image>();
    }

    public void StartHack(TotemItem totem)
    {
        if (isPlaying) return;

        activeTotem = totem;
        isPlaying = true;
        currentCoreHp = coreMaxHp;
        fireTimer = 0f;
        enemyFireTimer = 0.8f;

        if (hackPanel != null) hackPanel.SetActive(true);
        if (playerShip != null) playerShip.anchoredPosition = new Vector2(0f, -210f);
        if (coreTarget != null)
        {
            coreTarget.anchoredPosition = Vector2.zero;
            coreTarget.localScale = Vector3.one;
        }
        if (coreImage != null) coreImage.color = new Color(0.1f, 0.2f, 0.55f);

        ClearBullets();

        if (playerMovement != null) playerMovement.enabled = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void Update()
    {
        if (!isPlaying) return;

        MovePlayer();
        HandleShooting();
        HandleEnemyAttack();
        UpdateBullets();
    }

    private void MovePlayer()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");
        Vector2 move = new Vector2(x, y).normalized;

        Vector2 pos = playerShip.anchoredPosition + move * playerSpeed * Time.deltaTime;
        float halfW = arena.rect.width * 0.5f - 20f;
        float halfH = arena.rect.height * 0.5f - 20f;
        pos.x = Mathf.Clamp(pos.x, -halfW, halfW);
        pos.y = Mathf.Clamp(pos.y, -halfH, halfH);
        playerShip.anchoredPosition = pos;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            arena, Input.mousePosition, null, out Vector2 mouseLocal);
        Vector2 lookDir = mouseLocal - pos;
        if (lookDir.sqrMagnitude > 1f)
        {
            float angle = Mathf.Atan2(lookDir.y, lookDir.x) * Mathf.Rad2Deg - 90f;
            playerShip.localRotation = Quaternion.Euler(0f, 0f, angle);
        }
    }

    private void HandleShooting()
    {
        fireTimer -= Time.deltaTime;
        if ((Input.GetMouseButton(0) || Input.GetKey(KeyCode.Space)) && fireTimer <= 0f)
        {
            if (sfxSource != null && shootClip != null) sfxSource.PlayOneShot(shootClip, 0.4f);
            fireTimer = fireCooldown;
            RectTransform bullet = CreateDot("PlayerBullet", new Vector2(10f, 18f), Color.white);
            bullet.anchoredPosition = playerShip.anchoredPosition;
            bullet.localRotation = playerShip.localRotation;
            playerBullets.Add(bullet);
        }
    }

    private void HandleEnemyAttack()
    {
        enemyFireTimer -= Time.deltaTime;
        if (enemyFireTimer > 0f) return;

        enemyFireTimer = enemyFireInterval;
        int count = 6;
        float offsetAngle = Time.time * 45f;
        for (int i = 0; i < count; i++)
        {
            float deg = offsetAngle + (360f / count) * i;
            float rad = deg * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));

            RectTransform eb = CreateDot("EnemyBullet", new Vector2(16f, 16f), new Color(1f, 0.25f, 0.25f));
            eb.anchoredPosition = coreTarget.anchoredPosition;
            enemyBullets.Add((eb, dir));
        }
    }

    private void UpdateBullets()
    {
        float halfW = arena.rect.width * 0.5f;
        float halfH = arena.rect.height * 0.5f;

        for (int i = playerBullets.Count - 1; i >= 0; i--)
        {
            RectTransform b = playerBullets[i];
            b.anchoredPosition += (Vector2)b.up * bulletSpeed * Time.deltaTime;

            if (Mathf.Abs(b.anchoredPosition.x) > halfW || Mathf.Abs(b.anchoredPosition.y) > halfH)
            {
                Destroy(b.gameObject);
                playerBullets.RemoveAt(i);
                continue;
            }

            if (Vector2.Distance(b.anchoredPosition, coreTarget.anchoredPosition) < 38f)
            {
                Destroy(b.gameObject);
                playerBullets.RemoveAt(i);
                currentCoreHp--;

                float ratio = Mathf.Clamp01((float)currentCoreHp / coreMaxHp);
                coreTarget.localScale = Vector3.one * Mathf.Lerp(0.55f, 1f, ratio);
                if (coreImage != null)
                    coreImage.color = Color.Lerp(Color.white, new Color(0.1f, 0.2f, 0.55f), ratio);

                if (currentCoreHp <= 0)
                {
                    FinishHack(true);
                    return;
                }
            }
        }

        for (int i = enemyBullets.Count - 1; i >= 0; i--)
        {
            var (eb, dir) = enemyBullets[i];
            eb.anchoredPosition += dir * enemyBulletSpeed * Time.deltaTime;

            if (Mathf.Abs(eb.anchoredPosition.x) > halfW || Mathf.Abs(eb.anchoredPosition.y) > halfH)
            {
                Destroy(eb.gameObject);
                enemyBullets.RemoveAt(i);
                continue;
            }

            if (Vector2.Distance(eb.anchoredPosition, playerShip.anchoredPosition) < 16f)
            {
                FinishHack(false);
                return;
            }
        }
    }

    private void FinishHack(bool success)
    {
        isPlaying = false;
        ClearBullets();
        if (hackPanel != null) hackPanel.SetActive(false);

        if (playerMovement != null) playerMovement.enabled = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (success && activeTotem != null)
        {
            if (sfxSource != null && winHackClip != null) sfxSource.PlayOneShot(winHackClip, 0.8f);
            activeTotem.CompletePurification();
        }
        activeTotem = null;
    }

    private void ClearBullets()
    {
        foreach (var b in playerBullets) if (b != null) Destroy(b.gameObject);
        playerBullets.Clear();
        foreach (var (eb, _) in enemyBullets) if (eb != null) Destroy(eb.gameObject);
        enemyBullets.Clear();
    }

    private RectTransform CreateDot(string objName, Vector2 size, Color color)
    {
        var go = new GameObject(objName, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(arena, false);
        var img = go.GetComponent<Image>();
        img.color = color;
        var rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = size;
        return rt;
    }
}
