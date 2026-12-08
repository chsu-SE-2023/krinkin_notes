using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Data.OleDb;
using System.Text;

namespace Lab3
{
	public class DataBase
	{
		private OracleConnection dbConnection = null;

		public DataBase()
		{
			if (dbConnection == null || dbConnection?.State == ConnectionState.Closed)
			{
				// Установка соединения
				string connection = "User Id=STUDENT;Password=STUDENT;Data source=127.0.0.1;";
				dbConnection = new OracleConnection(connection);
				dbConnection.Open();
			}
		}

        public OracleDataReader GetReader(string query)
        {
            OracleCommand dbCommand = new OracleCommand(query, dbConnection);
            return dbCommand.ExecuteReader();
        }

        public void ActionOne()
        {
            StringBuilder query = new StringBuilder("UPDATE streets ");
            query.Append("SET Дом=Дом-50 ");
            query.Append("WHERE Улица=Энгельса AND Дом<>NULL AND Дом<>0;");
            OracleCommand dbCommand = new OracleCommand(query.ToString(), dbConnection);
            dbCommand.ExecuteNonQuery();
        }

        public void ActionTwo()
        {
            StringBuilder query = new StringBuilder("UPDATE streets ");
            query.Append("SET Улица=Милютина ");
            query.Append("WHERE Улица=Энгельса;");
            OracleCommand dbCommand = new OracleCommand(query.ToString(), dbConnection);
            dbCommand.ExecuteNonQuery();
        }

        public void ActionThree()
        {
            StringBuilder query = new StringBuilder("UPDATE streets ");
            query.Append("SET Дом=22 ");
            query.Append("WHERE Улица=Милютина AND (Дом=NULL OR Квартира=NULL OR Дом=0 OR Квартира=0);");
            OracleCommand dbCommand = new OracleCommand(query.ToString(), dbConnection);
            dbCommand.ExecuteNonQuery();
        }

        ~DataBase()
		{
			try
			{
				this.dbConnection.Close();
			}
			catch (Exception) { }
		}
	}
}
