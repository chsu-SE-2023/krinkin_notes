package chsu.krinkin.server;

import chsu.krinkin.types.Command;
import chsu.krinkin.types.Message;
import com.fasterxml.jackson.core.JsonProcessingException;

import java.io.BufferedReader;
import java.io.IOException;
import java.io.InputStreamReader;
import java.io.PrintWriter;
import java.net.Socket;

/**
 * Оьъект подключения, созданного клиентом
 */
public class Connection implements Runnable {

    private final Socket socket;
    private PrintWriter out;

    public Connection(Socket socket) {
        this.socket = socket;
    }

    /**
     * отправка сообщения подключенному клиенту
     * @param data - текстовые данные
     */
    void sendMessage(String data) {
        if (out != null) {
            out.println(data);
        }
    }

    /**
     * Получение сообщения от клиента
     * @param msg - сообщение
     */
    public void receiveMessage(Message msg) {
        try {
            Main.broadcast(
                Main.MAPPER.writeValueAsString(
                    new Command("new_msg", Main.MAPPER.writeValueAsString(msg))
                )
            );
            Main.messages.add(msg);
        } catch (JsonProcessingException e) {
            throw new RuntimeException(e);
        }
    }

    /**
     * Отправка клиенту истории сообщений
     */
    void sendHistory() {
        try {
            out.println(
                    Main.MAPPER.writeValueAsString(
                            new Command("history", Main.MAPPER.writeValueAsString(Main.messages))
                    )
            );
        } catch (JsonProcessingException e) {
            throw new RuntimeException(e);
        }
    }

    @Override
    public void run() {
        try (
            socket;
            BufferedReader in = new BufferedReader(
                    new InputStreamReader(socket.getInputStream())
            )
        ) {
            this.out = new PrintWriter(socket.getOutputStream(), true);

            String msg;
            while ((msg = in.readLine()) != null) {
                System.out.println(msg);
                Command command = Main.MAPPER.readValue(msg, Command.class);
                switch (command.type) {
                    case "msg": { receiveMessage(Main.MAPPER.readValue(command.data, Message.class)); break; }
                    case "new_user": { sendHistory(); break; }
                }
            }
        } catch (IOException e) {
            System.out.println("Client disconnected: " + e);
        }
    }
}
