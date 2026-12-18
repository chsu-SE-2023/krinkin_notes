package chsu.krinkin;

import chsu.krinkin.types.DateSpinner;

import javax.swing.*;
import javax.swing.table.DefaultTableModel;
import java.awt.*;
import java.sql.*;
import java.time.LocalDate;
import java.util.Vector;

public class Main {
    
    private static final String connectionString = "jdbc:ucanaccess://Lab3.mdb";
    // Скелет запроса без условий
    private static final String base_query = """
        SELECT
            %s
        FROM
            ([Движение товаров] AS Движ
            INNER JOIN [Магазин] ON Движ.[ID магазина] = [Магазин].[ID магазина])
            INNER JOIN [Товар] ON Движ.[Артикул] = [Товар].[Артикул]
    """;
    // Условие выбора по заданию
    private static final String filter = """
        WHERE
            [Товар].[Поставщик] = "Мелькомбинат"
            AND [Магазин].[Район] IN ("Октябрьский", "Первомайский")
            AND Движ.[Тип операции] = "Продажа"
            AND Движ.[Дата] Between ? And ?;
    """;
    // Выбор всех столбцов с условием
    private static final String table_query = base_query.formatted("*")+filter;
    // Аггрегатная функция с условием
    private static final String query = base_query.formatted("SUM(Движ.[Количество упаковок, шт] * [Товар].[Количество в упаковке] * Движ.[Цена руб/шт]) AS [Стоимость]")+filter;

    public static void main(String[] args) {
        var window = new JFrame();
        window.setLayout(null);
        window.setDefaultCloseOperation(JFrame.EXIT_ON_CLOSE);
        window.setSize(1400, 600);
        window.setResizable(false);

        var table = new JTable();
        var sp = new JScrollPane(table);
        sp.setBounds(200, 0, 1185, 562);
        window.add(sp);

        var label = new JLabel("Лабораторная работа №3");
        label.setBounds(25, 0, 200, 30);
        window.add(label);

        var spinnerLabel = new JLabel("Диапазон дат");
        spinnerLabel.setBounds(15, 30, 200, 30);
        window.add(spinnerLabel);

        var start_date = new DateSpinner();
        start_date.setBounds(0, 55, 200, 30);
        window.add(start_date);

        var end_date = new DateSpinner();
        end_date.setBounds(0, 90, 200, 30);
        window.add(end_date);

        var calculateButton = new JButton("Рассчитать");
        calculateButton.setBounds(40, 130, 120, 30);
        window.add(calculateButton);

        var resultLabel = new JLabel();
        resultLabel.setBounds(15, 160, 200, 30);
        window.add(resultLabel);

        try (Connection conn = DriverManager.getConnection(connectionString);
             Statement stmt = conn.createStatement()) {

            try (ResultSet result = stmt.executeQuery(base_query.formatted("*"))) {
                table.setModel(buildTableModel(result));
            }
        } catch (SQLException ex) {
            throw new RuntimeException(ex);
        }

        calculateButton.addActionListener(e -> {
            // Получение таблицы с отобранными строками
            try (Connection conn = DriverManager.getConnection(connectionString);
                 PreparedStatement stmt = conn.prepareStatement(table_query)) {

                stmt.setDate(1, Date.valueOf(start_date.getDate()));
                stmt.setDate(2, Date.valueOf(end_date.getDate()));

                try (ResultSet result = stmt.executeQuery()) {
                    table.setModel(buildTableModel(result));
                }
            } catch (SQLException ex) {
                throw new RuntimeException(ex);
            }
            // Расчёт
            resultLabel.setText("Результат: %.2f руб".formatted(calculate(start_date.getDate(), end_date.getDate())));
        });

        window.setVisible(true);
    }

    /**
     * Расчёт стоимости
     * @param start - начальная дата
     * @param end - конечная дата
     */
    private static Double calculate(LocalDate start, LocalDate end) {
        try (Connection conn = DriverManager.getConnection(connectionString);
             PreparedStatement stmt = conn.prepareStatement(query)) {

            stmt.setDate(1, Date.valueOf(start));
            stmt.setDate(2, Date.valueOf(end));

            try (ResultSet result = stmt.executeQuery()) {
                if (result.next())
                    return result.getDouble("Стоимость");
            }
        } catch (SQLException e) {
            throw new RuntimeException(e);
        }
        return -1.0;
    }

    /**
     * Построение таблицы из SQL запроса
     * @param rs - курсор запроса
     */
    public static DefaultTableModel buildTableModel(ResultSet rs) throws SQLException {
        ResultSetMetaData metaData = rs.getMetaData();
        int columnCount = metaData.getColumnCount();

        Vector<String> columnNames = new Vector<>();
        for (int column = 1; column <= columnCount; column++) {
            columnNames.add(metaData.getColumnLabel(column));
        }

        Vector<Vector<Object>> data = new Vector<>();
        while (rs.next()) {
            Vector<Object> row = new Vector<>();
            for (int columnIndex = 1; columnIndex <= columnCount; columnIndex++) {
                row.add(rs.getObject(columnIndex));
            }
            data.add(row);
        }

        return new DefaultTableModel(data, columnNames);
    }
}
