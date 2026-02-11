using System;
using System.Collections.Generic;
using System.Security.Cryptography;
class Program
{
    static void Main()
    {
        //#1 - LIST

        //Diferente do array, a List é uma coleção dinâmica, ou seja, seu tamanho pode crescer ou diminuir conforme a necessidade do programa.
        //Ela é parte do namespace System.Collections.Generic e oferece diversos métodos para manipulação de dados.
        //Exemplo de uso da List:

        // Criando uma lista de inteiros
        List<int> numeros = new List<int>();
        // Adicionando elementos à lista
        numeros.Add(10);
        numeros.Add(20);
        numeros.Add(30);
        // Exibindo os elementos da lista
        Console.WriteLine("Elementos na lista:");
        foreach (var numero in numeros)
        {
            Console.WriteLine(numero);
        }
        // Removendo um elemento da lista
        numeros.Remove(20);
        // Exibindo os elementos após a remoção
        Console.WriteLine("Elementos na lista após remoção:");
        foreach (var numero in numeros)
        {
            Console.WriteLine(numero);
        }

        //#2 - DICTIONARY
        //O Dictionary é uma coleção que armazena pares de chave-valor, permitindo acesso rápido aos valores com base em suas chaves.
        //Ele também faz parte do namespace System.Collections.Generic e é útil quando precisamos associar valores a chaves únicas.
        //Exemplo de uso do Dictionary:
        // Criando um dicionário com chave string e valor int
        Dictionary<string, int> pessoas = new Dictionary<string, int>();
        // Adicionando pares chave-valor ao dicionário
        pessoas.Add("Alice", 30);
        pessoas.Add("Bob", 25);
        //Dictionary garante que só existe uma chave não podendo adiciona-la novamente mesmo com value diferente.
        //Erro = idades.Add("Alice", 40);
        //Atualizando o valor associado a uma chave existente
        pessoas["Alice"] = 31;
        // Exibindo os elementos do dicionário
        Console.WriteLine("Idades no dicionário:");
        foreach (var par in pessoas)
        {
            Console.WriteLine($"{par.Key}: {par.Value}");
        }
        // Acessando um valor pelo nome (chave)
        Console.WriteLine($"Idade de Alice: {pessoas["Alice"]}");
        // Removendo um par chave-valor do dicionário
        pessoas.Remove("Bob");
        // Exibindo os elementos após a remoção
        Console.WriteLine("Idades no dicionário após remoção:");
        foreach (var par in pessoas)
        {
            Console.WriteLine($"{par.Key}: {par.Value}");
        }
        // Verificando se uma chave existe no dicionário
        if (pessoas.ContainsKey("Alice"))
        {
            Console.WriteLine("Alice está no dicionário.");
        }
        // Verificando se um valor existe no dicionário
        if (pessoas.ContainsValue(31))
        {
            Console.WriteLine("Existe alguém com 31 anos no dicionário.");
        }
        // Usando LINQ para encontrar todas as pessoas com idade maior que 28
        var maioresDe28 = pessoas.Where(kv => kv.Value > 28);
        foreach (var pessoa in maioresDe28)
        {
            Console.WriteLine($"{pessoa.Key} tem mais de 28 anos.");
        }


        //#3 - HashSet
        //O HashSet é uma coleção que armazena elementos únicos, ou seja, não permite duplicatas.
        //Ele é útil quando precisamos garantir que uma coleção não contenha elementos repetidos.
        //Exemplo de uso do HashSet:
        // Criando um HashSet de inteiros
        HashSet<string> veiculos = new HashSet<string>();
        // Adicionando elementos ao HashSet
        veiculos.Add("Marea Turbo");
        veiculos.Add("Corolla");
        veiculos.Add("Chevet");
        //Ao tentar inserir um elemento duplicado, o HashSet simplesmente ignora a adição
        veiculos.Add("Corolla");
        foreach (var veiculo in veiculos)
        {
            Console.WriteLine(veiculo);
        }
        //#4 - SortedList
        //A SortedList é uma coleção que armazena pares de chave-valor, mas mantém os elementos ordenados com base nas chaves.
        //Ela é útil quando precisamos de acesso rápido aos valores e também queremos que os elementos estejam ordenados.
        Console.WriteLine(
            "\nExemplo de uso do SortedList:");
        // Criando uma SortedList com chave string e valor int
        SortedList<string, int> produtos = new SortedList<string, int>();
        // Adicionando pares chave-valor à SortedList
        produtos.Add("Feijão", 15);
        produtos.Add("Macarrão", 10);
        produtos.Add("Arroz", 20);       

        // Exibindo os elementos da SortedList (ordenados por chave)
        foreach (var produto in produtos)
        {
            Console.WriteLine($"{produto.Key}: {produto.Value}");
        }
        Console.WriteLine();

        //#5 - SortedDictionary
        //Automaticamente ordena a lista pela key

        var listaPorID = new SortedDictionary<int, string>();
        listaPorID.Add(1908, "José");
        listaPorID.Add(1100, "Alberto");
        listaPorID.Add(102, "Gilberto");
        Console.WriteLine("Lista ordenada automaticamente pelo ##SortedDictionary");
        foreach(KeyValuePair<int,string> nome in listaPorID)
        {
            Console.WriteLine($"ID: {nome.Key} Nome:{nome.Value} ");
        }



        //#6 - SortedSet
        //Utilizando para criar uma fila prioritaria
        var pacientes = new List<Paciente> {
            new Paciente { Nome="João", Idade=65},
            new Paciente { Nome="Marcelo", Idade=32},
            new Paciente { Nome="Gabril", Idade=53}
        };

        var filaAtendimento = new GerenciarAtendimentoService();
        var atendimentoUm = new Atendimento() { Paciente = pacientes[0], DataAHoratendimento = DateTime.Now, Prioridade = EPrioridade.Baixa };
        filaAtendimento.AddAtendimento(atendimentoUm);
        var atendimentoDois = new Atendimento() { Paciente = pacientes[1], DataAHoratendimento = DateTime.Now.AddMinutes(60), Prioridade = EPrioridade.Urgente };
        filaAtendimento.AddAtendimento(atendimentoDois);
        var atendimentoTres = new Atendimento() { Paciente = pacientes[2], DataAHoratendimento = DateTime.Now.AddMinutes(40), Prioridade = EPrioridade.Media };
        filaAtendimento.AddAtendimento(atendimentoTres);
        Console.WriteLine("Processando Fila de atendimento por prioridade com #SortedSet");
        foreach (var atendimento in filaAtendimento.ObterAtendimentos())
        {
            filaAtendimento.ProcessarAtendimento();
        }

    }
    public class Paciente
    {
        public string Nome { get; set; }
        public int Idade { get; set; }
    }

