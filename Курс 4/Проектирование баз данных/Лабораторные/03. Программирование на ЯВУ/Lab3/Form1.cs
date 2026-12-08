using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace Lab3
{
	public partial class Form1 : Form
	{
		DataBase dataBase;

		public Form1()
		{
			InitializeComponent();
            dataBase = new DataBase();
		}

        private void clearData()
        {
            dataGridView1.DataSource = null;
            dataGridView1.Columns.Clear();
            dataGridView1.Rows.Clear();
        }

        private DataTable getTableFromDbReader(OracleDataReader dbDataReader)
        {
            DataTable source = new DataTable();

            if (!dbDataReader.IsClosed)
            {
                for (int i = 0; i < dbDataReader.FieldCount; i++)
                {
                    string rowName = dbDataReader.GetName(i);
                    source.Columns.Add(rowName, dbDataReader.GetFieldType(i));
                }

                while (dbDataReader.Read())
                {
                    object[] row = new object[dbDataReader.FieldCount];

                    for (int i = 0; i < dbDataReader.FieldCount; i++)
                    {
                        row[i] = dbDataReader[i];
                    }
                    source.Rows.Add(row);
                }
            }

            return source;
        }

        private void updateGUI(string tableName)
        {
            clearData();

            OracleDataReader dbDataReader = null;
            string query = $"SELECT * FROM {tableName}";
                dbDataReader = dataBase.GetReader(query);

            if (dbDataReader != null && !dbDataReader.IsClosed)
            {
                dataGridView1.DataSource = getTableFromDbReader(dbDataReader);
                foreach (DataGridViewColumn column in dataGridView1.Columns)
                {
                    column.SortMode = DataGridViewColumnSortMode.NotSortable;
                }
                dbDataReader.Close();
            }
        }


        private void Form1_Load(object sender, EventArgs e)
		{
            updateGUI("streets");
		}

        private void button1_Click(object sender, EventArgs e)
        {
            dataBase.ActionOne();
            dataBase.ActionTwo();
            dataBase.ActionThree();
            updateGUI("streets");
        }
    }
}
