using Oracle.ManagedDataAccess.Client;
using System;
using System.Text;

namespace Lab2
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

        public OracleDataReader GetReward(int year)
        {
            var query = new StringBuilder("SELECT LAB2.*, \n");
            query.Append("CASE \n");
            query.Append("WHEN LAB2.AVG >= 4.5 THEN (AMOUNT * 1.5)\n");
            query.Append("WHEN 3.5 <= LAB2.AVG AND LAB2.AVG < 4.5 THEN (AMOUNT * 1.25)\n");
            query.Append("WHEN 2.5 <= LAB2.AVG AND LAB2.AVG < 3.5 THEN (AMOUNT)\n");
            query.Append("ELSE 0\n");
            query.Append("END AS REWARD\n");
            query.Append("FROM (\n");
            query.Append(" SELECT TAB.*, \n");
            query.Append("(TAB.MATH + TAB.INFO + TAB.LANG) / 3 AS AVG\n");
            query.Append("FROM KRINKIN_LAB2 TAB\n");
            query.Append(") LAB2\n");
            query.Append("LEFT JOIN KRINKIN_LAB2_BST BST ON BST.YEAR = :YEAR");
            var dbCommand = new OracleCommand(query.ToString(), _dbConnection);
            dbCommand.Parameters.Add(new OracleParameter("YEAR", year));
            dbCommand.ExecuteNonQuery();
            return dbCommand.ExecuteReader();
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
