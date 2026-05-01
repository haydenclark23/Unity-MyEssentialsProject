using UnityEngine;

public class Collectible : MonoBehaviour
{
    public float rotationSpeed;
    public GameObject onCollectEffect;
    [SerializeField] AudioClip itemPickupSoundClip;
    AudioSource audioSource;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, rotationSpeed, 0);
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            // Instantiate the particle effect
            Instantiate(onCollectEffect, transform.position, transform.rotation);

            // Play the sound effect
            AudioSource.PlayClipAtPoint(itemPickupSoundClip, transform.position);

            // Destroy the collectible
            Destroy(gameObject);
        }
    }
}
