using UnityEngine;
using UnityEngine.InputSystem; // Added for Unity 6

public class ashelyscript : MonoBehaviour
{
    public GameObject duck;
    public float cooldown = 10f;
    private float timer = 0f;

    void Update()
    {
        timer -= Time.deltaTime;

        // Uses Unity 6's Keyboard check instead of Input.GetKeyDown
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame && timer <= 0f)
        {
            for (int i = 0; i < 2; i++)
            {
                var temp = Instantiate(duck, transform);
                temp.transform.position = transform.position + Random.insideUnitSphere * 0.5f;

                var renderer = temp.GetComponentInChildren<MeshRenderer>();
                if (renderer != null)
                {
                    renderer.material.color = new Color(Random.value, Random.value, Random.value);
                }

                Destroy(temp, 5f);
            }

            timer = cooldown;
        }
    }
}
