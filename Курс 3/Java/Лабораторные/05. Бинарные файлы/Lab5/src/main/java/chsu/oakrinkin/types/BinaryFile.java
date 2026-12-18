package chsu.oakrinkin.types;

import java.io.*;
import java.nio.file.Files;
import java.nio.file.Path;
import java.util.Random;

import static java.nio.file.StandardOpenOption.*;

public class BinaryFile {

    Path path;

    public BinaryFile(Path path) {
        this.path = path;
    }

    /**
     * Генерирует случайный двоичный файл
     * @param size - количество чисел
     * @param min - минимальное число
     * @param max - максимальное число
     */
    public void generateFile(int size, int min, int max) throws IOException {
        try (DataOutputStream out = new DataOutputStream(Files.newOutputStream(this.path, CREATE, WRITE, TRUNCATE_EXISTING))) {
            Random random = new Random();
            for (int i = 0; i < random.nextInt(size); i++) {
                int number = random.nextInt(min, max);
                out.writeInt(number);
            }
        }
    }

    /**
     * Возвращает бинарный поток для чтения
     * @return бинарный поток для чтения
     * @throws IOException - открыть не удалось
     */
    public DataInputStream getFileStream() throws IOException {
        return new DataInputStream(
                new BufferedInputStream(Files.newInputStream(this.path))
        );
    }
}
