# Projektname

## Technische Spezifikation im Programmierprojekt

**MitarbeiterInnen:**
- Yazan Al Hefawi
- David Wolf
- Ahmed Al-amwi
- Julian Faber
- Rolf Philip Maximilian Faber

## Inhaltsverzeichnis

[TOC]

 <!-- **Anmerkung:**  
> Mit der hier vorgegebenen Gliederung haben Sie einen ausführlichen Rahmen zur Planung Ihres Projektes.  
> Entfernen Sie bei der Bearbeitung des Dokumentes allen Fülltext und Kommentare.  
>  
> Bitte versuchen Sie, möglichst alle Abbildungen in guter (=lesbarer) Qualität direkt in das Dokument einzufügen. 
> Wenn möglich, ist hier die Verwendung von Vektorgrafikformaten (SVG) für Diagramme zu bevorzugen. Die lässt sich auch direkt im Markdown-Dokument einbinden. 
> In Einzelfällen können Sie sehr komplexe Darstellungen als separate Dateien im Verzeichnis ablegen.
-->

## 1. Visionen und Ziele

<!--Beschreiben Sie die Visionen und Ziele für das Programmierprojekt.  
Stellen Sie dabei die wichtigsten Punkte im Kontext des Systems dar und beschreiben Sie aus Anbietersicht den Nutzen, der mit dem zu realisierenden System erzielt werden soll.  -->

**Leitfragen:**
- **Warum bauen Sie diese Lösung?**  <br>
Unsere Anwendung bündelt Information an einen Ort und stellt sie übersichtlich auf einer interaktiven karte dar so können nutzer spontan sehen was gerade in der nähe passiert egal ob konzert, Austellung oder Straßenfest.
- **Welches Problem wollen Sie lösen?**  <br>
Wir wollen mit so wenig aufwand wie möglich sichtbar machen welche Events in der Nähe stattfinden. 
- **Was muss man dafür verstehen?**  <br>
Datenbanken, Serververwaltung, Api Anbindungen, Windows Forms, C#, Datenverarbeitung

<!-- Hier zeigt der Anbieter, dass er das Problem des Auftraggebers verstanden hat und die wesentlichen Punkte auch in der richtigen Priorisierung erfasst hat.
-->
## 2. Anforderungsanalyse

### 2.1 Funktionale Anforderungen / Use-Cases

<!--
Beschreiben Sie die wesentlichen funktionalen Anforderungen bzw. Use-Cases Ihres Systems. In diesem Abschnitt dreht sich alles um Anforderungen aus
Nutzersicht. Eine Definition von internen Abläufen ist hier nicht sinnvoll.
Erstellen Sie ein Use-Case-Diagramm sowie eine Tabelle mit einer Beschreibung der funktionalen Anforderungen.  

**Hinweise:**
- Wenn Sie mehr als 15 Use Cases haben, beschränken Sie sich in der Tabelle auf die kompliziertesten 15.  
- Optional: wichtige Prozesse als Prozessdiagramm festhalten.  
- Legen Sie fest, welches Teammitglied für welchen Use Case verantwortlich ist.  
- Nummerieren Sie alle Anforderungen (damit Sie sich in Abschnitt 4 darauf beziehen können).

**Empfohlene Aufgabenverteilung:** Nicht nach Architekturkomponente, sondern nach Funktionalität/Use Case.

Beispiel:
- A implementiert „Bild Erkennen“ inkl. Frontend/KI  
- B kümmert sich um die Nutzerverwaltung inkl. Datenbasis  
- C ist zuständig für Frontend
-->
Die Anwendung "Event-Map" ermöglicht es Nutzerinnen und Nutzern Veranstaltungen in Berlin auf einer interaktiven Karte zu sehen.
Die Nutzerinnen und Nutzer können sich bei Bedarf detaillierte Informationen zu den einzelnen Veranstaltungen anzeigen lassen, wenn sie ein Event auf der Karte auswählen.

