using Microsoft.Data.Sqlite;
using ShopList.Maui.Models;

namespace ShopList.Maiu.Data
{
    public static class AppSqliteDatabase
    {
        private const string DatabaseName = "ShopList.db3";
        private static string DatabasePath => 
            Path.Combine(FileSystem.AppDataDirectory, DatabaseName);
        // Proposito: Crear la base de datos, si no existe
        public static async Task InitializeDatabaseAsync()
        {
            //Creamos la conexion
           using var connection = new SqliteConnection($"Data Source={DatabasePath}");
            // Abrimos la conexion
            await connection.OpenAsync();
            // Creamos la tabla de la base de datos
            using var query = connection.CreateCommand();
            query.CommandText =
                @"CREATE TABLE IF NOT EXISTS ShopListItem (
                Id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT, 
                Nombre INVARCHAR(64) NOT NULL,
                Cantidad INTEGER NOT NULL DEFAULT(1),
                Comprado INTEGER NOT NULL DEFAULT(0)
                );";
            await query.ExecuteNonQueryAsync();
        }
        
        public static async Task<IEnumerable<ShopListItem>> GetAllAsync()
        {
            using var connection = new SqliteConnection($"Data Source={DatabasePath}");
            await connection.OpenAsync();
            using var query = connection.CreateCommand();
            query.CommandText =
                @"SELECT * FROM ShopListItem;";
            var reader = await query.ExecuteReaderAsync();
            var items = new List<ShopListItem>();
            while (await reader.ReadAsync())
            {
                var item = new ShopListItem
                {
                    Id = reader.GetInt32(0),
                    Nombre = reader.GetString(1),
                    Cantidad = reader.GetInt32(2),
                    Comprado = reader.GetInt32(3) == 0 ? false : true,
                };
                items.Add(item);
            }
            return items;
        }

    }
}
