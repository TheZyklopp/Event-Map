-- MySQL schema for Event-Map

CREATE DATABASE IF NOT EXISTS eventmapdb
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE eventmapdb;

CREATE TABLE IF NOT EXISTS Events (
    -- Identifikatoren
    Id                VARCHAR(100)  NOT NULL,
    Source            VARCHAR(50)   NOT NULL,
    OriginalId        VARCHAR(100)  NULL,

    -- Allgemeine Event-Daten
    Name              VARCHAR(500)  NOT NULL,
    Category          VARCHAR(100)  NULL,
    SubCategory       VARCHAR(100)  NULL,
    Artist            VARCHAR(200)  NULL,

    -- Standort / Venue
    VenueName         VARCHAR(255)  NULL,
    Street            VARCHAR(255)  NULL,
    ZipCode           VARCHAR(20)   NULL,
    City              VARCHAR(100)  NULL,
    Country           VARCHAR(100)  NOT NULL DEFAULT 'DE',

    -- Kartenposition selber generiert
    Lat               DOUBLE        NULL,     -- X = Breitengrad
    `Long`            DOUBLE        NULL,     -- Y = Längengrad

    -- Kartenposition aus internet
    Latitude          DOUBLE        NULL,     -- X = Breitengrad
    Longitude         DOUBLE        NULL,     -- Y = Längengrad

    -- Zeitliche Infos
    StartDateTime     DATETIME      NULL,
    EndDateTime       DATETIME      NULL,
    TimeInfoRaw       VARCHAR(500)  NULL,

    -- Kontakt & Web
    Url               VARCHAR(500)  NULL,
    Email             VARCHAR(255)  NULL,
    Organizer         VARCHAR(255)  NULL,

    -- Beschreibung & Extras
    Accessibility     VARCHAR(255)  NULL,
    Description       TEXT          NULL,

    -- System-Info
    LastUpdatedUtc    DATETIME      NULL DEFAULT (UTC_TIMESTAMP()),

    PRIMARY KEY (Id),
    KEY IX_Events_OriginalId (OriginalId)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE IF NOT EXISTS RegisteredUsers (
    UserId       INT          NOT NULL AUTO_INCREMENT,
    Name         VARCHAR(100) NOT NULL,
    Email        VARCHAR(255) NOT NULL,
    PasswordHash VARCHAR(255) NOT NULL,
    Role         VARCHAR(50)  NOT NULL DEFAULT 'RegisteredUser',

    PRIMARY KEY (UserId),
    UNIQUE KEY UX_RegisteredUsers_Email (Email)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE IF NOT EXISTS UserCreatedEvents (
    EventId          INT          NOT NULL AUTO_INCREMENT,
    Title            VARCHAR(255) NULL,
    Description      TEXT         NULL,
    Latitude         DOUBLE       NOT NULL,
    Longitude        DOUBLE       NOT NULL,
    EventDate        DATETIME     NOT NULL,
    Category         VARCHAR(100) NULL,
    Link             VARCHAR(500) NOT NULL DEFAULT '',
    CreatedByUserId  INT          NOT NULL,
    ParticipantLimit INT          NOT NULL DEFAULT 0,

    PRIMARY KEY (EventId),
    KEY IX_UserCreatedEvents_CreatedByUserId (CreatedByUserId),
    CONSTRAINT FK_UserCreatedEvents_RegisteredUsers
        FOREIGN KEY (CreatedByUserId)
        REFERENCES RegisteredUsers (UserId)
        ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE IF NOT EXISTS UserEventParticipants (
    UserId INT NOT NULL,
    EventId INT NOT NULL,

    PRIMARY KEY (UserId, EventId),
    KEY IX_UserEventParticipants_EventId (EventId),
    CONSTRAINT FK_UserEventParticipants_RegisteredUsers
        FOREIGN KEY (UserId)
        REFERENCES RegisteredUsers (UserId)
        ON DELETE CASCADE,
    CONSTRAINT FK_UserEventParticipants_UserCreatedEvents
        FOREIGN KEY (EventId)
        REFERENCES UserCreatedEvents (EventId)
        ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
