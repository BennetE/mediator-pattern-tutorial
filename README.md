# Mediator Pattern

_Projekt von Tobias Dittmann und Bennet Eberhardt_

In der Softwareentwicklung definiert das Mediator-Muster ein Objekt, das die Interaktion einer Gruppe von Objekten kapselt. Letztendlich ist das Mediator-Muster ein Verhaltensmuster, mit dem man chaotische Abhängigkeiten zwischen Objekten reduzieren kann. Dies erfolgt indem sie nur über ein Mediatorobjekt zusammenarbeiten. 

### Analogie aus der realen Welt
Piloten von Flugzeugen, die sich dem Kontrollbereich eines Flughafens nähern oder ihn verlassen, kommunizieren nicht direkt miteinander. Stattdessen sprechen sie mit einem Fluglotsen, der in einem Tower in der Nähe der Landebahn sitzt. Ohne den Fluglotsen müssten die Piloten jedes Flugzeug in der Umgebung im Blick behalten und Lande- bzw. Startprioritäten mit vielen anderen Piloten koordinieren. Das würde sehr wahrscheinlich zu mehr Fehlern und damit auch zu mehr Unfällen führen.

### Das Beispiel Programm erklärt

Es simuliert, wie Flugfahrzeuge (Flugzeuge und Hubschrauber) mit einem Flugverkehrskontrollturm kommunizieren, um Start- und Landeerlaubnis zu erhalten.

Jede Komponente hat einen Verweis auf einen Mediator, der mit dem Typ der Mediator-Schnittstelle deklariert ist. Die Komponenten in diesem Fall wären die Flugfahrzeuge:

`private readonly IATC _atc;`

Das Mediator-Interface deklariert Methoden zur Kommunikation mit Komponenten.
```
 void RequestTakeoff(IAircraft aircraft);
 void RequestLanding(IAircraft aircraft);
 void NotifyCompleted(IAircraft aircraft);
```

Komponenten dürfen keine Kenntnis von anderen Komponenten haben. Wenn der Mediator die Benachrichtigung erhält, kann er den Absender leicht identifizieren, was möglicherweise ausreicht, um zu entscheiden, welche Komponente als Reaktion darauf ausgelöst werden soll.
```
public void RequestTakeoff(IAircraft aircraft)
```

## Real-World-Szenario

Ein typisches Real-World-Szenario ist ein großes Formular in einer Web-App, das viele UI-Komponenten hat (Buttons, Checkboxen, Textfelder).

Wenn jede Komponente direkt mit allen anderen „spricht“ (z. B. Checkbox A aktiviert Feld B, Button C prüft Feld D, Textfeld E setzt wieder Checkbox A zurück), wird das schnell unübersichtlich und fehleranfällig.

Stattdessen kann ein zentraler Form-Controller als Mediator dienen: Die Komponenten melden nur Ereignisse wie „Wert geändert“ oder „geklickt“, und der Mediator entscheidet dann, welche Felder aktiviert/deaktiviert werden, welche Validierung läuft und ob der Submit-Button gerade erlaubt ist.


## Aktivitätsdiagramm

![Aktivitätsdiagramm](Aktivitätsdiagramm-mediator.jpg)

## Sequenzdiagramm

```mermaid
sequenceDiagram
    autonumber
    participant P as UAL321 (Plane)
    participant H as CHOP123 (Helicopter)
    participant T as ATC (Mediator)

    activate P
    Note over T: RunwayStatus = Free

    P->>+T: TakeOff()<br/>RequestTakeoff(P)
    Note over T: RunwayStatus -> OccupiedForTakeoff (by P)
    T-->>P: Receive("Takeoff granted...")
    deactivate T
    deactivate P

    H->>+T: Land()<br/>RequestLanding(H)
    activate H
    Note over T: Runway occupied (Takeoff by P)
    T-->>H: Receive("Wait for clearance... Loop around.")<br/>(rejected/hold)
    deactivate T
    deactivate H

    P->>+T: CompletionNotification()<br/>NotifyCompleted(P)
    activate P
    Note over T: RunwayStatus -> Free<br/>[ATC]: Runway is now free.
    deactivate T
    deactivate P

    H->>+T: Land()<br/>RequestLanding(H)
    activate H
    Note over T: RunwayStatus -> OccupiedForLanding (by H)
    T-->>H: Receive("Landing granted...")
    deactivate T
    deactivate H

    H->>+T: CompletionNotification()<br/>NotifyCompleted(H)
    activate H
    Note over T: RunwayStatus -> Free<br/>[ATC]: Runway is now free.
    deactivate T
    deactivate H
```
