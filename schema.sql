PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS Users (
    UserId      INTEGER PRIMARY KEY AUTOINCREMENT,
    Username    TEXT    NOT NULL UNIQUE,
    Salt        BLOB    NOT NULL,
    Hash        BLOB    NOT NULL,
    CreatedAt   TEXT    NOT NULL DEFAULT (datetime('now'))
);

CREATE TABLE IF NOT EXISTS Tickets (
    TicketId    INTEGER PRIMARY KEY AUTOINCREMENT,
    Title       TEXT    NOT NULL,
    Category    TEXT    NOT NULL,
    Priority    TEXT    NOT NULL,
    Status      TEXT    NOT NULL DEFAULT 'Open',
    CreatedBy   TEXT    NOT NULL,
    CreatedAt   TEXT    NOT NULL DEFAULT (datetime('now'))
);

CREATE TABLE IF NOT EXISTS TicketSteps (
    StepId          INTEGER PRIMARY KEY AUTOINCREMENT,
    TicketId        INTEGER NOT NULL,
    StepOrder       INTEGER NOT NULL,
    StepDescription TEXT    NOT NULL,
    IsCompleted     INTEGER NOT NULL DEFAULT 0,
    FOREIGN KEY (TicketId) REFERENCES Tickets(TicketId) ON DELETE CASCADE
);
