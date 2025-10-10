using UnityEngine;

public class ItemColetavel : MonoBehaviour
{
    [SerializeField] private int pontos = 10; 

    private void OnTriggerEnter(Collider other)
    {
        
        if (other.CompareTag("Player"))
        {
            
            if (GameManager.Instance != null)
            {
                GameManager.Instance.AdicionarPontos(pontos);
            }
            else
            {
                Debug.LogWarning("GameManager não encontrado na cena!");
            }

            
            Destroy(gameObject);

            
        }
    }
}
