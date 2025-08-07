using Atividade_OO;

internal class Program
{
    private static void Main()
    {
        var livro1 = new Livro()
        {
            Titulo = "Livro1",
            Autor = "Autor 1",
            Editora = "Editora 1",
            AnoLancamento = 1954
        };

        var livro2 = new Livro()
        {
            Titulo = "Livro2",
            Autor = "Autor 2",
            Editora = "Editora 2",
            AnoLancamento = 1918
        };

        var livro3 = new Livro()
        {
            Titulo = "Livro3",
            Autor = "Autor 3",
            Editora = "Editora 3",
            AnoLancamento = 2000
        };

        Console.WriteLine($"Livro 1: {livro1.Titulo}, Autor1: {livro1.Autor}, Editora1: {livro1.Editora}, Ano de Lançamento 1: {livro1.AnoLancamento}");
        Console.WriteLine($"Livro 2: {livro1.Titulo}, Autor2: {livro2.Autor}, Editora2: {livro2.Editora}, Ano de Lançamento 2: {livro2.AnoLancamento}");
        Console.WriteLine($"Livro 3: {livro3.Titulo}, Autor3: {livro3.Autor}, Editora3: {livro3.Editora}, Ano de Lançamento 3: {livro3.AnoLancamento}");

        var aluno1 = new Aluno()
        {
            RM = 6970,
            Nome = "Otavio",
            Nascimento = new DateTime(2008, 5, 15),
            Email = "bolsonarogamer@gmail.com",
        };

        var aluno2 = new Aluno()
        {
            RM = 7770,
            Nome = "Carlos",
            Nascimento = new DateTime(2008, 4, 21),
            Email = "",
        };

        var aluno3 = new Aluno()
        {
            RM = 6470,
            Nome = "Eduardo",
            Nascimento = new DateTime(2009, 6, 20),
            Email = "",
        };
        Console.WriteLine($"RM: {aluno1.RM}, Nome do aluno1: {aluno1.Nome}, Nascimento: {aluno1.Nascimento:dd/MM/yyyy}, Email do aluno1: {aluno1.Email}");
        Console.WriteLine($"RM: {aluno2.RM}, Nome do aluno2: {aluno2.Nome}, Nascimento: {aluno2.Nascimento:dd/MM/yyyy}, Email do aluno2: {aluno2.Email}");
        Console.WriteLine($"RM: {aluno3.RM}, Nome do aluno3: {aluno3.Nome}, Nascimento: {aluno3.Nascimento:dd/MM/yyyy}, Email do aluno3: {aluno3.Email}");

        var produto1 = new Produto()
        {
            Codigo = 7069,
            Nome = "Coca-Cola",
            Preco = 8.90m,
            Estoque = 5,
        };

        var produto2 = new Produto()
        {
            Codigo = 8888,
            Nome = "Molho de tomate",
            Preco = 2.90m,
            Estoque = 8,
        };

        var produto3 = new Produto()
        {
            Codigo = 7930,
            Nome = "Doritos",
            Preco = 12.90m,
            Estoque = 9,
        };

        Console.WriteLine($"Codigo: {produto1.Codigo}, Nome do produto: {produto1.Nome}, Preço: {produto1.Preco}, Estoque: {produto1.Estoque}, Total em estoque: R${produto1.ValorEstoque():0.00}");

        Console.WriteLine($"Codigo: {produto2.Codigo}, Nome do produto: {produto2.Nome}, Preço: {produto2.Preco}, Estoque: {produto2.Estoque}, Total em estoque: R${produto2.ValorEstoque():0.00}");

        Console.WriteLine($"Codigo: {produto3.Codigo}, Nome do produto: {produto3.Nome}, Preço: {produto3.Preco}, Estoque: {produto3.Estoque}, Total em estoque: R${produto3.ValorEstoque():0.00}");

        var carro1 = new Carro
        {
            Marca = "Fiat",
            Modelo = "Toro",
            Velocidade = 00
        };

        Console.WriteLine($"\nMarca: {carro1.Marca}");
        Console.WriteLine($"\nModelo: {carro1.Modelo}");
        Console.WriteLine($"\nVelocidade: {carro1.Velocidade}");
        Console.WriteLine($"\nVelocidade atual: {carro1.Acelerar(10)}Km/h");
        Console.WriteLine($"\nVelocidade atual: {carro1.Acelerar(20)}Km/h");
        Console.WriteLine($"\nVelocidade atual: {carro1.Desacelerar(15)}Km/h");

        var f1 = new Funcionario("Ana", 25, "Analista");
        var f2 = new Funcionario("Bruno", 30, "Desenvolvedor");
        var f3 = new Funcionario("Carla", 40, "Gerente");

        f1.Exibir();
        f2.Exibir();
        f3.Exibir();

        // Envelhecendo cada um
        f1.Envelhecer(2);
        f2.Envelhecer(5);
        f3.Envelhecer(1);

        var gato = new Gato();
        var porco = new Porco();
        var capivara = new Capivara();

        gato.Exibir();
        gato.EmitirSom();

        porco.Exibir();
        porco.EmitirSom();

        capivara.Exibir();
        capivara.EmitirSom();

        Console.WriteLine("\n------------------");

        ContaGenerica conta1 = new ContaGenerica("Banco do Brasil", "001", "12345-6", 1000);
        ContaGenerica conta2 = new ContaGenerica("Caixa Econômica", "002", "65432-1", 500);
        ContaGenerica conta3 = new ContaGenerica("Santander", "003", "78901-2", 1500);
        ContaCorrente conta4 = new ContaCorrente("Banco do Batata", "010", "6970-4", 900, 1000);
        conta1.Exibir();
        conta1.Depositar(200);
        conta1.Sacar(300);
        Console.WriteLine($"Saldo após saque: {conta1.Saldo:C}");

        Console.WriteLine("--------------------------------------------------");

        conta2.Exibir();
        conta2.Depositar(100);
        conta2.Sacar(600);
        Console.WriteLine($"Saldo após saque: {conta2.Saldo:C}");

        Console.WriteLine("--------------------------------------------------");

        conta3.Exibir();
        conta3.Depositar(300);
        conta3.Sacar(1000);
        Console.WriteLine($"Saldo após saque: {conta3.Saldo:C}");
        Console.WriteLine("--------------------------------------------------");

        conta4.Exibir();
        conta4.Depositar(900);
        conta4.Sacar(1900);
        Console.WriteLine($"Saldo após saque: {conta4.Saldo:C}");

        Console.WriteLine("--------------------------------------------------");
        //Personagem Batata = new Personagem("Nome"{ Nome }, "Beta", "99", 100, 50, 90, 100);
        Personagens personagem1 = new Personagens("Arthas", "Guerreiro", 5, 18, 10, 6, 120);
        Personagens personagem2 = new Personagens("Lyra", "Arqueira", 4, 12, 18, 8, 90);
        Personagens personagem3 = new Personagens("Kael", "Mago", 6, 6, 9, 20, 80);

        personagem1.ExibirStatus();
        Console.WriteLine("---------------------------------");
        personagem2.ExibirStatus();
        Console.WriteLine("---------------------------------");
        personagem3.ExibirStatus();
    }
}
