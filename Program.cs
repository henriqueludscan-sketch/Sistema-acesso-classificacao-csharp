using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

class Program
{
    static void Main()
    {
        string senhaAdmin = "#HludscanM96a!";
        string senhaSuporte = "Suporte123";

        bool contaAtiva = true;
        bool senhaTemporaria = false;
        bool possuiAutorizacao = true;
        bool estaBloqueada = false;

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\n<<<< SISTEMA DE ACESSO >>>>");

        string usuario = "";
        while (usuario != "admin" && usuario != "suporte")
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Qual seu nível de Usuário (admin/suporte):");
            usuario = Console.ReadLine().Trim().ToLower();

            if (usuario != "admin" && usuario != "suporte")
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Usuário inválido. Tente novamente.\n");
            }
        }

        bool senhaValida = false;
        while (!senhaValida)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Digite sua senha:");
            Console.ForegroundColor = ConsoleColor.Yellow;
            string senhaDigitada = Console.ReadLine();

            bool loginAdminValido = (usuario == "admin" && senhaDigitada == senhaAdmin);
            bool loginSuporteValido = (usuario == "suporte" && senhaDigitada == senhaSuporte);

            senhaValida = (loginAdminValido || loginSuporteValido);

            if (!senhaValida)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Senha incorreta. Tente novamente.\n");
            }
        }

        if (!contaAtiva || senhaTemporaria)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\nAcesso negado! Conta inativa ou utilizando senha temporária.");
            Console.ResetColor();
            return;
        }

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("\nAcesso autorizado! Bem-vindo ao sistema, " + usuario + "!");

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\n--- VERIFICAÇÃO DE AMBIENTE ---");
        Console.Write("Por favor, digite a sua idade: ");
        int idade = int.Parse(Console.ReadLine());

        if (!(idade >= 18 && possuiAutorizacao && !estaBloqueada))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Entrada no ambiente negada! Você não atende aos requisitos de acesso.");
            Console.ResetColor();
            return;
        }

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Entrada no ambiente liberada!");

       
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\n#### - SISTEMA DE CLASSIFICAÇÃO - ####");

        for (int i = 1; i <= 3; i++)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\n--- Avaliação {i} de 3 ---");
            Console.Write("Nome do aluno: ");
            string nomeAluno = Console.ReadLine();

            int nota = 0;
            bool ehNumeroValido = false;

            while (!ehNumeroValido)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write($"Digite a nota de {nomeAluno} (0 a 100 ou por extenso): ");
                Console.ForegroundColor = ConsoleColor.Yellow;
                string entrada = Console.ReadLine();

                if (!TentarConverterParaInt(entrada, out nota))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Não é um número válido para usar como nota! Tente novamente.\n");
                }
                else if (nota < 0 || nota > 100)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"O número {nota} está fora do intervalo permitido (0 a 100)! Tente novamente.\n");
                }
                else
                {
                    ehNumeroValido = true;
                }
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Aluno: {nomeAluno} | Nota reconhecida: {nota}");

            if (nota <= 49)
            {
                Console.WriteLine("Resultado: Insuficiente");
            }
            else if (nota <= 69)
            {
                Console.WriteLine("Resultado: Regular");
            }
            else if (nota <= 89)
            {
                Console.WriteLine("Resultado: Bom");
            }
            else
            {
                Console.WriteLine("Resultado: Excelente");
            }
        }

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\nTodas as 3 avaliações foram concluídas. Encerrando o sistema.");
        Console.ResetColor();
    }

    static bool TentarConverterParaInt(string texto, out int resultado)
    {
        resultado = 0;
        if (string.IsNullOrWhiteSpace(texto)) return false;

        if (int.TryParse(texto.Trim(), out resultado)) return true;

        string limpo = RemoverAcentos(texto.Trim().ToLower());

        var mapa = new Dictionary<string, int>
        {
            {"zero", 0}, {"um", 1}, {"uma", 1}, {"dois", 2}, {"duas", 2},
            {"tres", 3}, {"quatro", 4}, {"cinco", 5}, {"seis", 6}, {"sete", 7},
            {"oito", 8}, {"nove", 9}, {"dez", 10}, {"onze", 11}, {"doze", 12},
            {"treze", 13}, {"catorze", 14}, {"quatorze", 14}, {"quinze", 15},
            {"dezesseis", 16}, {"dezasseis", 16}, {"dezessete", 17}, {"dezassete", 17},
            {"dezoito", 18}, {"dezenove", 19}, {"dezanove", 19},
            {"vinte", 20}, {"trinta", 30}, {"quarenta", 40}, {"cinquenta", 50},
            {"sessenta", 60}, {"setenta", 70}, {"oitenta", 80}, {"noventa", 90},
            {"cem", 100}
        };

        if (mapa.TryGetValue(limpo, out resultado)) return true;

        string[] partes = limpo.Split(new[] { " e " }, StringSplitOptions.RemoveEmptyEntries);
        if (partes.Length == 2 &&
            mapa.TryGetValue(partes[0].Trim(), out int dezena) &&
            mapa.TryGetValue(partes[1].Trim(), out int unidade))
        {
            if (dezena >= 20 && dezena <= 90 && unidade >= 1 && unidade <= 9)
            {
                resultado = dezena + unidade;
                return true;
            }
        }

        return false;
    }

    static string RemoverAcentos(string texto)
    {
        var normalized = texto.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();
        foreach (char c in normalized)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                sb.Append(c);
        }
        return sb.ToString().Normalize(NormalizationForm.FormC);
    }
}