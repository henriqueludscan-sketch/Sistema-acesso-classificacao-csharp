# Sistema-acesso-classificacao-csharp

Aplicação de console em C# com autenticação multiperfil, validação de regras de acesso e sistema de classificação de notas com suporte a números por extenso.

## 🚀 Funcionalidades

1. **Autenticação Multi-Perfil (`while` + Operadores Lógicos)**
   - Validação de níveis de acesso (`admin` e `suporte`) com senhas independentes.
   - Repetição automática em caso de usuário ou senha incorretos.
   - Bloqueio imediato caso a conta esteja inativa ou utilizando senha temporária.

2. **Verificação de Ambiente (Condição Lógica Composta)**
   - Liberação condicionada simultaneamente à maioridade (`>= 18`), autorização ativa e ausência de bloqueios.
   - Encerramento antecipado (`return`) caso os requisitos não sejam cumpridos.

3. **Sistema de Classificação de Notas (`for` + `Dictionary`)**
   - Avaliação sequencial de 3 alunos com validação de intervalo (`0` a `100`).
   - Conversão inteligente de números escritos por extenso (ex: `"setenta e cinco"`, `"cem"`) para valores inteiros, com normalização de acentos e espaços.
   - Classificação automática entre *Insuficiente*, *Regular*, *Bom* e *Excelente*.

## 🛠️ Conceitos Aplicados
- Estruturas condicionais (`if`, `else if`, `else`) e operadores booleanos (`&&`, `||`, `!`)
- Laços de repetição (`while` e `for`)
- Manipulação de strings (`Trim`, `ToLower`, `Split`, `StringBuilder`, `NormalizationForm`)
- Coleções (`Dictionary<string, int>`) e parâmetros de saída (`out`)
