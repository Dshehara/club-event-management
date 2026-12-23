CREATE DATABASE IF NOT EXISTS club_event_db
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE club_event_db;

CREATE TABLE IF NOT EXISTS Clubs (
    Id INT NOT NULL AUTO_INCREMENT,
    Name VARCHAR(100) NOT NULL,
    Description VARCHAR(500) NOT NULL DEFAULT '',
    PRIMARY KEY (Id),
    UNIQUE (Name)
);