CREATE TABLE Player (
    PlayerId INT IDENTITY PRIMARY KEY,
    PlayerName NVARCHAR(50),
    TeamName NVARCHAR(50)
);

CREATE TABLE SingleplayerMatch (
    MatchId INT IDENTITY PRIMARY KEY,
    MatchDate DATETIME,
    Target INT,

    PlayerId INT,
    WinnerPlayerId INT NULL,

    FOREIGN KEY (PlayerId) REFERENCES Player(PlayerId),
    FOREIGN KEY (WinnerPlayerId) REFERENCES Player(PlayerId)
);

CREATE TABLE MultiplayerMatch (
    MatchId INT IDENTITY PRIMARY KEY,
    MatchDate DATETIME,
    Target INT,

    Player1Id INT,
    Player2Id INT,
    WinnerPlayerId INT NULL,

    FOREIGN KEY (Player1Id) REFERENCES Player(PlayerId),
    FOREIGN KEY (Player2Id) REFERENCES Player(PlayerId),
    FOREIGN KEY (WinnerPlayerId) REFERENCES Player(PlayerId)
);

CREATE TABLE SingleplayerScore (
    ScoreId INT IDENTITY PRIMARY KEY,
    MatchId INT,

    PlayerRuns INT,
    PlayerWickets INT,
    PlayerBalls INT,

    ComputerRuns INT,
    ComputerWickets INT,
    ComputerBalls INT,

    FOREIGN KEY (MatchId) REFERENCES SingleplayerMatch(MatchId)
);

CREATE TABLE MultiplayerScore (
    ScoreId INT IDENTITY PRIMARY KEY,
    MatchId INT,

    Player1Runs INT,
    Player1Wickets INT,
    Player1Balls INT,

    Player2Runs INT,
    Player2Wickets INT,
    Player2Balls INT,

    FOREIGN KEY (MatchId) REFERENCES MultiplayerMatch(MatchId)
);

CREATE TABLE Batsman (
    BatsmanId INT IDENTITY PRIMARY KEY,
    PlayerId INT,
    MatchId INT,
    Runs INT,
    Balls INT,

    FOREIGN KEY (PlayerId) REFERENCES Player(PlayerId)
);

CREATE TABLE Bowler (
    BowlerId INT IDENTITY PRIMARY KEY,
    PlayerId INT,
    MatchId INT,
    Balls INT,
    Wickets INT,

    FOREIGN KEY (PlayerId) REFERENCES Player(PlayerId)
);

CREATE TABLE MOM (
    MOMId INT IDENTITY PRIMARY KEY,
    MatchId INT,
    PlayerId INT,
    Reason NVARCHAR(100),

    FOREIGN KEY (PlayerId) REFERENCES Player(PlayerId)
);

