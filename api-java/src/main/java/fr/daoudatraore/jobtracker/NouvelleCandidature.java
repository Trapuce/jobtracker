package fr.daoudatraore.jobtracker;

import jakarta.validation.constraints.NotBlank;

public record NouvelleCandidature(@NotBlank String entreprise, @NotBlank String poste) {}
