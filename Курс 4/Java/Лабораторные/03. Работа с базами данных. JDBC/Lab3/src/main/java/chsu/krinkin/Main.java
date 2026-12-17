package chsu.krinkin;

import chsu.krinkin.types.DateSpinner;

import javax.swing.*;
import javax.swing.table.DefaultTableModel;
import java.sql.*;
import java.time.LocalDate;
import java.util.Vector;

public class Main {
    
    private static final String connectionString = "jdbc:ucanaccess://Lab3.mdb";
    private static final String base_query = """
            SELECT
                %s
            FROM
                ([Движение товаров] AS Движ
                INNER JOIN [Магазин] ON Движ.[ID магазина] = [Магазин].[ID магазина])
                INNER JOIN [Товар] ON Движ.[Артикул] = [Товар].[Артикул]
            WHERE
                [Товар].[Поставщик] = "Мелькомбинат"
                AND [Магазин].[Район] IN ("Октябрьский", "Первомайский")
                AND Движ.[Тип операции] = "Продажа"
                AND Движ.[Дата] Between ? And ?;
        """;
    private static final String table_query = base_query.formatted("*");
    private static final String query = base_query.formatted("SUM(Движ.[Количество упаковок, шт] * [Товар].[Количество в упаковке] * Движ.[Цена руб/шт]) AS [Стоимость]");

    public static void main(String[] args) {
        var window = new JFrame();
        window.setLayout(null);
        window.setDefaultCloseOperation(JFrame.EXIT_ON_CLOSE);
        window.setSize(1200, 600);
        window.setResizable(false);

        var table = new JTable();
        var sp = new JScrollPane(table);
        sp.setBounds(200, 0, 1000, 600);
        window.add(sp);

        var label = new JLabel("Lab 3");
        window.add(label);

        var start_date = new DateSpinner();
        start_date.setBounds(0, 0, 0, 0);
        window.add(start_date);

        var end_date = new DateSpinner();
        end_date.setBounds(0, 60, 0, 0);
        window.add(end_date);

        try (Connection conn = DriverManager.getConnection(connectionString);
             PreparedStatement stmt = conn.prepareStatement(table_query)) {

            stmt.setDate(1, Date.valueOf(LocalDate.of(2021, 6, 1)));
            stmt.setDate(2, Date.valueOf(LocalDate.of(2021, 6, 4)));

            try (ResultSet result = stmt.executeQuery()) {
                table.setModel(buildTableModel(result));
            }
        } catch (SQLException e) {
            throw new RuntimeException(e);
        }

        window.setVisible(true);
    }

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
