namespace Event_Map.Infrastructure;

internal static class Sql
{
    internal static class Events
    {
        internal const string UpsertBerlin = @"INSERT INTO Events (
            Id, Source, OriginalId,
            Name, Category, SubCategory, Artist,
            VenueName, Street, ZipCode, City, Country,
            Lat, `Long`, Latitude, Longitude,
            StartDateTime, EndDateTime, TimeInfoRaw,
            Url, Email, Organizer,
            Accessibility, Description,
            LastUpdatedUtc
        )
        VALUES (
            @Id, @Source, @OriginalId,
            @Name, @Category, @SubCategory, @Artist,
            @VenueName, @Street, @ZipCode, @City, @Country,
            @Lat, @Long, @Latitude, @Longitude,
            @StartDateTime, @EndDateTime, @TimeInfoRaw,
            @Url, @Email, @Organizer,
            @Accessibility, @Description,
            UTC_TIMESTAMP()
        )
        ON DUPLICATE KEY UPDATE
            Source = VALUES(Source),
            OriginalId = VALUES(OriginalId),
            Name = VALUES(Name),
            Category = VALUES(Category),
            SubCategory = VALUES(SubCategory),
            Artist = VALUES(Artist),
            VenueName = VALUES(VenueName),
            Street = VALUES(Street),
            ZipCode = VALUES(ZipCode),
            City = VALUES(City),
            Country = VALUES(Country),
            Lat = VALUES(Lat),
            `Long` = VALUES(`Long`),
            Latitude = VALUES(Latitude),
            Longitude = VALUES(Longitude),
            StartDateTime = VALUES(StartDateTime),
            EndDateTime = VALUES(EndDateTime),
            TimeInfoRaw = VALUES(TimeInfoRaw),
            Url = VALUES(Url),
            Email = VALUES(Email),
            Organizer = VALUES(Organizer),
            Accessibility = VALUES(Accessibility),
            Description = VALUES(Description),
            LastUpdatedUtc = UTC_TIMESTAMP();";

