# Simple Support Ticket Tracker

<img width="1919" height="872" alt="image" src="https://github.com/user-attachments/assets/f9eef0ab-48e5-47a5-855c-b180441a9ff0" />

Eine kleine Blazor-Demo-App zur Verwaltung von Support-Tickets.

## Funktionen

- Dashboard mit Kennzahlen für offene, laufende und gelöste Tickets
- Ticket-Liste mit Status-Filter
- Neues Ticket per `EditForm` erstellen
- Tickets bearbeiten, löschen und Details ansehen
- Status direkt in der Liste ändern
- In-Memory-Datenhaltung ohne Datenbank

## Gezeigte Blazor-Grundlagen

- Routing mit mehreren Seiten
- Wiederverwendbare Razor Components
- `EditForm`, Data-Annotations-Validierung und `@bind`
- Dependency Injection mit einem In-Memory-Service
- EventCallbacks zwischen Parent- und Child-Komponenten

## Start

```powershell
dotnet run --project SimpleSupportTicketTracker\SimpleSupportTicketTracker.csproj --no-launch-profile --urls http://localhost:5282
```

Danach im Browser öffnen:

```text
http://localhost:5282
```
