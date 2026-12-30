
-- Run once: MySQL 8.0 has no ADD COLUMN IF NOT EXISTS.

USE club_event_db;

ALTER TABLE `Events`
    ADD COLUMN RegisteredCount INT NOT NULL DEFAULT 0 AFTER Capacity;

CREATE TABLE IF NOT EXISTS EventRegistrations (
    Id INT NOT NULL AUTO_INCREMENT,
    UserId INT NOT NULL,
    EventId INT NOT NULL,
    RegisteredAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (Id),
    CONSTRAINT UQ_EventRegistrations_User_Event UNIQUE (UserId, EventId),
    CONSTRAINT FK_EventRegistrations_Users
        FOREIGN KEY (UserId) REFERENCES Users (Id) ON DELETE RESTRICT,
    CONSTRAINT FK_EventRegistrations_Events
        FOREIGN KEY (EventId) REFERENCES `Events` (Id) ON DELETE RESTRICT
);