Registrierte Nutzerinnen und Nutzer haben zusätzlich die Möglichkeit, eigene Events zu erstellen, die anschließend für alle anderen Nutzer sichtbar sind. Andere registrierte Nutzer können sich auf diese Events registrieren, um Ihre Teilnahme zu bestätigen.

### Use-Case-Diagramm
![Use Case Diagramm](img/UseCase.png)

### Beschreibung der Use Cases
Die Akteure sind hierarchisch gegliedert:

**Guest**

- Kann grundlegende Funktionen nutzen
- Karte mit Events sehen
- Eventinformationen sehen
- Events nach Datum und Kategorie filtern
- Standort anzeigen lassen
- kann sich anmelden oder registrieren und wird dadurch ein registered User
- kann sich zum Zielevent navigieren lassen

**registered User**
- kann alles was ein Guest kann
- eigene Events erstellen
- eigene Events löschen
- auf Events registrieren

**Admin**
- kann alles was ein registered User kann
- registered User sehen
- registered User bannen
- Events von registered Usern löschen

|Priorität| Wunsch/Forderung | Funktion | Definition|
|---------|------------------|----------|-----------|
|sehr hoch|F| Karte mit Events sehen| zeigt alle öffentlichen Events in der  Oberfläche auf der Karte an |
|hoch|F|Eventinformationen bereitstellen| Informationen zu Veranstaltungsort, Datum und Verlinkung auf Website des Events (falls vorhanden)|
|sehr hoch|F| Eventfilter | verbesserte Suche zu den Veranstaltungen durch Filterung nach Datum und Veranstaltungsort |
|hoch|F| Standortfunktion | zeigt den Nutzerstandort auf der Karte an|
|mittel|W| Registrierfunktion | es gibt Guests, registrierte User und Admins mit jeweils verschiedenen Rechten |
|mittel|W| Events selber erstellen / löschen | registrierte User und Admins haben das Recht selber Events zu erstellen, diese werden dann auch auf der Karte abgebildet.|
|mittel|W| Registrierung auf User Events | registrierte User oder Admins können sich auf Events registrieren, welche von anderen registrierten Usern erstellt wurden |
|niedrig|W| Administrationsfunktion| Admins haben das Recht registrierte User zu bannen oder deren erstellte Events zu löschen|
|hoch|W| Datenbank | Daten wie Accountinformationen, Events welche von registrierten Usern erstellt wurden und die Registrierung auf diese Events werden in einer Datenbank erfasst und von dort aus abgerufen
|sehr niedrig|W| Navigationsfunktion | Nutzer können sich zu ihrem selbst gewählten Zielevent navigieren lassen


### 2.2 Nicht-funktionale Anforderungen

- Das System wird nur für Windows 10/11 entwickelt.
- Die bereitgestellten Eventinformationen stammen von externen Drittanbietern. Es kann keine Gewähr für die Korrektheit, Vollständigkeit oder Aktualität dieser Daten übernommen werden
- Aufgrund begrenzter Entwicklungszeit und -ressourcen kann nicht gewährleistet werden, dass das System vollständig fehlerfrei ist.
- Das System zeigt ausschließlich Eventdaten aus dem Raum Berlin an.
Eine Darstellung von Veranstaltungen außerhalb dieser Region ist nicht vorgesehen.
- Das System wird im Rahmen eines studentischen Projektes entwickelt, daher werden keine erhöhten Sicherheitsstandards gewährleistet. Das System ist nicht für den Umgang mit sensiblen oder personenbezogenen Daten geeignet.

<!-- Führen Sie alle nicht-funktionalen Anforderungen Ihres Systems auf.  
Beispiele: Betriebssystem, Antwortzeiten, Performancegrenzen.

**Schreiben Sie konkret und realistisch:**

**Nicht so:**
- „Unser System soll skalierbar und sicher sein.“ (Was heißt das denn?) 
- „Unser System soll auf allen Betriebssystemen laufen“ (völlig unrealistisch)

