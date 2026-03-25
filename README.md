# Event-Map

* Teammitglieder:
	1. Yazan Al Hefawi
	2. David Wolf
	3. Ahmed Al-amwi
	4. Julian Faber
	5. Rolf Philip Maximilian Faber
* Team: Team-Python
* Semester: Wintersemester 2025

Event-Map ist eine interaktive Anwendung, die Veranstaltungen in Berlin auf einer Karte darstellt.
Nutzer können Events in ihrer Nähe entdecken, detaillierte Informationen abrufen und sich bei Bedarf selbst registrieren oder eigene Veranstaltungen erstellen.
Das Ziel ist es, Event-Informationen aus verschiedenen Quellen zentral, übersichtlich und mit minimalem Aufwand bereitzustellen.

<img src="img/ProjektBild.png" alt="Project Logo" width="408">

## Übersicht

- ``concept/`` - Pflichtenheft/Spezifikation des Projektes
- ``program/`` - Visual Studio Projekt
- ``.gitignore`` - Git-Ignore 

## Installationsanweisungen

Windows 10 oder 11

.NET Framework / .NET 8 SDK

Internetverbindung (für API-Abfragen)

## Datenbank (MySQL) & sensible Konfiguration

Die Anwendung nutzt eine MySQL-Datenbank (z.B. lokal in Docker oder auf einem Server). Zugangsdaten/Passwörter sind **sensibel** und werden daher **nicht** im Repository gespeichert.

### .env anlegen

1. Datei `.env` im Repository-Root anlegen (wird von Git ignoriert).
2. Werte aus `.env.example` übernehmen und anpassen.

Benötigte Variable:

- `EVENTMAP_DB_CONNECTION_STRING` (MySqlConnector Connection String)

### Datenbank-Schema erstellen

Das Schema ist in `program/Datenbank/Events.sql` abgelegt.

Beispiel (MySQL Client installiert):

```bash
mysql -u <user> -p < program/Datenbank/Events.sql
```

## Erste Schritte

1. Programm starten

2. Karte öffnet sich automatisch mit allen verfügbaren Events in Berlin

![Bild1](img/ReadMe_Bild1.png)

3. Filter für Eventart und Datum auswählen

![Bild2](img/ReadMe_Bild2.png)
![Bild3](img/ReadMe_Bild3.png)

4. Klick auf einen Event-Marker → Details zum Event (Datum, Ort, Link)
![Bild4](img/ReadMe_Bild4.png)

5. Man könnte jetzt seinen Standort angeben und sich die Route anzeigen lassen
![Bild5](img/ReadMe_Bild5.png)
![Bild6](img/ReadMe_Bild6.png)

5. Registrierung/Login für zusätzliche Funktionen:  
	- Eigene Events erstellen  
	- Events löschen oder verwalten  
	- Teilnahme an Events bestätigen

![Bild7](img/ReadMe_Bild7.png)
![Bild8](img/ReadMe_Bild8.png)

