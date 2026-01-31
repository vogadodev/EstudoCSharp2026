using System;
using System.Collections.Generic;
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
        Dictionary<string, int> idades = new Dictionary<string, int>();
        // Adicionando pares chave-valor ao dicionário
        idades.Add("Alice", 30);
        idades.Add("Bob", 25);
        //Dictionary garante que só existe uma chave não podendo adiciona-la novamente mesmo com value diferente.
        //Erro = idades.Add("Alice", 40);
        //Atualizando o valor associado a uma chave existente
        idades["Alice"] = 31;
        // Exibindo os elementos do dicionário
        Console.WriteLine("Idades no dicionário:");
        foreach (var par in idades)
        {
            Console.WriteLine($"{par.Key}: {par.Value}");
        }
        // Acessando um valor pelo nome (chave)
        Console.WriteLine($"Idade de Alice: {idades["Alice"]}");
        // Removendo um par chave-valor do dicionário
        idades.Remove("Bob");
        // Exibindo os elementos após a remoção
        Console.WriteLine("Idades no dicionário após remoção:");
        foreach (var par in idades)
        {
            Console.WriteLine($"{par.Key}: {par.Value}");
        }
        // Verificando se uma chave existe no dicionário
        if (idades.ContainsKey("Alice"))
        {
            Console.WriteLine("Alice está no dicionário.");
        }
        // Usando LINQ para encontrar todas as pessoas com idade maior que 28
        var maioresDe28 = idades.Where(kv => kv.Value > 28);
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
        veiculos.Add("Corola");
        foreach (var veiculo in veiculos)
        {
            Console.WriteLine(veiculo);
        }

    }
}



