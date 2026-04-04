using UnityEngine;

public class GameManager : MonoBehaviour
{
    // A instância estática permite que qualquer outro script do jogo 
    // acesse o GameManager escrevendo apenas "GameManager.instance"
    public static GameManager instance;

    private void Awake()
    {
        // 1. CHECAGEM DE CLONES (O mais importante!)
        // Se já existe uma instância do GameManager rodando, e ela não é esta, destrua esta cópia!
        if (instance != null && instance != this)
        {
            Debug.Log("Clone do GameManager destruído!");
            Destroy(this.gameObject);
            return; // Para a execução do código aqui
        }

        // 2. NOMEAÇÃO DO REI
        // Se não existia nenhum GameManager, este passa a ser o oficial
        instance = this;

        // 3. IMORTALIDADE
        // Impede que a Unity destrua este objeto quando o jogador mudar de cena (ex: carregar o Menu ou reiniciar a fase)
        DontDestroyOnLoad(this.gameObject);
    }

    // --- Coloque aqui as variáveis que você quer salvar entre as cenas ---
    // Exemplo:
    // public int currentScore = 0;
    // public bool hasFinishedTutorial = false;
}