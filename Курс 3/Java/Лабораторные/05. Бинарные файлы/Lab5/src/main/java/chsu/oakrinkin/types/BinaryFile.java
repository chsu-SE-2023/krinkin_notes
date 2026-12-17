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

    public void generateFile(int size) {
        try (DataOutputStream out = new DataOutputStream(Files.newOutputStream(this.path, CREATE, WRITE, TRUNCATE_EXISTING))) {
            Random random = new Random();
            for (int i = 0; i < random.nextInt(size); i++) {
                int number = random.nextInt(10000);
                out.writeInt(number);
            }
        } catch (IOException e) {
            throw new RuntimeException(e);
        }
    }

    public DataInputStream getFileStream() throws IOException {
        return new DataInputStream(
                new BufferedInputStream(Files.newInputStream(this.path))
        );
    }
}
