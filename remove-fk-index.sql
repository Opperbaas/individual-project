BEGIN TRANSACTION;
DROP INDEX [IX_Registration_UserId] ON [Registration];

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261202135822_RemoveForeignKeyScalarProperties', N'10.0.12');

COMMIT;
GO

