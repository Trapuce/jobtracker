using System.Globalization;
using System.Text.Json;

namespace jobTracker.worker;

public record CandidatureMessage(long Id, string Entreprise, string Poste,
                                 string Statut, DateOnly DateCandidature);

public static class CandidatureMessages
{
    // Web = noms de champs en camelCase, comme le JSON envoyé par Spring Boot
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    public static CandidatureMessage Parse(string json) =>
        JsonSerializer.Deserialize<CandidatureMessage>(json, Options)
        ?? throw new InvalidOperationException("Message vide");

    public static string Resume(CandidatureMessage m) =>
        $"{m.Entreprise} — {m.Poste} ({m.Statut}, le " +
        $"{m.DateCandidature.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)})";
}