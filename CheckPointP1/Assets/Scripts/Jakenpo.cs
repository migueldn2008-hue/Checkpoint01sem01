using UnityEngine;

public class Jakenpo : MonoBehaviour
{
    [SerializeField] int jogador;
    int computador;
    int pedra = 1;
    int papel = 2;
    int tesoura = 3;
    [SerializeField] int pontuacao_computador;
    [SerializeField] int pontuacao_jogador;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        print("Bem vindo/a ao jogo de Jakenpo!!");
        print("Escolha entre as 3 opções para jogar, Pedra (1), Papel (2) ou Tesoura(3)!!");
        print("Sempre que você ganhar no jogo, você ganharà 1 ponto, complete 3 pontos para ganhar o jogo!!");

    }

    // Update is called once per frame
    void Update()
    {
        

        if (Input.anyKeyDown)
        {
            computador = Random.Range(1, 4);
            print("Seu oponente escolheu: " + computador);

            
            

            

            if (jogador == pedra)
            {
                
                if (jogador == pedra & computador == papel)
                {
                    pontuacao_computador += 1;

                    print("Jogador perdeu, computador ganhou: " + pontuacao_computador);
                }
                else if (jogador == pedra & computador == tesoura)
                {
                    pontuacao_jogador += 1;

                    print("Jogador ganhou, ganhou " + pontuacao_jogador + " pontos");
                }
                else
                {
                    print("Empate");
                }
            }
            else if (jogador == papel)
            {
                
                if (jogador == papel & computador == pedra)
                {
                    pontuacao_jogador += 1;

                    print("Jogador ganhou, ganhou " + pontuacao_jogador + " pontos");
                }
                else if (jogador == papel & computador == tesoura)
                {
                    pontuacao_computador += 1;

                    print("Jogador perdeu, computador ganhou: " + pontuacao_computador);
                }
                else
                {
                    print("Empate");
                }
            }
            else if (jogador == tesoura)
            {
                
                if (jogador == tesoura & computador == papel)
                {
                    pontuacao_jogador += 1;

                    print("Jogador ganhou, ganhou " + pontuacao_jogador + " pontos");
                }
                else if (jogador == tesoura & computador == pedra)
                {
                    pontuacao_computador += 1;

                    print("Jogador perdeu, computador ganhou: " + pontuacao_computador);
                }
                else
                {
                    print("Empate");
                }
            }
            else
            {
                print("Escolha uma opção!!");
            }

            if (pontuacao_jogador == 3)
            {
                print("Meus Parabêns, você ganhou o jogo!!");
            }
            else if (pontuacao_jogador == 3)
            {
                print("perdeu");
            }
        }  
    }
}

