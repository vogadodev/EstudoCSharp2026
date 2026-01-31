//LINQ linguagem integrada de consulta (Language Integrated Query) é uma poderosa funcionalidade do C# que permite consultar coleções de dados de maneira concisa e expressiva. Com LINQ, você pode realizar operações como filtragem, ordenação, agrupamento e projeção em coleções como arrays, listas e dicionários.
//Vamos utilizar coleções List e Dictionary para demonstrar o uso do LINQ em C#.
//Vamos usar LINQ com entidades simples para facilitar a compreensão. Suponha que temos uma classe Pessoa com propriedades Nome e Idade:
using System;
using System.Collections.Generic;
using System.Linq;
class Pessoa
{
    public string Nome { get; set; } = string.Empty;
    public int Idade { get; set; }
}
class Program
{
    static void Main()
    {
        // Criando uma lista de pessoas
        List<Pessoa> pessoas = new List<Pessoa>
        {
            new Pessoa { Nome = "Alice", Idade = 30 },
            new Pessoa { Nome = "Bob", Idade = 25 },
            new Pessoa { Nome = "Charlie", Idade = 35 },
            new Pessoa { Nome = "Diana", Idade = 28 }
        };
        // Usando LINQ para filtrar pessoas com idade maior que 28
        var pessoasMaioresDe28 = from p in pessoas
                                 where p.Idade > 28
                                 select p;
        Console.WriteLine("Pessoas com idade maior que 28:");
        foreach (var pessoa in pessoasMaioresDe28)
        {
            Console.WriteLine($"{pessoa.Nome}, {pessoa.Idade} anos");
        }
        // Usando LINQ para ordenar pessoas por nome
        var pessoasOrdenadasPorNome = from p in pessoas
                                      orderby p.Nome
                                      select p;
        Console.WriteLine("\nPessoas ordenadas por nome:");
        foreach (var pessoa in pessoasOrdenadasPorNome)
        {
            Console.WriteLine($"{pessoa.Nome}, {pessoa.Idade} anos");
        }
        // Usando LINQ com Dictionary
        Dictionary<string, int> idades = new Dictionary<string, int>
        {
            { "Alice", 30 },
            { "Bob", 25 },
            { "Charlie", 35 },
            { "Diana", 28 }
        };
        // Usando LINQ para filtrar entradas do dicionário com idade maior que 28
        var idadesMaioresDe28 = from entry in idades
                                where entry.Value > 28
                                select entry;
        Console.WriteLine("\nIdades maiores que 28 no dicionário:");
        foreach (var entry in idadesMaioresDe28)
        {
            Console.WriteLine($"{entry.Key}: {entry.Value} anos");
        }
        // Usando LINQ para ordenar o dicionário por nome
        var idadesOrdenadasPorNome = from entry in idades
                                     orderby entry.Key
                                     select entry;
        Console.WriteLine("\nIdades ordenadas por nome no dicionário:");
        foreach (var entry in idadesOrdenadasPorNome)
        {
            Console.WriteLine($"{entry.Key}: {entry.Value} anos");
        }
        // Este exemplo demonstra como usar LINQ para consultar e manipular dados em coleções List e Dictionary de forma eficiente e expressiva.
        // LINQ é uma ferramenta poderosa que pode simplificar muitas operações comuns em coleções de dados.
        // Experimente explorar mais funcionalidades do LINQ, como agrupamento (grouping), junção (joining) e agregação (aggregation) para ampliar ainda mais suas habilidades em manipulação de dados com C#.


        //Usando LINQ com HashSet para tipos complexos
        HashSet<Pessoa> conjuntoPessoas = new HashSet<Pessoa>
        {
            new Pessoa { Nome = "Eva", Idade = 22 },
            new Pessoa { Nome = "Frank", Idade = 29 },
            new Pessoa { Nome = "Grace", Idade = 31 }
        };
        //Usando LINQ para filtrar pessoas com idade menor que 30
        var pessoasMenoresDe30 = conjuntoPessoas.Where(p => p.Idade < 30);
        Console.WriteLine("Pessoas com idade menor que 30 no HashSet:");
        foreach (var pessoa in pessoasMenoresDe30)
        {
            Console.WriteLine($"{pessoa.Nome}, {pessoa.Idade} anos");
        }
        Console.WriteLine();

        //Exemplo adicional de uso do LINQ com uma lista de números inteiros
        List<int> numeros = new List<int> { 5, 10, 15, 20, 25, 30 };
        foreach (var numero in numeros)
        {
            Console.WriteLine(numero);
        }

        //Usando LINQ para filtrar elementos maiores que 15
        numeros.Where(n => n > 15).ToList().ForEach(n => Console.WriteLine(n));
        Console.WriteLine();
        //Usando LINQ para ordenar os elementos em ordem decrescente
        numeros.OrderByDescending(n => n).ToList().ForEach(n => Console.WriteLine(n));
        Console.WriteLine();
        //Usando LINQ para somar todos os elementos da lista
        int soma = numeros.Sum();
        Console.WriteLine($"Soma dos elementos: {soma}");
        Console.WriteLine();
        //Usando LINQ para encontrar o maior elemento da lista
        int maximo = numeros.Max();
        Console.WriteLine($"Maior elemento: {maximo}");
        Console.WriteLine();
        //Usando LINQ para encontrar o menor elemento da lista
        int minimo = numeros.Min();
        Console.WriteLine($"Menor elemento: {minimo}");
        Console.WriteLine();
        //Usando LINQ para calcular a média dos elementos da lista
        double media = numeros.Average();
        Console.WriteLine($"Média dos elementos: {media}");
        Console.WriteLine();
        //Usando LINQ para contar quantos elementos existem na lista
        int count = numeros.Count();
        Console.WriteLine($"Número de elementos na lista: {count}");
        Console.WriteLine();
        //Usando LINQ para verificar se existe algum elemento maior que 25
        bool existeMaiorQue25 = numeros.Any(n => n > 25);
        Console.WriteLine($"Existe algum elemento maior que 25? {existeMaiorQue25}");
        Console.WriteLine();
        //Usando LINQ para verificar se todos os elementos são maiores que 5
        bool todosMaioresQue5 = numeros.All(n => n > 5);
        Console.WriteLine($"Todos os elementos são maiores que 5? {todosMaioresQue5}");
        Console.WriteLine();
        //Usando LINQ para agrupar os elementos por paridade (pares e ímpares)  
        var grupos = numeros.GroupBy(n => n % 2 == 0 ? "Par" : "Ímpar");
        foreach (var grupo in grupos)
        {
            Console.WriteLine($"{grupo.Key}: {string.Join(", ", grupo)}");
        }
        Console.WriteLine();
        //Usando LINQ para verificar se a lista contém um elemento específico (10)
        bool contem10 = numeros.Contains(10);
        Console.WriteLine($"A lista contém o número 10? {contem10}");
        Console.WriteLine();

    }
}