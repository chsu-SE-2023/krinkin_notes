using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Windows.Forms;

namespace Lab2
{
	public partial class Form1 : Form
	{
		private readonly DataBase _dataBase;

		public Form1()
		{
			InitializeComponent();
            _dataBase = new DataBase();
		}

        private void ClearData()
        {
            dataGridView1.DataSource = null;
            dataGridView1.Columns.Clear();
            dataGridView1.Rows.Clear();
        }

        private static DataTable GetTableFromDbReader(OracleDataReader dbDataReader)
        {
            var source = new DataTable();

            if (dbDataReader.IsClosed) return source;
            for (var i = 0; i < dbDataReader.FieldCount; i++)
            {
                var rowName = dbDataReader.GetName(i);
                source.Columns.Add(rowName, dbDataReader.GetFieldType(i));
            }

            while (dbDataReader.Read())
            {
                var row = new object[dbDataReader.FieldCount];

                for (var i = 0; i < dbDataReader.FieldCount; i++)
                {
                    if (dbDataReader.GetFieldType(i) == typeof(decimal))
                        row[i] = dbDataReader.GetDouble(i);
                    else row[i] = dbDataReader[i];
                }
                source.Rows.Add(row);
            }

            return source;
        }

        private void UpdateGui(string tableName, OracleDataReader dbDataReader = null)
        {
            ClearData();

            if (dbDataReader == null)
            {
                var query = $"SELECT * FROM {tableName}";
                dbDataReader = _dataBase.GetReader(query);
            }

            if (dbDataReader == null || dbDataReader.IsClosed) return;
            dataGridView1.DataSource = GetTableFromDbReader(dbDataReader);
            foreach (DataGridViewColumn column in dataGridView1.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            dbDataReader.Close();
        }

        private void Form1_Load(object sender, EventArgs e)
		{
            UpdateGui("krinkin_lab2");
		}

        private void buttonCalculate_Click(object sender, EventArgs e)
        {
            var reader = _dataBase.GetReward((int)numericUpDownYear.Value);
            UpdateGui("", reader);
            MessageBox.Show(@"Действия выполнены", @"Готово",MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
