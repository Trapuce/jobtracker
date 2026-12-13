package fr.daoudatraore.jobtracker.candidature;

import org.junit.jupiter.api.Test;

import fr.daoudatraore.jobtracker.Candidature;

import java.time.LocalDate;
import static org.junit.jupiter.api.Assertions.assertEquals;

class CandidatureTest {

    @Test
    void une_nouvelle_candidature_a_le_statut_envoyee_et_la_date_du_jour() {
        Candidature c = new Candidature("SII", "Développeur Java");

        assertEquals("ACCEPTEE", c.getStatut());   // erreur volontaire : ça devrait être "ENVOYEE"
        assertEquals(LocalDate.now(), c.getDateCandidature());
    }
}