using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Windows.Forms;

namespace DataBaseApp
{
    public partial class MainForm : Form
    {

        Database database;
        Dictionary<string, string> queries;
        DbConnectionDialog dbConnectionDialog = new DbConnectionDialog();

        public MainForm()
        {
            InitializeComponent();
            this.buttonChoose.Image = IconExtractor.Extract(@"C:\Windows\System32\imageres.dll", -3)?.ToBitmap();
            this.buttonOpen.Image = IconExtractor.Extract(@"C:\Windows\System32\imageres.dll", -5367)?.ToBitmap();
            this.buttonClose.Image = IconExtractor.Extract(@"C:\Windows\System32\imageres.dll", -5383)?.ToBitmap();

            this.buttonExecute.Image = IconExtractor.Extract(@"C:\Windows\System32\imageres.dll", -100)?.ToBitmap();

            this.buttonHistoryClear.Image = IconExtractor.Extract(@"C:\Windows\System32\imageres.dll", -2)?.ToBitmap();
            this.buttonHistorySave.Image = IconExtractor.Extract(@"C:\Windows\System32\shell32.dll", -16761)?.ToBitmap();
        }

        /// <summary>
        /// Добавление новой записи в историю событий
        /// </summary>
        /// <param name="message"></param>
        private void history(string message)
        {
            textBoxHistory.Text += $"[{DateTime.Now.ToLongTimeString()}] {message}\r\n";
            buttonHistoryClear.Enabled = true;
            buttonHistorySave.Enabled = true;
        }

