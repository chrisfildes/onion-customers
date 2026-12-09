CREATE TABLE [Customers].[Customers]
(
    [CustomerId] BIGINT IDENTITY(1, 1) NOT NULL,
    [Name] NVARCHAR(200) NOT NULL,
    [Email] NVARCHAR(320) NOT NULL,
    [CreatedAtUtc] DATETIME2 NOT NULL CONSTRAINT [DF_Customers_CreatedAtUtc] DEFAULT (SYSUTCDATETIME()),
    [UpdatedAtUtc] DATETIME2 NOT NULL CONSTRAINT [DF_Customers_UpdatedAtUtc] DEFAULT (SYSUTCDATETIME()),

    CONSTRAINT [PK_Customers] PRIMARY KEY CLUSTERED ([CustomerId] ASC),
    -- Backstop for concurrent creates; surfaces in the app as DbErrors.DuplicateKey (409)
    CONSTRAINT [UQ_Customers_Email] UNIQUE ([Email])
);
GO

-- SearchCustomers sorts by name
CREATE NONCLUSTERED INDEX [IX_Customers_Name_CustomerId]
    ON [Customers].[Customers] ([Name] ASC, [CustomerId] ASC);
