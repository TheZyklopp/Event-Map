# EventMap – Database Setup (MySQL)

Dieses Projekt verwendet MySQL (siehe SQL-Syntax in `program/Infrastructure/Sql.cs`).

## Setup

1. Stelle sicher, dass ein MySQL-Server läuft.
2. Führe `Events.sql` aus (erstellt DB + Tabellen):

```bash
mysql -u <user> -p < Events.sql
```

3. Lege im Repo-Root eine `.env` an (siehe `.env.example`) und trage `EVENTMAP_DB_CONNECTION_STRING` ein.