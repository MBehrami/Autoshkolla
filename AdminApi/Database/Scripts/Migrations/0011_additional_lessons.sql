IF OBJECT_ID(N'dbo.AdditionalLessons', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[AdditionalLessons] (
        [AdditionalLessonId] INT IDENTITY(1,1) NOT NULL,
        [FirstName]          NVARCHAR(100) NOT NULL,
        [LastName]           NVARCHAR(100) NOT NULL,
        [PersonalNumber]     NVARCHAR(20)  NULL,
        [ContactNumber]      NVARCHAR(50)  NOT NULL,
        [CategoryId]         INT           NOT NULL,
        [InstructorId]       INT           NULL,
        [VehicleType]        NVARCHAR(20)  NULL,
        [PaymentMethod]      NVARCHAR(20)  NULL,
        [PracticalHours]     INT           NULL,
        [ServicePayment]     DECIMAL(18,2) NOT NULL DEFAULT 0,
        [AdditionalNotes]    NVARCHAR(MAX) NULL,
        [AddedBy]            INT           NOT NULL,
        [DateAdded]          DATETIME2     NOT NULL DEFAULT GETUTCDATE(),
        [LastUpdatedBy]      INT           NULL,
        [LastUpdatedDate]    DATETIME2     NULL,
        CONSTRAINT [PK_AdditionalLessons] PRIMARY KEY ([AdditionalLessonId])
    );
END
GO

IF OBJECT_ID(N'dbo.AdditionalLessonInstallments', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[AdditionalLessonInstallments] (
        [InstallmentId]        INT IDENTITY(1,1) NOT NULL,
        [AdditionalLessonId]   INT           NOT NULL,
        [InstallmentNumber]    INT           NOT NULL,
        [Amount]               INT           NOT NULL,
        [InstallmentDate]      NVARCHAR(20)  NULL,
        [AddedBy]              INT           NOT NULL,
        [DateAdded]            DATETIME2     NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT [PK_AdditionalLessonInstallments] PRIMARY KEY ([InstallmentId])
    );
END
GO

