package chsu.krinkin.types;

/**
 * Объект сообщения от пользователя
 */
public class Message {
    public String user;
    public String text;

    public Message() {}

    public Message(String user, String text) {
        this.user = user;
        this.text = text;
    }
}
