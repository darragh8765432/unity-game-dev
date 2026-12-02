using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public float health = 100f;
    public Scrollbar HealthScroll;
    public GameObject endScreen;

    private GameObject endScreenInstance;
    private bool isDead;

    private void Start()
    {
        Canvas canvas = HealthScroll != null
            ? HealthScroll.GetComponentInParent<Canvas>()
            : FindObjectOfType<Canvas>();

        if (endScreen != null)
        {
            endScreenInstance = canvas != null
                ? Instantiate(endScreen, canvas.transform, false)
                : Instantiate(endScreen);
            endScreenInstance.SetActive(false);
            endScreenInstance.transform.SetAsLastSibling();
        }

        UpdateHealthBar();

        if (health <= 0f)
        {
            EndGame();
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead || damage <= 0)
        {
            return;
        }

        health = Mathf.Max(0f, health - damage);
        UpdateHealthBar();

        if (health <= 0f)
        {
            EndGame();
        }
    }

    private void UpdateHealthBar()
    {
        if (HealthScroll != null)
        {
            HealthScroll.size = Mathf.Clamp01(health / 100f);
        }
    }

    private void EndGame()
    {
        isDead = true;

        if (endScreenInstance != null)
        {
            endScreenInstance.SetActive(true);
        }
        else
        {
            Debug.LogWarning("Player died, but no end-screen prefab is assigned.", this);
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
    }
}
