using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Documents;


namespace Launcher
{
    internal class DataBaseManager
    {
        public static void SQLQueriesSelect(string attribut, string table, int id, bool isInteger)
        {

            using var connection = new SqliteConnection($"Data Source={MainWindow.fichierAppDate}");

            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = $"""

                SELECT {attribut}
                FROM {table}
                WHERE ID = $id
            """;

            
            command.Parameters.AddWithValue("$id", id);

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                if (isInteger)
                {
                    SettingsandInfos.SQLReturnValueInt = reader.GetInt32(0);
                }
                else
                {
                    SettingsandInfos.SQLReturnValueString = reader.GetString(0);
                }
                
            }
            
            
        }

        public static void SQLQueriesUpdate(string attribut, int? newIntValue, string? newStringValue, string table, int id)
        {
            using var connection = new SqliteConnection($"Data Source={MainWindow.fichierAppDate}");

            connection.Open();

            using var commande = connection.CreateCommand();
            commande.CommandText = $"""

                    UPDATE {table}
                    SET {attribut} = $Value
                    WHERE ID = $id

                """;
            
            commande.Parameters.AddWithValue("$id", id);

            if(newIntValue != null && newStringValue == null)
            {
                commande.Parameters.AddWithValue("$Value", newIntValue);
            }
            else if (newIntValue == null && newStringValue != null)
            {
                commande.Parameters.AddWithValue("$Value", newStringValue);
            }

            commande.ExecuteNonQuery();

            
        }
       
    }

}