**Besser:**
- Die Bilderkennung soll nicht länger als 10 Sek. dauern bei min. 51 % Accuracy.  
- Das System wird nur für Windows Edge entwickelt. Safari wird nicht unterstützt.  
- Die Bedienung wird nur für einen Nutzer unterstützt.  
- Nutzereingaben werden nicht auf Korrektheit überprüft.
- Der Prozess soll in 1 Minute abschließbar sein, darüber hinaus werden keine Bemühungen unternommen, die Geschwindigkeit zu verbessern.
-->
### 2.3 Risiken

 <!--
Welche Maßnahmen können Sie ergreifen, um die Risiken zu reduzieren?  
Stellen Sie dies in einer Tabelle dar.

**Beispiele:** -->

| Risiko | Maßnahme |
|--------|-----------|
| Missverständliche Kommunikation | Einmal in der Woche zusammensetzen |
| Teil des Codes Funktioniert nicht | Team Absprache für Fehlersuche. |
| Schnittstellen nicht verfügbar | Fallback auf ausweich Schnitstellen. |
| Richtige Rechteverteilung der Akteure. |Internet Recherche ggf. Absprache mit Team|
|Flüssiges wiedergeben der Karte|Passende Einbindungsmethode wählen (GMap.net, Leaflet, MapLibre, …)|
|Eventmarker auf der Karte anzeigen   |Internet Recherche ggf. Absprache mit Team|
|Eventmarker Interaktion|Internet Recherche ggf. Absprache mit Team|
|Zeit zur Umsetzung zu Knapp| Auf Wunschfeatures verzichten.   |


### 2.4 GUI

<!-- Erstellen Sie ein Mockup Ihrer GUI.  
Zeichnen Sie die wichtigen Oberflächen und beschreiben Sie deren Funktion.

**Hinweise:**
- Jeder weiß, wie ein Login aussieht – konzentrieren Sie sich auf spezifische Teile.  
- Nutzen Sie Tools wie PowerPoint, Figma, Inkscape, Paint oder WPF.  
- Denken Sie an Usability und Konsistenz mit dem Use-Case-Diagramm.  
- Vermeiden Sie, dass ein Teammitglied nur GUI „malt“ ohne zu programmieren. -->

![Karte](img/EventMap_Karte.png) <br>
![Registrieren](img/EventMap_Registrieren.png) <br>
![Anmelden](img/EventMap_Anmelden.png) <br>
![Event Info](img/EventMap_Info.png) <br>
![Eigenes Event Info](img/EventMapt_Info_Eig.png) <br>
![Event Erstellen](img/EventMap_Erstellen_2.png) <br>
![Erinnerungen](img/EventMap_Erinnerung.png)

## 3. Realisierung

