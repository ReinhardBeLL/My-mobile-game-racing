using UnityEngine;

public class ScriptAI : MonoBehaviour
{
     public CarControlScript car;        // сюда укажем скрипт машины
    public float engineValue = 1f;      // сколько жать газ (-1..1)
    public float maxSteer = 1f;         // макс. поворот руля (-1..1)
    public float steerChangeInterval = 2f; // как часто менять направление

    float currentSteer = 0f;
    float timer = 0f;

    void Start()
    {
        // Если не указали вручную — попробуем найти CarControlScript на этом же объекте
        if (car == null)
            car = GetComponent<CarControlScript>();

        timer = steerChangeInterval;
    }

    void Update()
    {
        // Таймер, который раз в какое-то время меняет направление руля
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            timer = steerChangeInterval;

            // Случайный поворот от -maxSteer до +maxSteer
            currentSteer = Random.Range(-maxSteer, maxSteer);
        }
    }

    void FixedUpdate()
    {
        if (car == null) return;

        car.mobileEngine = engineValue; // всегда жмём газ
        car.mobileSteer = currentSteer; // используем случайный поворот
        car.mobileBrake = false;        // ИИ не тормозит, только носится
    }
}