        internal const string UpsertTicketmaster = @"INSERT INTO Events (
            Id, Source, OriginalId,
            Name, Category, SubCategory, Artist,
            VenueName, Street, ZipCode, City, Country,
            Latitude, Longitude,
            StartDateTime, EndDateTime, TimeInfoRaw,
            Url, Email, Organizer,
            Accessibility, Description,
            LastUpdatedUtc
        )
        VALUES (
            @Id, @Source, @OriginalId,
            @Name, @Category, @SubCategory, @Artist,
            @VenueName, @Street, @ZipCode, @City, @Country,
            @Latitude, @Longitude,
            @StartDateTime, @EndDateTime, @TimeInfoRaw,
            @Url, @Email, @Organizer,
            @Accessibility, @Description,
            UTC_TIMESTAMP()
        )
        ON DUPLICATE KEY UPDATE
            Name = VALUES(Name),
            Category = VALUES(Category),
            SubCategory = VALUES(SubCategory),
            Artist = VALUES(Artist),
            VenueName = VALUES(VenueName),
            Street = VALUES(Street),
            ZipCode = VALUES(ZipCode),
            City = VALUES(City),
            Country = VALUES(Country),
            Latitude = VALUES(Latitude),
            Longitude = VALUES(Longitude),
            StartDateTime = VALUES(StartDateTime),
            EndDateTime = VALUES(EndDateTime),
            Url = VALUES(Url),
            Accessibility = VALUES(Accessibility),
            Description = VALUES(Description),
            LastUpdatedUtc = UTC_TIMESTAMP();";

        internal const string UpdateCoordinatesById = @"UPDATE Events
        SET Latitude = @lat,
            Longitude = @lng,
            LastUpdatedUtc = UTC_TIMESTAMP()
        WHERE Id = @eventID;";

        internal const string SelectIdAll = @"SELECT Id FROM Events;";

        internal const string SelectStreetById = @"SELECT Street FROM Events WHERE Id = @eventId LIMIT 1;";

        internal const string SelectZipById = @"SELECT ZipCode FROM Events WHERE Id = @eventId LIMIT 1;";

        internal const string SelectLatLngById = @"SELECT Latitude, Longitude
        FROM Events
        WHERE Id = @eventID
        LIMIT 1;";

        internal const string SelectLatLngAll = @"SELECT Latitude, Longitude
        FROM Events
        WHERE Latitude IS NOT NULL AND Longitude IS NOT NULL;";

        internal const string SelectIdLatLngCategoryAll = @"SELECT Id, Latitude, Longitude, Category
        FROM Events
        WHERE Latitude IS NOT NULL AND Longitude IS NOT NULL;";

        internal const string SelectIdLatLngDatesCategoryAll = @"SELECT Id, Latitude, Longitude, StartDateTime, EndDateTime, Category
        FROM Events
        WHERE Latitude IS NOT NULL AND Longitude IS NOT NULL;";
    }

    internal static class EventInfo
    {
        internal const string SelectBerlin = @"SELECT Name, Category, Street, ZipCode, StartDateTime, EndDateTime, TimeInfoRaw, Url
        FROM Events
        WHERE (OriginalId = @OriginalId) OR (Id = @Id)
        ORDER BY (OriginalID = @OriginalId) DESC, (Id = @Id) DESC, StartDateTime DESC
        LIMIT 1;";

        internal const string SelectTicketmaster = @"SELECT Name, Category, Street, ZipCode, StartDateTime, EndDateTime, TimeInfoRaw, Url, Id, OriginalId, Source
        FROM Events
        WHERE Source = 'Ticketmaster' AND ((OriginalId = @OriginalId) OR (Id = @Id))
        ORDER BY (OriginalId = @OriginalId) DESC, (Id = @Id) DESC, StartDateTime DESC
        LIMIT 1;";
    }

    internal static class UserCreatedEvents
    {
        internal const string Insert = @"INSERT INTO UserCreatedEvents
        (Title, Description, Latitude, Longitude, EventDate, Category, Link, CreatedByUserId, ParticipantLimit)
        VALUES
        (@Title, @Description, @Latitude, @Longitude, @EventDate, @Category, @Link, @CreatedByUserId, @ParticipantLimit);
        SELECT LAST_INSERT_ID();";

        internal const string Delete = @"DELETE FROM UserCreatedEvents WHERE EventId = @id;";

        internal const string SelectAll = @"SELECT EventId, Title, Description, Latitude, Longitude,
               EventDate, Category, Link, CreatedByUserId
        FROM UserCreatedEvents;";

        internal const string SelectById = @"SELECT EventId, Title, Description, Latitude, Longitude,
               EventDate, Category, Link, CreatedByUserId
        FROM UserCreatedEvents
        WHERE EventId = @id
        LIMIT 1;";
    }

    internal static class UserEventParticipants
    {
        internal const string Insert = @"INSERT INTO UserEventParticipants (UserId, EventId)
        VALUES (@uid, @eid);";

        internal const string Delete = @"DELETE FROM UserEventParticipants
        WHERE UserId = @uid AND EventId = @eid;";

        internal const string CountByUserAndEvent = @"SELECT COUNT(*)
        FROM UserEventParticipants
        WHERE UserId = @uid AND EventId = @eid;";
    }

    internal static class RegisteredUsers
    {
        internal const string Insert = @"INSERT INTO RegisteredUsers (Name, Email, PasswordHash, Role)
        VALUES (@Name, @Email, @PasswordHash, @Role);";

        internal const string SelectById = @"SELECT Name, Email, PasswordHash, Role
        FROM RegisteredUsers
        WHERE UserId = @UserId;";

        internal const string DeleteById = @"DELETE FROM RegisteredUsers WHERE UserId = @UserId;";

        internal const string SelectCredentialsByEmail = @"SELECT UserId, PasswordHash, Role, Name
        FROM RegisteredUsers
        WHERE Email = @Email;";
    }
}
