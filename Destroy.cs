using UnityEngine;

public class Destroy : MonoBehaviour
{
    // Start вызываетс€ один раз при запуске игры
    void Start()
    {
        // ”ничтожаем игровой объект, к которому прикреплен этот скрипт
        Destroy(gameObject);
    }
}
