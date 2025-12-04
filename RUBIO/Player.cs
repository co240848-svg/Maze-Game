using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    Rigidbody2D rigidbody2D;
    AudioSource collect;
    AudioSource open;
    private void Awake()
    {
        rigidbody2D = GetComponent<Rigidbody2D>();
        collect = GameObject.Find("Collect").GetComponent<AudioSource>();
        open = GameObject.Find("Open").GetComponent<AudioSource>();
    }

    public int collectable = 3;
    public float speed;
    Vector2 Input()
    {
        int x;
        int y;

        if (UnityEngine.Input.GetKey(KeyCode.D))
            x = 1;
        else if (UnityEngine.Input.GetKey(KeyCode.A))
            x = -1;
        else
            x = 0;

        if (UnityEngine.Input.GetKey(KeyCode.W))
            y = 1;
        else if (UnityEngine.Input.GetKey(KeyCode.S))
            y = -1;
        else
            y = 0;

        return new Vector2(x, y);
    }

    void Move()
    {
        Vector2 velocity = speed * Time.deltaTime * Input().normalized;
        rigidbody2D.MovePosition(velocity + rigidbody2D.position);
    }

    private void FixedUpdate()
    {
        Move();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.name == "Enemy")
        {
            SceneManager.LoadScene("gameover");
        }

        if(collision.name == "Collectable")
        {
            collect.Play();

            collectable--;
            if(collectable == 0)
            {
                open.Play();

                GameObject door = GameObject.Find("Door");
                door.SetActive(false);
            }

            Destroy(collision.gameObject);
        }

        if(collision.name == "Maze 2 Entrance")
        {
            SceneManager.LoadScene("Maze 2");
            PlayerPrefs.SetInt("Maze", 2);
        }

        if (collision.name == "Maze 3 Entrance")
        {
            SceneManager.LoadScene("Maze 3");
            PlayerPrefs.SetInt("Maze", 3);
        }

        if (collision.name == "Treasure")
        {
            SceneManager.LoadScene("Complete");
        }
    }
}