        /// <summary>
        /// Диалог подтверждения действия
        /// </summary>
        /// <param name="actionName">Название выполняемого действия</param>
        /// <returns></returns>
        private bool confirm(string actionName)
        {
            var result = MessageBox.Show("Вы уверены?", actionName, MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            return result == DialogResult.Yes;
        }

        private void error(string message)
        {
            MessageBox.Show(message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        /// <summary>
        /// Метод, возвращающий таблицу, полученную курсором при помощи запроса
        /// </summary>
        /// <param name="dbDataReader">Курсор чтения</param>
        /// <returns>Таблица с данными</returns>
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

        /// <summary>
        /// Обновление данных в графической таблице
        /// </summary>
        /// <param name="tableName">Название таблицы в базе данных</param>
        private void updateGUI(string tableName)
        {
            clearData();

            OracleDataReader dbDataReader = database.GetFullTableReader(tableName);

            if (dbDataReader != null && !dbDataReader.IsClosed)
            {
                // Заполнение выпадающего списка сортировки
                for (int i = 0; i < dbDataReader.FieldCount; i++)
                {
                    string rowName = dbDataReader.GetName(i);
                    comboBoxSort.Items.Add(rowName);
                }

                dataGridView.DataSource = getTableFromDbReader(dbDataReader);

                // Отключение сортировки для столбцов
                foreach (DataGridViewColumn column in dataGridView.Columns)
                {
                    column.SortMode = DataGridViewColumnSortMode.NotSortable;
                }
                dbDataReader.Close();
            }

            history($"Обновлено отображение данных для таблицы {tableName}");
        }

        /// <summary>
        /// Очистка данных в графических элементах программы
        /// </summary>
        private void clearData()
        {
            dataGridView.DataSource = null;
            dataGridView.Columns.Clear();
            dataGridView.Rows.Clear();

            comboBoxSort.Items.Clear();
        }

        /// <summary>
        /// Обработчик нажатия на кнопку выбора файла
        /// </summary>
        private void buttonChoose_Click(object sender, EventArgs e)
        {
            if (dbConnectionDialog.ShowDialog() == DialogResult.OK)
            {
                this.Text = "Access Editor ("+ dbConnectionDialog.Connection+")";
                buttonOpen.Enabled = true;
                buttonClose_Click(sender, e);

                history($"Выбрано подключение {dbConnectionDialog.Connection}");

                buttonOpen_Click(sender, e);
            }
        }

        /// <summary>
        /// Обработчик нажатия на кнопку открытия соединения
        /// </summary>
        private void buttonOpen_Click(object sender, EventArgs e)
        {
            if (dbConnectionDialog.Connection != null)
            {
                try
                {
                    database = new Database((RemoteConnection)dbConnectionDialog.Connection);

                    history("Открыто соединение с файлом базы");

                    // Заполнение списка таблиц
                    treeViewTables.Nodes.Clear();
                    var tables = database.GetTableList();
                    for (int i = 0; i < tables.Rows.Count; i++)
                        treeViewTables.Nodes.Add(tables.Rows[i][2].ToString());

                    history("Получен список таблиц");

                    treeViewQueries.Nodes.Clear();
                    queries = database.GetQueries();
                    foreach (var pair in queries)
                    {
                        treeViewQueries.Nodes.Add(pair.Key);
                    }
                    treeViewQueries.Nodes.Add(new TreeNode("Собственный") { Name = "NodeCustom" });
                    history("Получен список запросов");

                    buttonClose.Enabled = true;
                    buttonDelete.Enabled = true;
                    comboBoxSort.Enabled = true;
                    buttonExecute.Enabled = true;
                }
                catch (OracleException ex)
                {
                    error("Ошибка подключения к базе данных: " + ex.Message);
                    history("Ошибка подключения к базе данных: " + ex.Message);
                }
            }
        }

        /// <summary>
        /// Обработчик нажатия на кнопку закрыти подключения
        /// </summary>
        private void buttonClose_Click(object sender, EventArgs e)
        {
            database = null;

            clearData();
            treeViewTables.Nodes.Clear();
            treeViewQueries.Nodes.Clear();
            treeViewQueries.Nodes.Add(new TreeNode("Собственный") { Name = "NodeCustom" });
            buttonClose.Enabled = false;
            buttonDelete.Enabled = false;
            buttonSort.Enabled = false;
            comboBoxSort.Enabled = false;
            buttonExecute.Enabled = false;

            history("Закрыто соединение с файлом базы");
        }

        /// <summary>
        /// Обработчик нажатия на кнопку сортировки
        /// </summary>
        private void buttonSort_Click(object sender, EventArgs e)
        {
            string tableName = treeViewTables.SelectedNode.Text;
            OracleDataReader dbDataReader = database.OrderBy(tableName, comboBoxSort.SelectedItem.ToString());
            dataGridView.DataSource = getTableFromDbReader(dbDataReader);
            dbDataReader.Close();

            history($"Записи в таблице {tableName} отсортированы по полю {comboBoxSort.SelectedItem}");
        }

        /// <summary>
        /// Обработчик нажатия на кнопку удаления
        /// </summary>
        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (confirm("Удаление записи(ей)"))
            {
                string tableName = treeViewTables.SelectedNode.Text;
                foreach (DataGridViewRow row in dataGridView.SelectedRows)
                {
                    try
                    {
                        database.DeleteRow(tableName, row);
                        history($"Удалена запись {row.Index+1} ({tableName})");
                    }
                    catch (Exception err)
                    {
                        error($"Произошла ошибка удаления записи {row.Index+1}:\n\r{err.Message}");
                        history($"Произошла ошибка удаления записи {row.Index + 1} ({tableName}): {err.Message}");
                    }
                }
                updateGUI(tableName);
            }
        }

        /// <summary>
        /// Событие, обрабаотывающее нажатие на кнопку "Выполнить" во вкладке "Запрос"
        /// </summary>
        private void buttonExecute_Click(object sender, EventArgs e)
        {
            try
            {
                OracleDataReader dbDataReader = database.GetReader(textBoxQuery.Text.Replace("\r\n", "\n"));

                if (!dbDataReader.IsClosed)
                {
                    dataGridViewQuery.DataSource = getTableFromDbReader(dbDataReader);

                    // Отключение сортировки для столбцов
                    foreach (DataGridViewColumn column in dataGridView.Columns)
                    {
                        column.SortMode = DataGridViewColumnSortMode.NotSortable;
                    }
                    dbDataReader.Close();
                }
                history($"Выполнен запрос {treeViewQueries.SelectedNode.Text}");
            }
            catch (OracleException err)
            {
                error($"Произошла ошибка выполнения запроса:\n\r{err.Message}");
                history($"Произошла ошибка выполнения запроса \"{treeViewQueries.SelectedNode.Text}\": {err.Message}");
            };
        }

        /// <summary>
        /// Обработчик события выбора таблицы из списка
        /// </summary>
        private void treeViewTables_AfterSelect(object sender, TreeViewEventArgs e)
        {
            updateGUI(e.Node.Text);
        }

        /// <summary>
        /// Обработчик события добавления в графическую таблицу пользователем новой строки.
        /// Просиходит переход в режим добавления записей
        /// </summary>
        bool addRowMode = false;
        private void dataGridView_UserAddedRow(object sender, DataGridViewRowEventArgs e)
        {
            addRowMode = true;
        }

        /// <summary>
        /// Обработчик события выхода из строки графиеской таблицы, содержащей запись. 
        /// Если был включен режим добавления записей - запись с которой был произведён будет 
        /// записана в базу, если режим добавления не включен, но значения были 
        /// изменены вызывается редактирование записи
        /// </summary>
        private void dataGridView_RowLeave(object sender, DataGridViewCellEventArgs e)
        {
            string tableName = treeViewTables.SelectedNode.Text;
            if (addRowMode)
            {
                try
                {
                    addRowMode = false;
                    database.AddRow(tableName, dataGridView.Rows[e.RowIndex]);
                    history($"Добавлена новая запись ({e.RowIndex}) ({tableName})");
                }
                catch (Exception err)
                {
                    error($"Произошла ошибка добавления записи:\n\r{err.Message}");
                    history($"Произошла ошибка добавления записи ({tableName}): {err.Message}");
                }
                finally
                {
                    this.BeginInvoke((MethodInvoker)delegate
                    {
                        treeViewTables.Focus();
                        updateGUI(tableName);
                    });
                }
            }
            else if (dataGridView.IsCurrentRowDirty)
            {
                try
                {
                    database.EditRow(tableName, dataGridView.Rows[e.RowIndex]);
                    history($"Изменена запись с номером {e.RowIndex+1} ({tableName})");
                }
                catch (Exception err)
                {
                    error($"Произошла ошибка изменения записи с номером {e.RowIndex}:\n\r{err.Message}");
                    history($"Произошла ошибка изменения записи с номером {e.RowIndex} ({tableName}): {err.Message}");
                }
                finally
                {
                    dataGridView.CancelEdit();
                }
            }
        }

        /// <summary>
        /// Метод, обрабатывающий выбор из списка запросов
        /// Пользовательский запрос сохраняется и восстанавливается при переключении
        /// </summary>
        string customQuery = "";
        bool custom = false;
        private void treeViewQueries_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (custom)
            {
                textBoxQuery.ReadOnly = true;
                customQuery = textBoxQuery.Text;
                custom = false;
            }

            if (treeViewQueries.SelectedNode.Text == "Запросы") return;
            if (treeViewQueries.SelectedNode.Name == "NodeCustom")
            {
                textBoxQuery.ReadOnly = false;
              
                textBoxQuery.Text = customQuery.Replace("\n", "\r\n");
                custom = true;
            } 
            else
            {
                textBoxQuery.Text = queries[treeViewQueries.SelectedNode.Text].Replace("\n", "\r\n");
                buttonExecute_Click(sender, e);
            }
        }

        /// <summary>
        /// Обработчик события загрузки программы
        /// </summary>
        private void MainForm_Load(object sender, EventArgs e)
        {
            history("Программа загружена");
        }

        /// <summary>
        /// Обработчик нажатия на кнопку очистки истории
        /// </summary>
        private void buttonHistoryClear_Click(object sender, EventArgs e)
        {
            textBoxHistory.Text = "";
            buttonHistoryClear.Enabled = false;
            buttonHistorySave.Enabled = false;
        }

        /// <summary>
        /// Обработчик нажатия на кнопку сохранения истории
        /// </summary>
        private void buttonHistorySave_Click(object sender, EventArgs e)
        {
            saveFileDialog1.FileName = "history.txt";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (StreamWriter outputFile = new StreamWriter(saveFileDialog1.FileName))
                    {
                        outputFile.WriteLine(textBoxHistory.Text);
                    }
                    history("История сохранена в файл: " + saveFileDialog1.FileName);
                } catch (IOException)
                {
                    error("Ошибка сохранения истории");
                }
                
            }
        }

        private void comboBoxSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxSort.SelectedIndex != -1)
            {
                buttonSort.Enabled = true;
            }
        }
    }
}