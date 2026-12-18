package chsu.krinkin.types;

/**
 * Объект, передающий команду между севером и клиентом
 */
public class Command {
    public String type;
    public String data;

    public Command() {}

    public Command(String type, String data) {
        this.type = type;
        this.data = data;
    }
}
