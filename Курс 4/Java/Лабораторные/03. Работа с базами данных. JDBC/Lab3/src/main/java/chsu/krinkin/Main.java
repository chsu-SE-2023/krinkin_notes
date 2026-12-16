package chsu.krinkin;

import java.sql.*;

public class Main {
    
    private static final String connectionString = "jdbc:ucanaccess://Z:/Documents/Study/Курс 4/Java/Лабораторные/03. Работа с базами данных. JDBC/Lab3/Lab3.mdb";

    public static void main(String[] args) {
        
        String query = """
            SELECT
                SUM(Движ.[Количество упаковок, шт] * [Товар].[Количество в упаковке] * Движ.[Цена руб/шт]) AS [Стоимость]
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
        
        try (Connection conn = DriverManager.getConnection(connectionString);
             PreparedStatement stmt = conn.prepareStatement(query)) {

            stmt.setDate(1, new Date(2021, 6, 1));
            stmt.setDate(2, new Date(2021, 6, 4));
            
            try (ResultSet rs = stmt.executeQuery()) {
                while (rs.next()) {
                    System.out.println(rs.getDouble("Стоимость"));
                }
            }
        } catch (SQLException e) {
            throw new RuntimeException(e);
        }
    }
}
