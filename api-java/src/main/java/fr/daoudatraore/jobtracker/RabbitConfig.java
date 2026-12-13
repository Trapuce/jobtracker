package fr.daoudatraore.jobtracker;

import org.springframework.amqp.core.Queue;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
@Configuration
public class RabbitConfig {
    public static final String QUEUE = "candidatures.creees";

    @Bean
    Queue candidaturesQueue() {
        return new Queue(QUEUE, true); // true = la file survit au redémarrage de RabbitMQ
    }
}
