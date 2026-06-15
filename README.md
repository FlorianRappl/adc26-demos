# ADC 2026 - Demos

Beinhaltet die Demos für die beiden Vorträge auf der ADC 2026 in Regensburg.

## GraphQL war gestern - Anatomie moderner Query Endpunkte

GraphQL, OData und ähnliche Ansätze verfolgen seit Jahren das gleiche Ziel: flexible, dynamische Query-Endpunkte für Webanwendungen.

In der Praxis scheitern diese Standards jedoch häufig an ihrer Generalität – entweder sind sie zu abstrakt oder zu unflexibel, um die fachlichen Anforderungen einer konkreten Anwendung sinnvoll abzubilden.

Dieser Talk stellt einen alternativen Ansatz vor: statt einen weiteren Standard einzuführen, werden Query-Endpunkte gezielt anwendungsnah und explizit modelliert. Anhand einer ASP.NET-Core-Webanwendung zeigen wir, wie sich mit Mages, einer domänenspezifischen Skriptsprache, Endpunkte entwickeln lassen, die direkt auslesbar, sicher erweiterbar und klar kontrollierbar sind.

Wir analysieren Aufbau, Ausführung und Sicherheitsmechanismen solcher Query-Endpunkte und zeigen, wie sich Flexibilität, Performance und Wartbarkeit miteinander vereinbaren lassen. Der Vortrag richtet sich an Architekt:innen und Entwickler:innen, die die Grenzen bestehender Query-Standards kennen und nach praktikablen Alternativen für reale Systeme suchen.

👉 [Slides](https://www.slideshare.net/slideshow/adc-2026-modern-query-endpoints-regensburg/287413192)

## Jenseits von Microservices - Hypermodularität für Webanwendungen

Microservices versprechen Unabhängigkeit und Skalierbarkeit, führen in der Praxis jedoch häufig zu hoher konzeptioneller und operativer Komplexität.

Dieser Talk zeigt, wie sich Webanwendungen durch konsequente Hypermodularisierung weiterdenken lassen – jenseits klassischer Service-Architekturen. Statt weniger großer Services besteht die Anwendung aus vielen fachlich klar geschnittenen Modulen auf FaaS-ähnlichem Granularitätsniveau. Diese Module können unabhängig entwickelt, getestet und deployt werden und bleiben dennoch als integrierte Gesamtanwendung („Modulith") lauffähig.

Die Modularisierung endet dabei nicht im Backend: Auch das Frontend folgt denselben Prinzipien und wird aus austauschbaren Modulen zusammengesetzt. Anhand einer konkreten Architektur und Umsetzung zeigt der Vortrag, wie hochdynamische Benutzerlandschaften über Feature- und Permission-Flags entstehen, wie fein-granulare Rollbacks realisiert werden und wie sich Anwendungen gezielt extern erweitern lassen.

Der Talk richtet sich an Architekt:innen und Entwickler:innen, die große Webanwendungen langfristig wartbar, flexibel und beherrschbar gestalten möchten – ohne den Overhead klassischer Microservice-Landschaften.

👉 [Slides](https://www.slideshare.net/slideshow/adc-2026-beyond-microservices-hyper-modularity-regensburg/287413232)
