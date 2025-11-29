using UnityEngine;

public class VillageHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public AudioClip damageSound;

    public int currentHealth;

    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        if (audioSource != null && damageSound != null)
        {
            audioSource.PlayOneShot(damageSound);
        }

        if (currentHealth <= 0)
        {
            Defeat();
        }
    }

    void Defeat()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("DefeatScene");
    }
}