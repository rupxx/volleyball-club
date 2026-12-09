

namespace _3EHIF_FinalProject;

using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using System;
using System.Diagnostics;
using System.Linq;


public class databasetest
{
    
    private Context GetDatabase()   
    {
        var connection = new SqliteConnection("DataSource=test.db");
        connection.Open();

        DbContextOptions<Context> opt = (DbContextOptions<Context>)new DbContextOptionsBuilder()
            .UseSqlite(connection) 
            .LogTo(message => Debug.WriteLine(message), Microsoft.Extensions.Logging.LogLevel.Information)
            .EnableSensitiveDataLogging()
            .Options;

        var db = new Context(opt);
        db.Database.EnsureCreated();
        return db;
    }
        
    //[Fact]
    public void CreateDatabaseSuccessTest()
    {
        using var db = GetDatabase();
    }
    
}