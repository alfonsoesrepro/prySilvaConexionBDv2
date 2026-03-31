using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prySilvaConexionBDv2
{
    internal class ClaseConexionBD
    {
        public OleDbConnection Conn => conn;

        OleDbConnection conn = new OleDbConnection();


        public void ConectarBD()
        {
            conn = new OleDbConnection();
            conn.ConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0; " +
            "Data Source=\" + Application.StartupPath + \"\\\\baseJuegoRPG.accdb\"";

            conn.Open();
        }

        // Returns the first user table name (skips system tables like MSys*) or null if none
        public string GetFirstTableName()
        {
            if (conn == null || conn.State != ConnectionState.Open)
                return null;

            DataTable schema = conn.GetSchema("Tables");
            foreach (DataRow row in schema.Rows)
            {
                var tableType = row["TABLE_TYPE"] as string;
                var tableName = row["TABLE_NAME"] as string;
                if (string.Equals(tableType, "TABLE", StringComparison.OrdinalIgnoreCase) &&
                    !tableName.StartsWith("MSys", StringComparison.OrdinalIgnoreCase))
                {
                    return tableName;
                }
            }

            return null;
        }
    }
}
