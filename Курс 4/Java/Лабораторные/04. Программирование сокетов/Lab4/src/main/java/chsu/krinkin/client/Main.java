package chsu.krinkin.client;

import chsu.krinkin.types.*;
import com.fasterxml.jackson.core.type.TypeReference;
import com.fasterxml.jackson.databind.ObjectMapper;

import javax.swing.*;
import java.awt.*;
import java.io.*;
import java.net.Socket;
import java.util.ArrayList;
import java.util.Objects;
import java.util.Random;

public class Main {

    public static ObjectMapper MAPPER = new ObjectMapper();

    public static Socket socket;
    public static BufferedReader in;
    public static PrintWriter out;
    public static ChatView chatView = new ChatView();
    public static JScrollPane scroll = new JScrollPane(chatView);
    public static JTextField nameBox = new JTextField();

    public static void main(String[] args) {
        try {
            for (UIManager.LookAndFeelInfo info : UIManager.getInstalledLookAndFeels()) {
                if ("Metal".equals(info.getName())) {
                    UIManager.setLookAndFeel(info.getClassName());
                    break;
                }
            }
        } catch (Exception e) {
            try {
                UIManager.setLookAndFeel(UIManager.getCrossPlatformLookAndFeelClassName());
            } catch (Exception ignored) {
            }
        }

        var window = new JFrame("MAXIM");
        window.setLayout(null);
        window.setDefaultCloseOperation(JFrame.EXIT_ON_CLOSE);
        window.setSize(600, 800);
        window.setResizable(false);

        chatView.setMaximumSize(new Dimension(400, Integer.MAX_VALUE));
        scroll.setBounds(0, 20, 600, 730);
        window.add(scroll);

        var sendBox = new JTextField();
        sendBox.setBounds(0, 750, 490, 21);
        window.add(sendBox);

        var sendButton = new JButton("Отправить");
        sendButton.setEnabled(false);
        sendButton.setBounds(490, 750, 110, 20);
        window.add(sendButton);

        nameBox.setBounds(0, 0, 470, 21);
        nameBox.setText("Пользователь "+new Random().nextInt(0, Integer.MAX_VALUE));
        window.add(nameBox);

        sendButton.addActionListener((event) -> {
                sendMessage(new Message(nameBox.getText(), sendBox.getText()));
                sendBox.setText("");
            }
        );

        var connectButton = new JButton("Подключиться");
        connectButton.setBounds(470, 0, 130, 20);
        window.add(connectButton);
        connectButton.addActionListener((e) -> {
            try {
                connectAs(nameBox.getText());
                sendButton.setEnabled(true);
            } catch (IOException ex) {
                throw new RuntimeException(ex);
            }
        });

        window.setVisible(true);
    }

    /**
     * Пролистывает панель с чатом вниз
     */
    private static void scrollDown() {
        SwingUtilities.invokeLater(() -> {
            JScrollBar verticalBar = scroll.getVerticalScrollBar();
            verticalBar.setValue(verticalBar.getMaximum());
        });
    }

    /**
     * Отправляет сообщение на сервер
     * @param msg - объект сообщения
     */
    private static void sendMessage(Message msg) {
        try {
            out.println(MAPPER.writeValueAsString(new Command("msg", MAPPER.writeValueAsString(msg))));
        } catch (IOException e) {
            throw new RuntimeException(e);
        }
    }

    /**
     * Открывает новый сокет с указанным именем пользователя
     * @param userName - имя пользователя
     * @throws IOException - подключение не удалось
     */
    private static void connectAs(String userName) throws IOException {
        socket = new Socket("127.0.0.1", 8088);
        in = new BufferedReader(new InputStreamReader(socket.getInputStream()));
        out = new PrintWriter(socket.getOutputStream(), true);

        chatView.clear();

        out.println(MAPPER.writeValueAsString(new Command("new_user", userName)));
        // Получение всей истории сообщений
        String resp = in.readLine();
        if (resp != null) {
            var command = MAPPER.readValue(resp, Command.class);
            if (Objects.equals(command.type, "history")) {
                var chat_history = MAPPER.readValue(command.data, new TypeReference<ArrayList<Message>>() {});
                chat_history.forEach((msg) ->
                        chatView.addItem(
                                new MsgBox(msg),
                                Objects.equals(msg.user, nameBox.getText()) ? ChatView.Side.RIGHT : ChatView.Side.LEFT
                        )
                );
                scrollDown();
            }
        }

        // Поток прослушивания событий от сервера
        new Thread(() -> {
            try {
                String serverMessage;
                while ((serverMessage = in.readLine()) != null) {
                    var com = MAPPER.readValue(serverMessage, Command.class);
                    System.out.println(serverMessage);
                    if (Objects.equals(com.type, "new_msg")) {
                        var msg = MAPPER.readValue(com.data, Message.class);
                        chatView.addItem(
                                new MsgBox(msg),
                                Objects.equals(msg.user, nameBox.getText()) ? ChatView.Side.RIGHT : ChatView.Side.LEFT
                        );
                        scrollDown();
                    }
                }
            } catch (IOException e) {
                throw new RuntimeException(e);
            }
        }).start();
    }
}
