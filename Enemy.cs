using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour {

    public float speed = 1f;

    public List<Transform> paths = new List<Transform>();
    private int currentPath = 0;
    public bool reversePath;

    void Update()
    {
        if (paths.Count == 0)
            return;

        Destination();
    }

    void FixedUpdate()
    {
        if (paths.Count == 0)
            return;

        MoveTowards(paths[currentPath].position);
    }

    void Destination()
    {
        if (Vector2.Distance(transform.position, paths[currentPath].position) < 0.05f)
        {
            if (currentPath == paths.Count - 1)
                reversePath = true;

            if (currentPath == 0)
                reversePath = false;

            if (!reversePath)
                currentPath++;
            else
                currentPath--;
        }
    }

    Vector2 moveVelocity = Vector2.zero;
    void MoveTowards(Vector2 destination)
    {
        transform.position = Vector2.SmoothDamp(transform.position, destination,ref moveVelocity, speed * Time.deltaTime, 5f);
    }
}
