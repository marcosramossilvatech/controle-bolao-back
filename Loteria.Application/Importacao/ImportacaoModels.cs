namespace Loteria.Application.Importacao;

public record ImportarApostasRequest(
    // Concurso já cadastrado que receberá as apostas; os dados abaixo só valem quando ele não é informado
    int? ConcursoId,
    string? Numero,
    string? Descricao,
    DateTime? DataSorteio,
    decimal PremioEstimado,
    string Csv,
    // true = apenas valida e devolve a prévia, sem gravar nada
    bool Simular);

public record ApostaImportada(int Linha, string Nome, int[] Numeros, string? Observacao);

public record LinhaRejeitada(int Linha, string Nome, string Numeros, string Motivo);

public record ImportacaoResultado(
    string Concurso,
    bool ConcursoNovo,
    bool Gravado,
    IReadOnlyList<ApostaImportada> Validas,
    IReadOnlyList<LinhaRejeitada> Rejeitadas);

/// <summary>Erro que impede a importação inteira; a mensagem pode ser exibida ao usuário.</summary>
public class ImportacaoException(string message) : Exception(message);
