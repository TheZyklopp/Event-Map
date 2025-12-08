# EventMap – Database Setup

Dieses Projekt verwendet eine einheitliche `Events`-Tabelle für Daten aus:

✔ Berlin CSV  
✔ Ticketmaster API  
✔ weitere Datenquellen in Zukunft

## Setup

1. Führe `01_Create_EventsTable.sql` auf dem SQL Server aus.
2. Bei späteren Updates jeweils neue Änderungsdateien in numerischer Reihenfolge ausführen.
3. Import-Skripte befinden sich unter `/Import`.

## Entscheidungen

- Nur EINE Event-Tabelle, um Datenquellen zu vereinheitlichen.