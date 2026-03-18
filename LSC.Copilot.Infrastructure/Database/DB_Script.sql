use [master]
go

IF NOT EXISTS (SELECT 1 FROM sys.databases WHERE name = 'LearnSmartCodingCopilotDemo')
BEGIN
    -- Create the database
    CREATE DATABASE LearnSmartCodingCopilotDemo;
END
ELSE
BEGIN
   DROP DATABASE LearnSmartCodingCopilotDemo;
END

Go
use LearnSmartCodingCopilotDemo
go

CREATE TABLE dbo.Videos (
  VideoId         NVARCHAR(32)  NOT NULL PRIMARY KEY,
  Title           NVARCHAR(300) NOT NULL,
  [Description]   NVARCHAR(MAX) NOT NULL,
  VideoUrl        NVARCHAR(500) NOT NULL,
  ThumbnailUrl    NVARCHAR(500) NOT NULL,
  PublishedAt     DATETIMEOFFSET(0) NOT NULL,

  -- optional future-friendly fields
  ChannelId       NVARCHAR(64) NULL,
  ChannelName     NVARCHAR(200) NULL,
  IsActive        BIT NOT NULL CONSTRAINT DF_Videos_IsActive DEFAULT (1),

  CreatedAt       DATETIMEOFFSET(0) NOT NULL CONSTRAINT DF_Videos_CreatedAt DEFAULT SYSUTCDATETIME(),
  UpdatedAt       DATETIMEOFFSET(0) NOT NULL CONSTRAINT DF_Videos_UpdatedAt DEFAULT SYSUTCDATETIME()
);

CREATE INDEX IX_Videos_PublishedAt ON dbo.Videos(PublishedAt DESC);
CREATE INDEX IX_Videos_Title ON dbo.Videos(Title);


CREATE TABLE dbo.ContentSources (
  SourceId      UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
  SourceType    TINYINT NOT NULL,   -- 1=YouTubeVideo, 2=Pdf, 3=Ppt, 4=Note, etc.
  ExternalId    NVARCHAR(64) NULL,  -- for videos: VideoId
  Title         NVARCHAR(300) NULL,
  Url           NVARCHAR(700) NULL,
  CreatedAt     DATETIMEOFFSET(0) NOT NULL DEFAULT SYSUTCDATETIME()
);

CREATE UNIQUE INDEX UX_ContentSources_Type_ExternalId
ON dbo.ContentSources(SourceType, ExternalId)
WHERE ExternalId IS NOT NULL;


CREATE TABLE dbo.ContentChunks (
  ChunkId        UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
  SourceId       UNIQUEIDENTIFIER NOT NULL,
  ChunkIndex     INT NOT NULL,
  ChunkText      NVARCHAR(MAX) NOT NULL,
  ChunkHash      VARBINARY(32) NOT NULL, -- SHA-256 for dedupe/re-embed
  TokenEstimate  INT NULL,

  -- citations
  StartOffset    INT NULL,  -- optional
  EndOffset      INT NULL,  -- optional
  PageNumber     INT NULL,  -- for PDFs
  SlideNumber    INT NULL,  -- for PPT

  CreatedAt      DATETIMEOFFSET(0) NOT NULL DEFAULT SYSUTCDATETIME(),

  CONSTRAINT FK_ContentChunks_ContentSources
    FOREIGN KEY (SourceId) REFERENCES dbo.ContentSources(SourceId) ON DELETE CASCADE
);

CREATE UNIQUE INDEX UX_ContentChunks_Source_ChunkIndex
ON dbo.ContentChunks(SourceId, ChunkIndex);

CREATE INDEX IX_ContentChunks_SourceId
ON dbo.ContentChunks(SourceId);

CREATE TABLE dbo.ChunkEmbeddings (
  ChunkId       UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
  EmbeddingModel NVARCHAR(100) NOT NULL,
  Dimensions    INT NOT NULL,
  Vector        VARBINARY(MAX) NOT NULL,   -- float32[] bytes
  CreatedAt     DATETIMEOFFSET(0) NOT NULL DEFAULT SYSUTCDATETIME(),

  CONSTRAINT FK_ChunkEmbeddings_ContentChunks
    FOREIGN KEY (ChunkId) REFERENCES dbo.ContentChunks(ChunkId) ON DELETE CASCADE
);




CREATE TABLE dbo.CopilotUserPreferences (
  UserId        NVARCHAR(100) NOT NULL PRIMARY KEY, -- later from Entra External ID
  Language      NVARCHAR(10) NOT NULL,              -- auto|en|ta
  ResponseMode  NVARCHAR(30) NOT NULL,              -- recommend_only|answer_plus_recommend
  CreatedAt     DATETIMEOFFSET(0) NOT NULL DEFAULT SYSUTCDATETIME(),
  UpdatedAt     DATETIMEOFFSET(0) NOT NULL DEFAULT SYSUTCDATETIME()
);


CREATE TABLE dbo.CopilotQueries (
  QueryId       UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
  UserId        NVARCHAR(100) NULL,
  Question      NVARCHAR(2000) NOT NULL,
  Language      NVARCHAR(10) NOT NULL,
  ResponseMode  NVARCHAR(30) NOT NULL,
  CreatedAt     DATETIMEOFFSET(0) NOT NULL DEFAULT SYSUTCDATETIME()
);

CREATE INDEX IX_CopilotQueries_CreatedAt ON dbo.CopilotQueries(CreatedAt DESC);