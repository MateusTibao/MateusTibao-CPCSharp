namespace CheckPoint1;

internal static class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("=== CHECKPOINT 1 - FUNDAMENTOS C# - Turma  3ESPR ===\n");

        Console.WriteLine("1. Testando DemonstrarTiposDados...");
        Console.WriteLine(DemonstrarTiposDados());

        Console.WriteLine("\n2. Testando CalculadoraBasica (SWITCH)...");
        Console.WriteLine(CalculadoraBasica(10, 5, '+'));  // 15
        Console.WriteLine(CalculadoraBasica(10, 5, '-'));  // 5
        Console.WriteLine(CalculadoraBasica(10, 5, '*'));  // 50
        Console.WriteLine(CalculadoraBasica(10, 5, '/'));  // 2
        Console.WriteLine(CalculadoraBasica(10, 0, '/'));  // 0 (divisão por zero)
        Console.WriteLine(CalculadoraBasica(10, 5, '%'));  // 0 (operador inválido)

        Console.WriteLine("\n3. Testando ValidarIdade (IF/ELSE)...");
        Console.WriteLine(ValidarIdade(-999));   // Idade inválida
        Console.WriteLine(ValidarIdade(8));      // Criança
        Console.WriteLine(ValidarIdade(13));     // Adolescente
        Console.WriteLine(ValidarIdade(52));     // Adulto
        Console.WriteLine(ValidarIdade(66));     // Idoso
        Console.WriteLine(ValidarIdade(77240));  // Idade inválida

        Console.WriteLine("\n4. Testando ConverterString...");
        Console.WriteLine(ConverterString("123", "int"));      // Tipo int: 123
        Console.WriteLine(ConverterString("84.94", "double")); // Tipo double: 84,94
        Console.WriteLine(ConverterString("true", "bool"));    // Tipo bool: True
        Console.WriteLine(ConverterString("abc", "int"));      // Conversão impossível para int
        Console.WriteLine(ConverterString("xyz", "bool"));     // Conversão impossível para bool
        Console.WriteLine(ConverterString("123", "var"));      // Tipo inválido.

        Console.WriteLine("\n5. Testando ClassificarNota (SWITCH)...");
        Console.WriteLine(ClassificarNota(10));    // Excelente
        Console.WriteLine(ClassificarNota(7.5));   // Bom
        Console.WriteLine(ClassificarNota(6.0));   // Regular
        Console.WriteLine(ClassificarNota(3.8));   // Insuficiente
        Console.WriteLine(ClassificarNota(-1));    // Nota inválida
        Console.WriteLine(ClassificarNota(11));    // Nota inválida

        Console.WriteLine("\n6. Testando GerarTabuada (FOR)...");
        Console.WriteLine(GerarTabuada(0)); // Número inválido
        Console.WriteLine(GerarTabuada(37));

        Console.WriteLine("\n7. Testando JogoAdivinhacao (WHILE)...");
        Console.WriteLine(JogoAdivinhacao(50, new int[] { 25, 75, 50 }));
        /*
        Saída:
        Tentativa 1: 25 - muito baixo
        Tentativa 2: 75 - muito alto
        Tentativa 3: 50 - correto!
        */

        Console.WriteLine(JogoAdivinhacao(30, new int[] { 10, 20, 25, 28 }));
        // Saída sem acerto

        Console.WriteLine("\n8. Testando ValidarSenha (DO-WHILE)...");
        Console.WriteLine(ValidarSenha("MinhaSenh@123")); // Senha válida
        Console.WriteLine(ValidarSenha("senha123"));
        /*
        Senha deve conter ao menos 1 letra maiúscula
        Senha deve conter ao menos 1 caractere especial (!@#$%&*)
        */
        Console.WriteLine(ValidarSenha("SENHA!"));
        /*
        Senha deve ter pelo menos 8 caracteres
        Senha deve conter ao menos 1 número
        */

        Console.WriteLine("\n9. Testando AnalisarNotas (FOREACH)...");
        Console.WriteLine(AnalisarNotas(new double[] { 8.5, 7.0, 9.2, 6.5, 10.0 }));
        /*
        Saída:
        Média: 8.4
        Aprovados: 4
        Maior: 10
        Menor: 6.5
        A: 2, B: 1, C: 1, D: 1, F: 0
        */

        Console.WriteLine(AnalisarNotas(new double[] { })); // Nenhuma nota para analisar


        Console.WriteLine("\n10. Testando ProcessarVendas (FOREACH múltiplo)...");
        double[] vendas = { 500, 300, 700, 200, 400 };
        string[] categorias = { "A", "B", "A", "C", "B" };
        double[] comissoes = { 10, 7, 5 };
        string[] nomesCategorias = { "A", "B", "C" };

        Console.WriteLine(ProcessarVendas(vendas, categorias, comissoes, nomesCategorias));

        /*
        Saída:
        Categoria A: Vendas R$ 1200.00, Comissão R$ 120.00
        Categoria B: Vendas R$ 700.00, Comissão R$ 49.00
        Categoria C: Vendas R$ 200.00, Comissão R$ 10.00
        */


        Console.WriteLine("\n=== RESUMO: TODAS AS ESTRUTURAS FORAM TESTADAS ===");
        Console.WriteLine("✅ IF/ELSE: Testado na validação de idade");
        Console.WriteLine("✅ SWITCH: Testado na calculadora e classificação de notas");
        Console.WriteLine("✅ FOR: Testado na tabuada");
        Console.WriteLine("✅ WHILE: Testado no jogo de adivinhação");
        Console.WriteLine("✅ DO-WHILE: Testado na validação de senha");
        Console.WriteLine("✅ FOREACH: Testado na análise de notas e processamento de vendas");

        Console.WriteLine("\nPressione qualquer tecla para sair...");
        Console.ReadKey();
    }

    // =====================================================================
    // QUESTÃO 1 - VARIÁVEIS E TIPOS DE DADOS (10 pontos)
    // =====================================================================

    private static string DemonstrarTiposDados()
    {
        int exemploTipoInteiro = 42;
        double exemploTipoDouble = 3.14;
        bool exemploTipoBooleano = true;
        char exemploTipoChar = 'A';
        string exemploTipoString = "Hello World";
        var exemploTipoInferido = 777;

        return $"Inteiro: {exemploTipoInteiro}, Decimal: {exemploTipoDouble}, Booleano: {exemploTipoBooleano}, Caractere: {exemploTipoChar}, Texto: {exemploTipoString}, Var (int): {exemploTipoInferido}";
    }

    // =====================================================================
    // QUESTÃO 2 - OPERADORES ARITMÉTICOS (10 pontos)
    // =====================================================================

    private static double CalculadoraBasica(double primeiroNumero, double segundoNumero, char operadorEscolhido)
    {
        switch (operadorEscolhido)
        {
            case '+':
                return primeiroNumero + segundoNumero;
            case '-':
                return primeiroNumero - segundoNumero;
            case '*':
                return primeiroNumero * segundoNumero;
            case '/':
                if (segundoNumero == 0)
                    return 0;
                return primeiroNumero / segundoNumero;
            default:
                return 0;
        }
    }

    // =====================================================================
    // QUESTÃO 3 - OPERADORES RELACIONAIS E LÓGICOS (10 pontos)  
    // =====================================================================

    private static string ValidarIdade(int idade)
    {
        if (idade < 0 || idade > 120)
        {
            return "Idade inválida";
        }
        else if (idade < 12)
        {
            return "Criança";
        }
        else if (idade >= 12 && idade < 18)
        {
            return "Adolescente";
        }
        else if (idade >= 18 && idade <= 65)
        {
            return "Adulto";
        }
        else
        {
            return "Idoso";
        }
    }

    // =====================================================================
    // QUESTÃO 4 - CONVERSÃO DE TIPOS (10 pontos)
    // =====================================================================

    private static string ConverterString(string valor, string tipoDesejado)
    {
        if (tipoDesejado == "int")
        {
            if (int.TryParse(valor, out int numeroInteiro))
            {
                return $"Tipo int: {numeroInteiro}";
            }
            else
            {
                return "Conversão impossível para int";
            }
        }
        else if (tipoDesejado == "double")
        {
            if (double.TryParse(valor, out double numeroDouble))
            {
                return $"Tipo double: {numeroDouble}";
            }
            else
            {
                return "Conversão impossível para double";
            }
        }
        else if (tipoDesejado == "bool")
        {
            if (bool.TryParse(valor, out bool valorBooleano))
            {
                return $"Tipo bool: {valorBooleano}";
            }
            else
            {
                return "Conversão impossível para bool";
            }
        }
        else
        {
            return "Tipo inválido.";
        }
    }


    // =====================================================================
    // QUESTÃO 5 - ESTRUTURA CONDICIONAL SWITCH (10 pontos)
    // =====================================================================
    private static string ClassificarNota(double nota)
    {
        switch (nota)
        {
            case >= 9.0 and <= 10.0:
                return "Excelente";
            case >= 7.0 and < 9.0:
                return "Bom";
            case >= 5.0 and < 7.0:
                return "Regular";
            case >= 0.0 and < 5.0:
                return "Insuficiente";
            default:
                return "Nota inválida";
        }
    }

    // =====================================================================
    // QUESTÃO 6 - ESTRUTURA FOR (10 pontos)
    // =====================================================================

    /// <summary>
    /// TODO: OBRIGATÓRIO USAR FOR
    /// Gere a tabuada de um número de 1 a 10
    /// - Use FOR para iterar de 1 a 10
    /// - Retorne string formatada: "2 x 1 = 2\n2 x 2 = 4\n..." 
    /// - Se número for <= 0, retorne "Número inválido"
    /// </summary>
    private static string GerarTabuada(int numero)
    {
        if (numero <= 0)
            return "Número inválido";

        string resultado = "";

        for (int i = 1; i <= 10; i++)
        {
            resultado += $"{numero} x {i} = {numero * i}\n";
        }

        return resultado;
    }


    // =====================================================================
    // QUESTÃO 7 - ESTRUTURA WHILE (15 pontos)
    // =====================================================================

    private static string JogoAdivinhacao(int numeroSecreto, int[] tentativas)
    {
        string historico = "";
        int indice = 0;
        bool acertou = false;

        while (indice < tentativas.Length)
        {
            int palpite = tentativas[indice];
            historico += $"Tentativa {indice + 1}: {palpite} - ";

            if (palpite < numeroSecreto)
            {
                historico += "muito baixo\n";
            }
            else if (palpite > numeroSecreto)
            {
                historico += "muito alto\n";
            }
            else
            {
                historico += "correto!\n";
                acertou = true;
                break;
            }

            indice++;
        }

        if (!acertou)
        {
            historico += "Sem acerto";
        }

        return historico;
    }



    // =====================================================================
    // QUESTÃO 8 - ESTRUTURA DO-WHILE (15 pontos)
    // =====================================================================

    private static string ValidarSenha(string senha)
    {
        int indice = 0;
        bool temNumero = false;
        bool temMaiuscula = false;
        bool temEspecial = false;
        string especiais = "!@#$%&*";

        if (senha.Length < 8)
            return "Senha deve ter pelo menos 8 caracteres";

        do
        {
            char c = senha[indice];

            if (char.IsDigit(c)) temNumero = true;
            if (char.IsUpper(c)) temMaiuscula = true;
            if (especiais.Contains(c)) temEspecial = true;

            indice++;
        } while (indice < senha.Length);

        string resultado = "";

        if (!temNumero) resultado += "Senha deve conter ao menos 1 número\n";
        if (!temMaiuscula) resultado += "Senha deve conter ao menos 1 letra maiúscula\n";
        if (!temEspecial) resultado += "Senha deve conter ao menos 1 caractere especial (!@#$%&*)\n";

        return string.IsNullOrEmpty(resultado) ? "Senha válida" : resultado;
    }

    // =====================================================================
    // QUESTÃO 9 - ESTRUTURA FOREACH (15 pontos)
    // =====================================================================

    private static string AnalisarNotas(double[] notas)
    {
        if (notas == null || notas.Length == 0)
            return "Nenhuma nota para analisar";

        double soma = 0;
        int aprovados = 0;
        double maior = notas[0];
        double menor = notas[0];

        int faixaA = 0;
        int faixaB = 0;
        int faixaC = 0;
        int faixaD = 0;
        int faixaF = 0;

        foreach (double nota in notas)
        {
            soma += nota;

            if (nota >= 7) aprovados++;

            if (nota > maior) maior = nota;
            if (nota < menor) menor = nota;

            if (nota >= 9.0 && nota <= 10.0) faixaA++;
            else if (nota >= 8.0 && nota < 9.0) faixaB++;
            else if (nota >= 7.0 && nota < 8.0) faixaC++;
            else if (nota >= 5.0 && nota < 7.0) faixaD++;
            else if (nota < 5.0) faixaF++;
        }

        double media = soma / notas.Length;

        return $"Média: {media:F1}\n" +
               $"Aprovados: {aprovados}\n" +
               $"Maior: {maior}\n" +
               $"Menor: {menor}\n" +
               $"A: {faixaA}, B: {faixaB}, C: {faixaC}, D: {faixaD}, F: {faixaF}";
    }


    // =====================================================================
    // QUESTÃO 10 - MULTIPLE FOREACH (DESAFIO) (20 pontos)
    // =====================================================================

    private static string ProcessarVendas(double[] vendas, string[] categorias, double[] comissoes, string[] nomesCategorias)
    {
        if (vendas == null || categorias == null || comissoes == null || nomesCategorias == null)
            return "Dados insuficientes para processar vendas";

        Dictionary<string, double> totalVendas = new Dictionary<string, double>();
        Dictionary<string, double> totalComissoes = new Dictionary<string, double>();

        foreach (string cat in nomesCategorias)
        {
            totalVendas[cat] = 0;
            totalComissoes[cat] = 0;
        }

        for (int i = 0; i < vendas.Length && i < categorias.Length; i++)
        {
            string categoria = categorias[i];
            double venda = vendas[i];

            if (totalVendas.ContainsKey(categoria))
                totalVendas[categoria] += venda;
        }

        foreach (string cat in nomesCategorias)
        {
            int indice = Array.IndexOf(nomesCategorias, cat);
            double taxa = comissoes[indice];
            totalComissoes[cat] = totalVendas[cat] * taxa / 100;
        }

        string resultado = "";
        foreach (string cat in nomesCategorias)
        {
            resultado += $"Categoria {cat}: Vendas R$ {totalVendas[cat]:F2}, Comissão R$ {totalComissoes[cat]:F2}\n";
        }

        return resultado;
    }

    // =====================================================================
    // MÉTODOS AUXILIARES (NÃO ALTERAR - APENAS PARA REFERÊNCIA)
    // =====================================================================

    /// <summary>
    /// Método de exemplo demonstrando diferença entre estático e de instância
    /// ESTÁTICO: Pertence à classe, não precisa criar objeto para usar
    /// </summary>
    private static void ExemploMetodoEstatico()
    {
        Console.WriteLine("Sou um método estático - chamado direto da classe");
    }

    /// <summary>
    /// Método de exemplo de instância (comentado pois não pode ser chamado do Main estático)
    /// DE INSTÂNCIA: Pertence ao objeto, precisa criar instância da classe
    /// </summary>
    /*
    void ExemploMetodoInstancia()
    {
        Console.WriteLine("Sou um método de instância - preciso de um objeto para ser chamado");
    }
    */
}