string msgBoasVindasTxt = File.ReadAllText("art.txt");

// Mock Data
// List<string> listaDasBandas = new List<string> { "Linking Park", "U2", "Avioes do Forro" };

Dictionary<string, List<decimal>> bandasRegistradas = new Dictionary<string, List<decimal>>();
bandasRegistradas.Add("Linkin Park", new List<decimal> { 10.0m, 6.2m, 7.5m });
bandasRegistradas.Add("The Beatles", new List<decimal>());

void ExibirMsgBoasVindas()
{
    Console.WriteLine("\n");
    Console.WriteLine(msgBoasVindasTxt);
    Console.WriteLine("\nBoas Vindas ao Sistema ScreenSound");
}

void ExibirTituloOpcao(string Titulo)
{
    string asteristicos = string.Empty.PadLeft(Titulo.Length, '*');
    Console.WriteLine(asteristicos);
    Console.WriteLine(Titulo);
    Console.WriteLine(asteristicos + "\n");
}

void RegistrarBandas()
{
    Console.Clear();
    ExibirTituloOpcao("Registrar Bandas");
    Console.Write("Digite o nome da Banda: ");

    string nomeDaBanda = Console.ReadLine()!;
    Console.WriteLine($"A Banda '{nomeDaBanda}' foi registrada com sucesso.");
    bandasRegistradas.Add(nomeDaBanda, new List<decimal>());
    Thread.Sleep(2000);
    Console.Clear();

    ExibirMenu();
}

void ListarBandas()
{
    Console.Clear();
    Console.WriteLine("\n");
    ExibirTituloOpcao("Listando Bandas");

    foreach (var banda in bandasRegistradas.Keys)
    {
        Console.WriteLine($"Banda: {banda}");
    }

    Console.WriteLine("\nDigite ESC para retornar ao menu Inicial.");
    Console.ReadKey();
    Console.Clear();
    ExibirMenu();
}

void AvaliarBanda()
{
    Console.Clear();
    ExibirTituloOpcao("Avaliar Banda");

    Console.Write("Digite o nome da Banda que deseja avaliar: ");
    string nomeDaBanda = Console.ReadLine()!;

    if (bandasRegistradas.ContainsKey(nomeDaBanda))
    {
        Console.Write($"Qual a nota atribuida a Banda {nomeDaBanda}: ");
        decimal nota = decimal.Parse(Console.ReadLine());
        bandasRegistradas[nomeDaBanda].Add(nota);
        Console.WriteLine("Processando informacao...");
        Thread.Sleep(2000);
        Console.Clear();
        ExibirMenu();
    }
    else
    {
        Console.WriteLine($"A Banda '{nomeDaBanda}' nao encontrada no banco de dados!");
        Console.WriteLine("\nDigite ESC para retornar ao menu Inicial.");
        Console.ReadKey();
        Console.Clear();
        ExibirMenu();
    }
}

void AvaliarMediaBanda()
{
    Console.Clear();
    ExibirTituloOpcao("Avaliar Media da Banda");

    Console.Write("Digite o nome da Banda que deseja verificar a media de notas: ");
    string nomeDaBanda = Console.ReadLine()!;

    if (bandasRegistradas.ContainsKey(nomeDaBanda))
    {
        if (bandasRegistradas[nomeDaBanda].Any())
        {
            List<decimal> notasDaBanda = bandasRegistradas[nomeDaBanda];
            Console.WriteLine("Processando...");
            Thread.Sleep(2000);
            Console.Clear();
            Console.WriteLine($"A media da Banda: {nomeDaBanda} - {notasDaBanda.Average()}");
            Thread.Sleep(2000);
            ExibirMenu();
            Console.Clear();
        }
        else
        {
            Console.WriteLine($"A Banda '{nomeDaBanda}' nao possui avaliacoes.");
            Console.WriteLine("\nDigite ESC para retornar ao menu Inicial.");
            Console.ReadKey();
            Console.Clear();
            ExibirMenu();
        }
    }
    else
    {
        Console.WriteLine($"A Banda '{nomeDaBanda}' nao encontrada no banco de dados!");
        Console.WriteLine("\nDigite ESC para retornar ao menu Inicial.");
        Console.ReadKey();
        Console.Clear();
        ExibirMenu();
    }
}

void ExibirMenu()
{
    ExibirMsgBoasVindas();
    Console.WriteLine("\n");
    Console.WriteLine("1 - Registrar uma Banda");
    Console.WriteLine("2 - Listar Bandas cadastradas");
    Console.WriteLine("3 - Avaliar uma Banda");
    Console.WriteLine("4 - Exibir avaliacao das Bandas");
    Console.WriteLine("5 - Sair");

    Console.Write("\nDigite sua opcao: ");
    int opcao = int.Parse(Console.ReadLine()!);

    switch (opcao)
    {
        case 1:
            RegistrarBandas();
            break;
        case 2:
            ListarBandas();
            break;
        case 3:
            AvaliarBanda();
            break;
        case 4:
            AvaliarMediaBanda();
            break;
        case 5:
            Console.Clear();
            Console.WriteLine("Saindo do Sistema! Ate mais... :D");
            break;
        default:
            Console.WriteLine("Opcao Invalida. Por favor inserir um valor esperado.");
            break;
    }
}

ExibirMenu();