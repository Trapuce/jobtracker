using jobTracker.worker;

namespace jobTracker.worker.Tests;

public class CandidatureMessagesTests
{
    private const string JsonDeLApiJava =
        """{"entreprise":"HelloWork","poste":"Développeur .NET","dateCandidature":"2026-12-13","id":1,"statut":"ENVOYEE"}""";

    [Fact]
    public void Parse_lit_le_json_envoye_par_l_api_java()
    {
        var m = CandidatureMessages.Parse(JsonDeLApiJava);

        Assert.Equal(1L, m.Id);
        Assert.Equal("HelloWork", m.Entreprise);
        Assert.Equal("ENVOYEE", m.Statut);
        Assert.Equal(new DateOnly(2026, 12, 13), m.DateCandidature);
    }

    [Fact]
    public void Resume_affiche_une_ligne_lisible()
    {
        var m = new CandidatureMessage(2, "SII", "Développeur Java", "ENVOYEE", new DateOnly(2026, 12, 13));

        Assert.Equal("SII — Développeur Java (ENVOYEE, le 13/12/2026)", CandidatureMessages.Resume(m));
    }
}