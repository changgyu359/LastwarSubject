using UnityEngine;

public class InputManager : MonoBehaviour
{
    [SerializeField]
    private Players player;
    [SerializeField]
    private float m_speed;

    private float xRange = 6.5f;

    private void Update()
    {
        float moveX = Input.GetAxisRaw("Horizontal");

        
        player.transform.Translate(Vector3.right*moveX * m_speed * Time.deltaTime);

        float clampedX = Mathf.Clamp(player.transform.position.x, -xRange, xRange);

        
        player.transform.position = new Vector3(clampedX, player.transform.position.y, player.transform.position.z);


        if (Input.GetKey(KeyCode.Space))
        {
            player.AllShoot();
        }

        if (Input.GetKeyDown(KeyCode.Q))
            player.GetCharacter();

    }
}