    public class Atendimento
    {
        public Paciente Paciente { get; set; }
        public DateTime DataAHoratendimento { get; set; }
        public EPrioridade Prioridade { get; set; }

    }

    public enum EPrioridade
    {
        Baixa,
        Media,
        Alta,
        Urgente
    }

    public class AtendimentoComparer : IComparer<Atendimento>
    {
        public int Compare(Atendimento x, Atendimento y)
        {
            if (x.Prioridade != y.Prioridade)
            {
                return y.Prioridade.CompareTo(x.Prioridade);
            }
            return x.DataAHoratendimento.CompareTo(y.DataAHoratendimento);
        }

    }

    public class GerenciarAtendimentoService
    {
        private SortedSet<Atendimento> _filaDeAtendimentos;
        public GerenciarAtendimentoService()
        {
            _filaDeAtendimentos = new SortedSet<Atendimento>(new AtendimentoComparer());
        }
        public void AddAtendimento(Atendimento atendimento)
        {
            _filaDeAtendimentos.Add(atendimento);
        }
        public void ProcessarAtendimento()
        {
            Console.WriteLine("Processando atendimento...");
            {
                if (_filaDeAtendimentos.Count == 0)
                {
                    Console.WriteLine("Todos Atendimentos foram realizados");
                    return;
                }

                var atendimento = _filaDeAtendimentos.Min;
                Console.WriteLine($"Paciente: {atendimento.Paciente.Nome}, Prioridade: {atendimento.Prioridade}, Data e Hora: {atendimento.DataAHoratendimento}");
                _filaDeAtendimentos.Remove(atendimento);
            }
        }
        public List<Atendimento> ObterAtendimentos()
        {
            return _filaDeAtendimentos.ToList();
        }
    }
}