### 3.1 Komponenten
- APIs ([Daten.Berlin.de](https://daten.berlin.de/) / [Ticketmaster](https://developer.ticketmaster.com/products-and-docs/apis/discovery-api/v2/) )
- Fallback APIs ([Eventbrite](https://www.eventbrite.com/platform/api#/introduction/about-our-api))

![Komponentendiagramm](img/Komponentendiagramm.png)

<!-- Legen Sie die zu erstellenden Komponenten fest und ordnen Sie sie den Teammitgliedern zu.  
Erstellen Sie ggf. ein Komponentendiagramm und zeigen Sie Abhängigkeiten auf.  
Falls Sie externe Tools oder Bibliotheken verwenden, fügen Sie Zitate und Begründungen hinzu, warum Sie Tool A statt B gewählt haben. -->


### 3.2 Interne Schnittstellen / Klassendiagramm
![Klassendiagramm](img/Klassendiagramm.png)

<!-- ![Klassendiagramm](concept/Klassendiagramm.png)

### Finale Version mit allen Features

![Klassendiagramm](concept/Bild_klassendiagramm_31.10.png) -->

<!-- Erstellen Sie ein Klassendiagramm, um die Schnittstellen zu spezifizieren. 
Überlegen Sie, welche Funktionen von welcher Klasse bereitgestellt werden müssen.  
Übertragen Sie Ihr Klassendiagramm außerdem in Code im GitLab – legen Sie entsprechend Ihres Entwurfs die notwendigen Dateien, Methoden, Felder etc. an. Die Methoden bleiben natürlich noch leer, Sie füllen den Entwurf später. Nutzen Sie diese Arbeit auch, um Ihren theoretischen Entwurf auf Sinnhaftigkeit zu prüfen.

Das Klassendiagramm ist „ernst gemeint“ und stellt eine fundamentale Vorarbeit dar. Es ist vielleicht der „härteste“ Teil der technischen Spezifikation. Lagern Sie diese Aufgabe nicht an ein Teammitglied aus – stattdessen sollte jedes Teammitglied hier die notwendigen Methoden und Klassen für „seine“ Funktionalität einfügen (Use Cases!). Dies erfordert intensive Detailabsprachen und viel Zeitaufwand. Dieser lohnt sich aber. Durch gute Vorarbeit können Sie sich hier sehr, sehr viel Zeit und Ärger in den folgenden Wochen ersparen.

**Hinweise:**
- Arbeiten Sie gemeinsam am Diagramm – es ist zentrale Vorarbeit für die späteren Phasen.  
- Gute Planung spart später viel Zeit.  
- Nutzen Sie sinnvolle Entwurfsmuster (siehe Vorlesung Programmierung 2).
- Für die Diagrammerstellung können Sie auch gern PlantUML nutzen (direkte Einbindung beim HTW gitlab leider noch nicht möglich). -->

### 3.3 Externe Schnittstellen



| Schnittstelle | Art | Typ der Implementierung | Verantwortliche Komponente |
|----------------|-----|--------------------------|-----------------------------|
| Datenbank | SQL | Db-Zugriff | MYSQL |
| API-Anbindung | Serveranwendung | HTTP-Zugriff | NetworkController |

## 4. Entwicklungs- und Teststrategie

<!-- Definieren Sie Ihre Entwicklungs- und Teststrategie für Phase 2.  -->

<!-- **Aspekte:**
- Verwendung von Unit-Tests oder Funktionstests je Use Case  
- Branching-Strategie (z. B. mehrere Branches, klare Namenskonventionen, wann wird ein Merge durchgeführt)  
- Kommunikationsstruktur im Team, Zeitplan und Meilensteine: Notieren Sie hier auch möglichst konkret, wie Sie Ihre Kommunikation organisieren. Wann treffen Sie sich und wo? Was sind wichtige Meilensteine? Welchen (groben) Zeitplan haben Sie? Wann und wie wird die Einhaltung des Zeitplans überprüft? -->

**Teststrategie:**

- Unit-Test zum Prüfen der Funktionen.

**Branching-Strategie:**

- Klare Namenskonvention <br>
<pre> 
 Git Branch Struktur 
 ├── main # Produktions- / Release-Branch 
 │ 
 └── test # Integrations- / Test-Branch 
        │ 
        ├── Yazan # Entwickler-Branches
        ├── David  
        ├── Ahmed 
        ├── Julian 
        └── Philip 
 </pre>

**Teamkommunikation und Zeitplanung:**


- Wöchentliche Meetings: Jeden Donnerstag um 09:00 Uhr machen wir ein Team-Meeting, in dem wir der Fortschritt der letzten Woche besprechen und die Aufgaben für die kommende Woche festlegen werden.
- Stand-Ups: Alle 1-2 Tage kurze Online-Check über WhatsApp oder  Discord , um Updates auszutauschen und eventuelle Hindernisse frühzeitig zu verhindern.


**Meinlensteine:**

| Funktion | Termin | Verantwortlicher |
|----------------|-----|--------------------------|
| GUI Darstellung | 16.11.2025 | Julian |
| Karte einbinden | 16.11.2025 | David | 
| Event Datenbank aufsetzen u. einbinden | 23.11.2025 | Philip |
| API einbinden | 23.11.2025 | Philip | 
| Marker erstellen u. anzeigen | 16.11.2025 | David |
| Filter Funktionen hinzufügen | 30.11.2025 | Julian | 
| Infotafeln Infos zuweisen | 30.11.2025 | Julian |
| Eigenen Standort anzeigen | 07.12.2025 | David |
| User  Datenbank aufsetzen u. einbinden | 07.12.2025 | Philip |
| Account erstellen/ anmelden | 07.12.2025 | Yazan |
| Events erstellen | 14.12.2025 | Ahmed |
| Erstellte Events anzeigen | 14.12.2025 | Ahmed |
| Infotafel eigener Events anzeigen | 14.12.2025 | Yazan |
| Bei Events anmelden | 21.12.2025 | Ahmed |
| Weiterleitung Route | 21.12.2025 | Yazan |

<!-- **Vermeiden Sie Branches nach Namen!**

❌ `Branch_Alphonso`  
✅ `Branch_DB_init`, `Branch_Login_Button`, `Branch_User_Profile`
-->
## 5. Kooperationen, Zeitschiene und Verwertungsplan

- Arbeiten Sie mit anderen Teams oder Studiengängen zusammen?  
Eine Zusammenarbeit mit anderen Teams oder Studiengängen ist nicht vorgesehen. Alle Projektaufgaben werden eigenständig innerhalb des eigenen Teams durchgeführt.
<!-- - Erstellen Sie einen Meilensteinplan (welche Funktion bis wann, durch wen?).  -->
- Beschreiben Sie einen Verwertungsplan: Was passiert nach Projektende?  
Veröffentlichung im privaten GitHub zur Portfolio-Erweiterung
Die Software wird in einem privaten GitHub-Repository veröffentlicht. Ziel dieser Veröffentlichung ist es, unsere Programmierkenntnisse und Projekterfahrungen zu dokumentieren. Das Repository dient als Referenz für zukünftige Bewerbungen und kann von allen Teammitgliedern in ihren Lebensläufen aufgeführt werden, um ihre technischen Fähigkeiten zu belegen.

- Lizenz:
Für Event Map wird die MIT-Lizenz verwendet. Diese Open-Source-Lizenz erlaubt die freie Nutzung, Änderung und Weitergabe des Quellcodes, solange der ursprüngliche Urheber genannt wird.
Damit bleibt das Projekt offen für zukünftige Weiterentwicklungen durch Studierende oder andere Entwickler, während die Urheberrechte des Teams erhalten bleiben. 


<!-- ## Letzter Check

✅ Sind alle Use Cases aus dem Diagramm im Klassendiagramm enthalten?  
✅ Passen GUI und Komponenten zusammen?  
✅ Rechtschreibung und konsistente Namen geprüft?

> Ihre Spezifikation ist eine ernsthafte Planung — behandeln Sie sie so!  
> Änderungen während der Entwicklung sind normal, aber Ihre Spec dient als verbindliche Grundlage.

Werfen Sie die Spec nicht weg, die ist „ernst gemeint“: es ist völlig okay und normal, wenn am Ende des Semesters eine Klasse dann doch anders aussieht als ursprünglich geplant. Dennoch ist Ihre Spec eine ernst gemeinte Planung, an die Sie sich grundsätzlich halten sollten. In der Berufswelt stellt eine Spec einen Vertrag mit Ihrem Auftraggeber dar, der eine Einhaltung aller Versprechen im Dokument verlangt! Insbesondere sollten Sie Ihre Priorisierung, Ihren Meilensteinplan und Ihre Testing- und Verwertungsstrategie nicht aus den Augen verlieren – bzw. von vornherein so schreiben, dass Sie sich wirklich daran halten (können). -->