using UnityEngine;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour
{

    public float maxHealth = 100f;
    private float currentHealth;

    public Slider healthSlider;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        currentHealth = maxHealth;

        if (healthSlider != null)
        {

            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;

        }

    }

    public void TakeDamage(float amount)
    {

        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        UpdateHealthUI();

        if (currentHealth <=0)
        {

            Die();

        }

    }

    void UpdateHealthUI()
    {

        if (healthSlider != null)
        {

            healthSlider.value = currentHealth;

        }

    }

    void Die()
    {

        Destroy(gameObject);

    }

    // Update is called once per frame
    void Update()
    {
        


    }

}
