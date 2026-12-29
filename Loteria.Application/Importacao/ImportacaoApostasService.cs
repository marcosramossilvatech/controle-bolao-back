using System.Text.Json;
using Loteria.Application.Interfaces;
using Loteria.Domain.Entities;

namespace Loteria.Application.Importacao;

public class ImportacaoApostasService(IConcursoRepository concursos)
{
    private const int MinimoNumeros = 6;
    private const int MaximoNumeros = 15;
    private const int MaiorNumero = 60;

    public async Task<ImportacaoResultado> ImportarAsync(ImportarApostasRequest request)
    {
        var linhas = CsvApostasParser.Ler(request.Csv);
        if (linhas.Count == 0)
            throw new ImportacaoException("O arquivo não tem nenhuma aposta.");

        var concurso = await ObterConcursoAsync(request);
        var concursoNovo = concurso.Id == 0;

        if (concurso.Status != "ABERTO")
            throw new ImportacaoException($"O concurso {concurso.Numero} não está aberto para apostas.");

        // Permite reimportar o mesmo arquivo sem duplicar as apostas já gravadas
        var chaves = new HashSet<string>();
        if (!concursoNovo)
        {
            foreach (var aposta in await concursos.GetApostasByConcursoIdAsync(concurso.Id))
                chaves.Add(Chave(aposta.NomeCliente, LerNumerosGravados(aposta.Numeros)));
        }

        var validas = new List<ApostaImportada>();
        var rejeitadas = new List<LinhaRejeitada>();
        foreach (var linha in linhas)
        {
            var motivo = Validar(linha, out var numeros);
            if (motivo is null && !chaves.Add(Chave(linha.Nome, numeros)))
                motivo = "Aposta repetida: mesmo nome e mesmos números já existem no concurso ou no arquivo.";

            if (motivo is null)
                validas.Add(new ApostaImportada(linha.Linha, linha.Nome, numeros, linha.Observacao));
            else
                rejeitadas.Add(new LinhaRejeitada(linha.Linha, linha.Nome, linha.Numeros, motivo));
        }

        var gravar = !request.Simular && validas.Count > 0;
        if (gravar)
        {
            var agora = DateTime.UtcNow;
            await concursos.SalvarComApostasAsync(concurso, validas.Select(v => new Aposta
            {
                NomeCliente = v.Nome,
                Numeros = JsonSerializer.Serialize(v.Numeros),
                DataRegistro = agora
            }).ToList());
        }

        return new ImportacaoResultado($"{concurso.Numero} - {concurso.Descricao}", concursoNovo, gravar,
            validas, rejeitadas);
    }

    private async Task<Concurso> ObterConcursoAsync(ImportarApostasRequest request)
    {
        if (request.ConcursoId is int id)
            return await concursos.GetByIdAsync(id)
                ?? throw new ImportacaoException("O concurso escolhido não existe mais.");

        var numero = request.Numero?.Trim() ?? "";
        if (numero.Length == 0 || !numero.All(char.IsAsciiDigit))
            throw new ImportacaoException("Informe o número do concurso usando apenas dígitos.");

        if (await concursos.GetByNumeroAsync(numero) is { } existente)
            return existente;

        if (string.IsNullOrWhiteSpace(request.Descricao))
            throw new ImportacaoException("Informe a descrição do novo concurso.");
        if (request.DataSorteio is not DateTime dataSorteio)
            throw new ImportacaoException("Informe a data do sorteio do novo concurso.");

        return new Concurso
        {
            Numero = numero,
            Descricao = request.Descricao.Trim(),
            DataSorteio = dataSorteio,
            PremioEstimado = request.PremioEstimado
        };
    }

    private static string? Validar(LinhaCsv linha, out int[] numeros)
    {
        numeros = [];
        if (linha.Nome.Length == 0) return "Nome não informado.";

        var lidos = new List<int>();
        foreach (var parte in linha.Numeros.Split([' ', ',', '-', '\t'], StringSplitOptions.RemoveEmptyEntries))
        {
            if (!int.TryParse(parte, out var n) || n < 1 || n > MaiorNumero)
                return $"\"{parte}\" não é um número de 1 a {MaiorNumero}.";
            lidos.Add(n);
        }

        var repetidos = lidos.GroupBy(n => n).Where(g => g.Count() > 1).Select(g => g.Key.ToString("00")).ToList();
        if (repetidos.Count > 0) return $"Número repetido no jogo: {string.Join(", ", repetidos)}.";

        if (lidos.Count is < MinimoNumeros or > MaximoNumeros)
            return $"O jogo tem {lidos.Count} números; o permitido é de {MinimoNumeros} a {MaximoNumeros}.";

        numeros = [.. lidos.Order()];
        return null;
    }

    private static string Chave(string nome, IEnumerable<int> numeros) =>
        $"{nome.Trim().ToUpperInvariant()}|{string.Join(',', numeros.Order())}";

    private static int[] LerNumerosGravados(string json)
    {
        try { return JsonSerializer.Deserialize<int[]>(json) ?? []; }
        catch (JsonException) { return []; }
    }
}
