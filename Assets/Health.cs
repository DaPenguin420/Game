using UnityEngine;

public class Health : MonoBehaviour
{
    public enum BelongsTo {Player, Interactable}
    public BelongsTo thisObject;

    public PlayerUI playerUI;

    public float health;
    public float maxHealth;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (health > maxHealth)
        {
            health = maxHealth;
        }

        if (health < 0)
        {
            health = 0;
        }
    }

    public void Damage(float damage)
    {
        health -= damage;

        if (thisObject == BelongsTo.Player)
        {
            DamagePlayer(damage);
        }
      
    }

    public void DamagePlayer(float damage)
    {
        //flash blood screen based off severity of damage
        playerUI.FlashBloodScreen(damage);
    }
}
