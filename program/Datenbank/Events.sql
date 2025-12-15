CREATE TABLE Events (
    -- Identifikatoren
    Id                NVARCHAR(100)  NOT NULL PRIMARY KEY,
    Source            NVARCHAR(50)   NOT NULL,
    OriginalId        NVARCHAR(100)  NULL,

    -- Allgemeine Event-Daten
    Name              NVARCHAR(500)  NOT NULL,
    Category          NVARCHAR(100)  NULL,
    SubCategory       NVARCHAR(100)  NULL,
    Artist            NVARCHAR(200)  NULL,

    -- Standort / Venue
    VenueName         NVARCHAR(255)  NULL,
    Street            NVARCHAR(255)  NULL,
    ZipCode           NVARCHAR(20)   NULL,
    City              NVARCHAR(100)  NULL,
    Country           NVARCHAR(100)  NULL DEFAULT 'DE',

        -- Kartenposition selber generiert
    Lat               FLOAT          NULL,     -- X = Breitengrad
    Long              FLOAT          NULL,     -- Y = Längengrad

    -- Kartenposition aus internet
    Latitude          FLOAT          NULL,     -- X = Breitengrad
    Longitude         FLOAT          NULL,     -- Y = Längengrad

    -- Zeitliche Infos
    StartDateTime     DATETIME2      NULL,
    EndDateTime       DATETIME2      NULL,
    TimeInfoRaw       NVARCHAR(500)  NULL,

    -- Kontakt & Web
    Url               NVARCHAR(500)  NULL,
    Email             NVARCHAR(255)  NULL,
    Organizer         NVARCHAR(255)  NULL,

    -- Beschreibung & Extras
    Accessibility     NVARCHAR(255)  NULL,
    Description       NVARCHAR(MAX)  NULL,

    -- System-Info
    LastUpdatedUtc    DATETIME2      NULL DEFAULT SYSUTCDATETIME()
);
