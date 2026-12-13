package fr.daoudatraore.jobtracker;


import jakarta.persistence.*;
import java.time.LocalDate;

@Entity
public class Candidature {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private Long id;

    private String entreprise;
    private String poste;
    private String statut;
    private LocalDate dateCandidature;

    protected Candidature() {}

    public Candidature(String entreprise, String poste) {
        this.entreprise = entreprise;
        this.poste = poste;
        this.statut = "ENVOYEE";
        this.dateCandidature = LocalDate.now();
    }

    public Long getId() { return id; }
    public String getEntreprise() { return entreprise; }
    public String getPoste() { return poste; }
    public String getStatut() { return statut; }
    public LocalDate getDateCandidature() { return dateCandidature; }
}
