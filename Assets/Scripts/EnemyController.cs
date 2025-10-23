using UnityEngine;
using UnityEngine.UIElements;
using 

public class EnemyController : MonoBehaviour
{
    private Transform target;
    private float enemySpeed = 5f;
    private float maxSpeed = 30f;
    private float increase = 0.1f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

       if (playerObj != null)
            {
                // ...define o Transform daquele objeto como o nosso alvo!
                target = playerObj.transform;
            }
            else
            {
                // Se não encontrou, avisa no console para sabermos o erro.
                Debug.LogError("Erro no Inimigo: Não foi possível encontrar o GameObject com a tag 'Player'!");
            }
    }

    // Update is called once per frame
    void Update()
    {
        if (target == null)
        {
            return;
        }

        transform.LookAt(target);

        if(enemySpeed < maxSpeed)
        {
            enemySpeed += increase * Time.deltaTime;
        }

        transform.Translate(Vector3.forward * enemySpeed * Time.deltaTime);
    }
}
