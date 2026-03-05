using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathZone : MonoBehaviour
{
    void Update()
    {
        if (transform.position.y < -3f)
            SceneManager.LoadScene(0);
    }
}
