using UnityEngine;
using TMPro; 

public class GameManager : MonoBehaviour
{
    
    public static GameManager Instance { get; private set; }

    [Header("Pontuação")]
    public int pontuacao = 0;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI textoPontuacao; 

    private void Awake()
    {
        
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject); 
    }

    public void AdicionarPontos(int pontos)
    {
        pontuacao += pontos;
        AtualizarPontuacaoUI();
    }

    public void ResetarPontuacao()
    {
        pontuacao = 0;
        AtualizarPontuacaoUI();
    }

    private void AtualizarPontuacaoUI()
    {
        if (textoPontuacao != null)
        {
            textoPontuacao.text = $"Pontuação: {pontuacao}";
        }
        else
        {
            Debug.LogWarning("Texto de pontuação não atribuído no Inspector!");
        }
    }
}
