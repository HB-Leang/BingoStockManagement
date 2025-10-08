using BingoStockManagement.Entities;
using BingoStockManagement.Manager;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BingoStockManagement.Services.Implementation;

public class UomServices : ICRUDServices<UOM, int>
{
    private static DatabaseConnection connection = DatabaseConnection.Instance;

    public static async Task<int> Add(UOM entity)
    {
        using (var conn = connection.GetConnection())
        {
            await conn.OpenAsync();
            string query = "INSERT INTO tbUom (name) VALUES (@name);";
            using (var cmd = new SqliteCommand(query, conn))
            {
                cmd.Parameters.Add("@name", SqliteType.Text).Value = entity.Name;
                try
                {
                    int effected = await cmd.ExecuteNonQueryAsync();
                    return effected;
                }
                catch( SqliteException sqlEx) when (sqlEx.SqliteErrorCode == 19) // Constraint violation
                {
                    throw new Exception("UOM with the same name already exists.");
                }
                catch (Exception ex)
                {
                    throw new Exception("Failed to add uoms");
                }
                
            }
        }
    }

    public static async Task<bool> Delete(int id)
    {
        using (var conn = connection.GetConnection())
        {
            await conn.OpenAsync();
            string query = @"DELETE FROM tbUom WHERE uom_id = @id;";
            using (var cmd = new SqliteCommand(query, conn))
            {
                cmd.Parameters.Add("@id", SqliteType.Integer).Value = id;
                try
                {
                    int effected = await cmd.ExecuteNonQueryAsync();
                    return effected > 0;
                }
                catch (Exception ex)
                {
                    throw new Exception("Failed to add uoms");
                }

            }
        }
    }

    public static async Task<IEnumerable<UOM>> GetAll()
    {
        using (var conn = connection.GetConnection())
        {
            await conn.OpenAsync();
            string query = "SELECT uom_id, name FROM tbUom ORDER BY uom_id";
            using(var cmd = new SqliteCommand(query, conn))
            {
                SqliteDataReader? reader = null;
                try
                {
                    reader = await cmd.ExecuteReaderAsync();
                }
                catch(Exception ex)
                {
                    throw new Exception("Error loading uoms!");
                }
                var uoms = new List<UOM>();
                if (reader != null && reader.HasRows)
                {
                    while (await reader.ReadAsync())
                    {
                        uoms.Add(reader.ToUOM());
                    }
                }
                reader?.Close();
                return uoms;
            }
        }
    }

    public static async Task<UOM> GetById(int id)
    {
        using (var conn = connection.GetConnection())
        {
            await conn.OpenAsync();
            string query = "SELECT uom_id, name FROM tbUom WHERE uom_id = @id";
            using (var cmd = new SqliteCommand(query, conn))
            {
                cmd.Parameters.Add("id", SqliteType.Integer).Value = id;
                SqliteDataReader? reader = null;
                try
                {
                    reader = await cmd.ExecuteReaderAsync();
                }
                catch (Exception ex)
                {
                    throw new Exception("Error loading uoms!");
                }
                UOM? result = null;
                if (reader != null && reader.HasRows)
                {
                    if(await reader.ReadAsync() == true)
                    {
                        result = reader.ToUOM();
                    }
                }
                reader?.Close();
                return result;
            }
        }
    }

    public static Task<IEnumerable<UOM>> GetByName(string name)
    {
        throw new NotImplementedException();
    }

    public static async Task<bool> Update(UOM entity)
    {
        using (var conn = connection.GetConnection())
        {
            await conn.OpenAsync();
            string query = @"UPDATE tbUom SET name = @name WHERE uom_id = @id;";
            using (var cmd = new SqliteCommand(query, conn))
            {
                cmd.Parameters.Add("@name", SqliteType.Text).Value = entity.Name;

                cmd.Parameters.Add("@id", SqliteType.Integer).Value = entity.ID;
                try
                {
                    int effected = await cmd.ExecuteNonQueryAsync();
                    return effected > 0;
                }
                catch (Exception ex)
                {
                    throw new Exception("Failed to add uoms");
                }

            }
        }
    }
}
