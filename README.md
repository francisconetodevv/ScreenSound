# ScreenSound

Sistema simples de cadastro e avaliação de bandas desenvolvido em C#.

## Descrição

O ScreenSound é um aplicativo de console que permite:

- Registrar bandas
- Listar bandas cadastradas
- Avaliar bandas com notas numéricas
- Calcular a média de avaliações de cada banda

O projeto usa C# 14 com `top-level statements` e .NET 10.

## Como executar

1. Abra o terminal na pasta do projeto:

```bash
cd "/home/francisco/Francisco/Dev/C-Sharp/22. ScreenSound"
```

2. Execute o projeto:

```bash
dotnet run
```

## Uso

No menu principal, digite o número da opção desejada:

1. Registrar uma banda
2. Listar bandas cadastradas
3. Avaliar uma banda
4. Exibir média de avaliações de uma banda
5. Sair

## Observações

- O arquivo `art.txt` é usado para exibir a mensagem de boas-vindas.
- As bandas e avaliações são mantidas em memória durante a execução do programa. Ao encerrar a aplicação, os dados são perdidos.
