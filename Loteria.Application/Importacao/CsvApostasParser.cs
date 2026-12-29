using System.Globalization;
using System.Text;

namespace Loteria.Application.Importacao;

public record LinhaCsv(int Linha, string Nome, string Numeros, string? Observacao);

/// <summary>Lê o CSV com cabeçalho "Nome;Jogo;Números;Observação" (separado por ; ou ,).</summary>
public static class CsvApostasParser
{
    public static List<LinhaCsv> Ler(string csv)
    {
        var linhas = csv.TrimStart('\uFEFF').Split('\n').Select(l => l.TrimEnd('\r')).ToArray();
        var separador = linhas[0].Contains(';') ? ';' : ',';
        var cabecalho = SepararCampos(linhas[0], separador).Select(Normalizar).ToList();

        var colNome = cabecalho.IndexOf("nome");
        var colNumeros = cabecalho.IndexOf("numeros");
        var colObservacao = cabecalho.IndexOf("observacao");

        if (colNome < 0 || colNumeros < 0)
            throw new ImportacaoException("O arquivo precisa ter as colunas \"Nome\" e \"Números\" na primeira linha.");

        var resultado = new List<LinhaCsv>();
        for (var i = 1; i < linhas.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(linhas[i])) continue;

            var campos = SepararCampos(linhas[i], separador);
            string Campo(int coluna) => coluna >= 0 && coluna < campos.Count ? campos[coluna].Trim() : "";

            var observacao = Campo(colObservacao);
            resultado.Add(new LinhaCsv(i + 1, Campo(colNome), Campo(colNumeros),
                observacao.Length == 0 ? null : observacao));
        }

        return resultado;
    }

    private static List<string> SepararCampos(string linha, char separador)
    {
        var campos = new List<string>();
        var atual = new StringBuilder();
        var entreAspas = false;

        for (var i = 0; i < linha.Length; i++)
        {
            var c = linha[i];
            if (c == '"')
            {
                // Aspas duplicadas dentro de um campo representam uma aspa literal
                if (entreAspas && i + 1 < linha.Length && linha[i + 1] == '"')
                {
                    atual.Append('"');
                    i++;
                }
                else entreAspas = !entreAspas;
            }
            else if (c == separador && !entreAspas)
            {
                campos.Add(atual.ToString());
                atual.Clear();
            }
            else atual.Append(c);
        }

        campos.Add(atual.ToString());
        return campos;
    }

    private static string Normalizar(string texto) =>
        string.Concat(texto.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD)
            .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark));
}
