using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace DataBaseApp
{
    internal class Database
    {
        private OracleConnection dbConnection = null;
        private RemoteConnection connectionData;

        /// <summary>
        /// Конструктор, открывающий новое подключение к базе данных
        /// </summary>
        /// <param name="connectionData">Параметры подключения</param>
        public Database(RemoteConnection connectionData)
        {
            this.connectionData = connectionData;
            if (dbConnection == null || dbConnection?.State == ConnectionState.Closed)
            {
                // Установка соединения
                string connection = $"User Id={connectionData.userId.ToUpper()};Password={connectionData.password};Data source={connectionData.address};";
                dbConnection = new OracleConnection(connection);
                dbConnection.Open();
            }
        }

        /// <summary>
        /// Деконструктор, закрывающий подключение
        /// </summary>
        ~Database()
        {
            try
            {
                this.dbConnection.Close();
            } catch (Exception) { }
        }

        /// <summary>
        /// Метод, возвращющий структуру таблицы базы данных
        /// </summary>
        /// <param name="tableName">Название таблицы в базе данных</param>
        /// <returns>Структура таблицы</returns>
        public DataTable GetSchema(string tableName)
        {
            DataTable dataTable = new DataTable();
            string query = $"SELECT * FROM \"{tableName}\";";
            OracleDataAdapter adapter = new OracleDataAdapter(query, dbConnection);
            adapter.FillSchema(dataTable, SchemaType.Source);
            return dataTable;
        }

        /// <summary>
        /// Метод, возвращающий список таблиц в файле базы даных
        /// </summary>
        /// <returns>Список таблиц</returns>
        public DataTable GetTableList()
        {
            DataTable schemaTable = new DataTable("Tables");

            using (var cmd = dbConnection.CreateCommand())
            {
                // Исключаем только системные/служебные таблицы APEX (APEX$_... и WWV_...)
                cmd.CommandText = @"
                    SELECT 
                        NULL AS TABLE_CATALOG,
                        USER AS OWNER, 
                        TABLE_NAME
                    FROM USER_TABLES 
                    WHERE TABLE_NAME NOT LIKE 'APEX$_%' 
                      AND TABLE_NAME NOT LIKE 'WWV_%'
                    ORDER BY TABLE_NAME";

                using (var reader = cmd.ExecuteReader())
                {
                    schemaTable.Load(reader);
                }
            }

            return schemaTable;
        }

        /// <summary>
        /// Метод, возвращающий курсор чтения в базе данных
        /// </summary>
        /// <param name="query">SQL-запрос</param>
        /// <returns>Курсор чтения</returns>
        public OracleDataReader GetReader(string query)
        {
            OracleCommand dbCommand = new OracleCommand(query, dbConnection);
            return dbCommand.ExecuteReader();
        }

        /// <summary>
        /// Метод, возвращающий курсор чтения в базе данных
        /// </summary>
        /// <param name="query">SQL-запрос</param>
        /// <returns>Курсор чтения</returns>
        public OracleDataReader GetFullTableReader(string tableName)
        {
            OracleDataReader dbDataReader = null;
            try
            {
                string query = $"SELECT * FROM \"{tableName}\"";
                dbDataReader = GetReader(query);
            }
            catch (Exception) { }
            return dbDataReader;
        }

        /// <summary>
        /// Метод, проверяющий является ли заданное поле первичным ключом
        /// </summary>
        /// <param name="schema"></param>
        /// <param name="columnName"></param>
        /// <returns></returns>
        public static bool IsPrimaryKey(DataTable schema, string columnName)
        {
            foreach (DataColumn primaryKey in schema.PrimaryKey)
                if (columnName == primaryKey.ColumnName) return true;
            return false;
        }

        /// <summary>
        /// Метод добавления записи в таблицу
        /// </summary>
        /// <param name="rowIndex">Индекс строки графической таблицы, содержащей запись</param>
        public void AddRow(string tableName, DataGridViewRow row)
        {
            DataTable schema = GetSchema(tableName);

            // Формирование запроса
            StringBuilder query = new StringBuilder($"INSERT INTO \"{tableName}\" (");
            for (int i = 0; i < schema.Columns.Count; i++)
            {
                query.Append($"\"{schema.Columns[i].ColumnName}\"");
                if (i < schema.Columns.Count - 1) query.Append(",");
            }
            query.Append(") VALUES (");
            for (int i = 0; i < schema.Columns.Count; i++)
            {
                query.Append($"@par{i}");
                if (i < schema.Columns.Count - 1) query.Append(",");
            }
            query.Append(");");

            OracleCommand dbCommand = new OracleCommand(query.ToString(), dbConnection);

            // Заполнение параметров
            for (int i = 0; i < schema.Columns.Count; i++)
            {
                Type type = schema.Columns[i].DataType;
                object value = DBNull.Value;
                if (row.Cells[i].EditedFormattedValue != string.Empty)
                    value = Convert.ChangeType(row.Cells[i].EditedFormattedValue, type);
                dbCommand.Parameters.Add($"@par{i}", value);
            }

            dbCommand.ExecuteNonQuery();
        }

        /// <summary>
        /// Метод редактирования записи
        /// </summary>
        /// <param name="rowIndex">Индекс строки графической таблицы, содержащей запись</param>
        public void EditRow(string tableName, DataGridViewRow row)
        {
            DataTable schema = GetSchema(tableName);

            // Формирование запроса
            StringBuilder query = new StringBuilder($"UPDATE \"{tableName}\" SET ");
            for (int i = 0; i < schema.Columns.Count; i++)
            {
                if (IsPrimaryKey(schema, schema.Columns[i].ColumnName)) continue;
                query.Append($"\"{schema.Columns[i].ColumnName}\"=@par{i}_new");
                if (i < schema.Columns.Count - 1) query.Append(",");
            }
            query.Append(" WHERE ");
            for (int i = 0; i < schema.Columns.Count; i++)
            {
                query.Append($"(\"{schema.Columns[i].ColumnName}\"=@par{i}_old OR (@par{i}_old IS NULL AND \"{schema.Columns[i].ColumnName}\" IS NULL))");
                if (i < schema.Columns.Count - 1) query.Append(" AND ");
            }
            query.Append(";");

            OracleCommand dbCommand = new OracleCommand(query.ToString(), dbConnection);

            // Заполнение параметров
            for (int i = 0; i < schema.Columns.Count; i++)
            {
                if (IsPrimaryKey(schema, schema.Columns[i].ColumnName)) continue;
                Type type = schema.Columns[i].DataType;
                object value = DBNull.Value;
                if (row.Cells[i].EditedFormattedValue != string.Empty)
                    value = Convert.ChangeType(row.Cells[i].EditedFormattedValue, type);
                dbCommand.Parameters.Add($"@par{i}_new", value);
            }
            for (int i = 0; i < schema.Columns.Count; i++)
            {
                Type type = schema.Columns[i].DataType;
                object value = DBNull.Value;
                if (row.Cells[i].FormattedValue != string.Empty)
                    value = Convert.ChangeType(row.Cells[i].FormattedValue, type);
                dbCommand.Parameters.Add($"@par{i}_old", value);
            }

            dbCommand.ExecuteNonQuery();
        }

        /// <summary>
        /// Метод удаления записей из таблицы 
        /// </summary>
        public void DeleteRow(string tableName, DataGridViewRow row)
        {
            DataTable schema = GetSchema(tableName);

            // Формирование запроса
            StringBuilder query = new StringBuilder($"DELETE FROM \"{tableName}\" WHERE ");
            for (int i = 0; i < schema.Columns.Count; i++)
            {
                query.Append($"(\"{schema.Columns[i].ColumnName}\"=@par{i} OR (@par{i} IS NULL AND \"{schema.Columns[i].ColumnName}\" IS NULL))");
                if (i < schema.Columns.Count - 1) query.Append(" AND ");
            }
            query.Append(";");

            OracleCommand dbCommand = new OracleCommand(query.ToString(), dbConnection);

            // Заполнение параметров
            for (int i = 0; i < schema.Columns.Count; i++)
            {
                Type type = schema.Columns[i].DataType;
                object value = DBNull.Value;
                if (row.Cells[i].Value.GetType() != typeof(DBNull))
                    value = Convert.ChangeType(row.Cells[i].Value, type);
                dbCommand.Parameters.Add($"@par{i}", value);
            }

            dbCommand.ExecuteNonQuery();
        }

        /// <summary>
        /// Метод возврающий отсортированную таблицу
        /// </summary>
        /// <param name="tableName">Название таблицы</param>
        /// <param name="field">Поле</param>
        /// <returns>Курсор с отсортрованной таблицей</returns>
        public OracleDataReader OrderBy(string tableName, string field)
        {
            string query = $"SELECT * FROM \"{tableName}\" ORDER BY \"{field}\" ASC;";
            OracleCommand dbCommand = new OracleCommand(query.ToString(), dbConnection);
            return dbCommand.ExecuteReader();
        }

        public Dictionary<string, string> GetQueries()
        {
            Dictionary<string, string> queries = new Dictionary<string, string>();
            DataTable schemaTable = dbConnection.GetSchema(
                "Views",
                new string[] { connectionData.userId.ToUpper(), null }
            );
            foreach (DataRow row in schemaTable.Rows)
            {
                queries.Add(row["VIEW_NAME"].ToString(), row["TEXT"].ToString());
            }
            return queries;
        }
    }
}
