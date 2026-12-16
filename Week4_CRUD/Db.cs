
using Microsoft.Data.SqlClient;

namespace Week3_Prototype
{
    /// <summary>
    /// Single source of truth for the database connection and schema setup.
    /// </summary>
    internal static class Db
    {
        private const string ServerName = @"(localdb)\MSSQLLocalDB";
        private const string DatabaseName = "Week4_CRUD_DB";

        public static string ConnectionString =>
            $@"Server={ServerName};Database={DatabaseName};" +
            @"Integrated Security=True;TrustServerCertificate=True;";

        private static string MasterConnectionString =>
            $@"Server={ServerName};Database=master;" +
            @"Integrated Security=True;TrustServerCertificate=True;";

        /// <summary>
        /// Makes sure the database and both tables exist before the forms open.
        /// This avoids the "Unable to connect" error on a fresh machine.
        /// </summary>
        public static void EnsureReady()
        {
            EnsureDatabase();
            EnsureTables();
            SeedStudentsIfEmpty();
        }

        private static void EnsureDatabase()
        {
            using var con = new SqlConnection(MasterConnectionString);
            con.Open();

            using var cmd = new SqlCommand(
                $"IF DB_ID('{DatabaseName}') IS NULL " +
                $"CREATE DATABASE [{DatabaseName}];", con);

            cmd.ExecuteNonQuery();
        }

        private static void EnsureTables()
        {
            using var con = new SqlConnection(ConnectionString);
            con.Open();

            using var cmd = new SqlCommand(@"
IF OBJECT_ID('dbo.Students', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Students (
        StudentId INT IDENTITY(1,1) PRIMARY KEY,
        FullName NVARCHAR(100) NOT NULL,
        Course NVARCHAR(20) NOT NULL,
        YearLevel INT NOT NULL,
        CONSTRAINT CK_Students_YearLevel
            CHECK (YearLevel BETWEEN 1 AND 4)
    );
END;

IF OBJECT_ID('dbo.Users', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users (
        UserId INT IDENTITY(1,1) PRIMARY KEY,
        Username NVARCHAR(50) NOT NULL UNIQUE,
        Salt VARBINARY(16) NOT NULL,
        Hash VARBINARY(32) NOT NULL
    );
END;", con);

            cmd.ExecuteNonQuery();
        }

        private static void SeedStudentsIfEmpty()
        {
            using var con = new SqlConnection(ConnectionString);
            con.Open();

            using (var count = new SqlCommand(
                "SELECT COUNT(*) FROM dbo.Students", con))
            {
                if ((int)count.ExecuteScalar()! > 0)
                    return;
            }

            // Keep records from the older Week4CRUD database if they exist.
            const string legacyDb = "Week4CRUD";

            using (var dbCheck = new SqlCommand(
                "SELECT DB_ID(@dbName)", con))
            {
                dbCheck.Parameters.AddWithValue("@dbName", legacyDb);

                if (dbCheck.ExecuteScalar() != DBNull.Value)
                {
                    using var tableCheck = new SqlCommand(
                        $"IF OBJECT_ID('[{legacyDb}].dbo.Students', 'U') IS NULL " +
                        "SELECT 0 ELSE SELECT 1;", con);

                    if ((int)tableCheck.ExecuteScalar()! == 1)
                    {
                        using var copy = new SqlCommand($@"
SET IDENTITY_INSERT dbo.Students ON;

INSERT INTO dbo.Students
    (StudentId, FullName, Course, YearLevel)
SELECT StudentId, FullName, Course, YearLevel
FROM [{legacyDb}].dbo.Students;

SET IDENTITY_INSERT dbo.Students OFF;", con);

                        copy.ExecuteNonQuery();

                        using var maxId = new SqlCommand(
                            "SELECT ISNULL(MAX(StudentId), 0) FROM dbo.Students", con);

                        int nextId = Convert.ToInt32(maxId.ExecuteScalar()) + 1;

                        using var reseed = new SqlCommand(
                            $"DBCC CHECKIDENT ('dbo.Students', RESEED, {nextId});", con);

                        reseed.ExecuteNonQuery();

                        using var copiedCount = new SqlCommand(
                            "SELECT COUNT(*) FROM dbo.Students", con);

                        if ((int)copiedCount.ExecuteScalar()! > 0)
                            return;
                    }
                }
            }

            using var seed = new SqlCommand(@"
INSERT INTO dbo.Students (FullName, Course, YearLevel)
VALUES
    ('Chrissy Mae Luna', 'BSIT', 1),
    ('Kathryn Bernardo', 'BSCS', 2),
    ('Nathan Garcia', 'BSIT', 3),
    ('Daniel Caesar', 'BSIS', 4);", con);

            seed.ExecuteNonQuery();
        }
    }
}
