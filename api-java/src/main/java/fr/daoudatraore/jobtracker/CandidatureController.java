package fr.daoudatraore.jobtracker;


import jakarta.validation.Valid;
import org.springframework.amqp.rabbit.core.RabbitTemplate;
import org.springframework.http.HttpStatus;
import org.springframework.web.bind.annotation.*;
import tools.jackson.databind.json.JsonMapper;
import java.util.List;

@RestController
@RequestMapping("/api/candidatures")
public class CandidatureController {

    private final CandidatureRepository repository;
    private final RabbitTemplate rabbitTemplate;
    private final JsonMapper jsonMapper;

    public CandidatureController(CandidatureRepository repository,
                                 RabbitTemplate rabbitTemplate,
                                 JsonMapper jsonMapper) {
        this.repository = repository;
        this.rabbitTemplate = rabbitTemplate;
        this.jsonMapper = jsonMapper;
    }

    @GetMapping
    public List<Candidature> lister() {
        return repository.findAll();
    }

    @PostMapping
    @ResponseStatus(HttpStatus.CREATED)
    public Candidature creer(@Valid @RequestBody NouvelleCandidature demande) {
        Candidature c = repository.save(new Candidature(demande.entreprise(), demande.poste()));
        rabbitTemplate.convertAndSend(RabbitConfig.QUEUE, jsonMapper.writeValueAsString(c));
        return c;
    }
}