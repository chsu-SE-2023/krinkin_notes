using Oracle.ManagedDataAccess.Client;
using System;
using System.Text;

namespace Lab3
{
	public class DataBase
	{
		private readonly OracleConnection _dbConnection;

		public DataBase()
		{
			// Установка соединения
			const string connection = "User Id=STUDENT;Password=STUDENT;Data source=127.0.0.1;";
			_dbConnection = new OracleConnection(connection);
			_dbConnection.Open();
		}

        public OracleDataReader GetReader(string query)
        {
            var dbCommand = new OracleCommand(query, _dbConnection);
            return dbCommand.ExecuteReader();
        }

        public void ActionOne()
        {
            var query = new StringBuilder("UPDATE streets ");
            query.Append("SET Дом=Дом-50 ");
            query.Append("WHERE Улица='Энгельса' AND Дом<>NULL AND Дом<>0");
            var dbCommand = new OracleCommand(query.ToString(), _dbConnection);
            dbCommand.ExecuteNonQuery();
        }

        public void ActionTwo()
        {
            var query = new StringBuilder("UPDATE streets ");
            query.Append("SET Улица='Милютина' ");
            query.Append("WHERE Улица='Энгельса'");
            var dbCommand = new OracleCommand(query.ToString(), _dbConnection);
            dbCommand.ExecuteNonQuery();
        }

        public void ActionThree()
        {
	        var query = new StringBuilder("UPDATE streets ");
            query.Append("SET Дом=22 ");
            query.Append("WHERE Улица='Милютина' AND (Дом=NULL OR Квартира=NULL OR Дом=0 OR Квартира=0)");
            var dbCommand = new OracleCommand(query.ToString(), _dbConnection);
            dbCommand.ExecuteNonQuery();
        }

        ~DataBase()
		{
			try
			{
				_dbConnection.Close();
			}
			catch (Exception)
			{
				// ignored
			}
		}
	}
}
