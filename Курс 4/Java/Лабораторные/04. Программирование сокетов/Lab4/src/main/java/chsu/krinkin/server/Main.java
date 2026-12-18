package chsu.krinkin.server;

import chsu.krinkin.types.*;
import com.fasterxml.jackson.databind.ObjectMapper;

import java.io.*;
import java.net.*;
import java.util.ArrayList;
import java.util.List;
import java.util.concurrent.ExecutorService;
import java.util.concurrent.Executors;

public class Main {

    public static final int PORT = 8088;
    public static ObjectMapper MAPPER = new ObjectMapper(); // JSON преобразователь

    private static final List<Connection> connections = new ArrayList<>();
    public static List<Message> messages = new ArrayList<>();

    public static void main(String[] args) {
        //fillData();
        try (var serverSocket = new ServerSocket(PORT)) {
            System.out.println("Server stared. Port:" + PORT);
            ExecutorService pool = Executors.newCachedThreadPool();
            while (true) {
                var clientSocket = serverSocket.accept(); // Приём нового клиента
                var con = new Connection(clientSocket);
                connections.add(con);
                pool.submit(con);
            }
        } catch (IOException e) {
            throw new RuntimeException(e);
        }
    }

    /**
     * Отправляет сообщение всем подключенным клиентам
     * @param data - текстовые данные
     */
    public static void broadcast(String data) {
        for (Connection con : connections) {
            con.sendMessage(data);
        }
    }

    static void dropConnection(Connection con) {
        connections.remove(con);
    }

    // TODO: Убрать
    private static void fillData() {
        messages.add(new Message("Играт Имран Захаев Однорукий", "вам скидывали какой-нибудь файл по технологии карьеры, чтобы готовиться к собеседованию?"));
        messages.add(new Message("Mal' Ganis", "Всм?"));
        messages.add(new Message("Иван Калинин", "К какому собеседованию? У вас ещё не закончилась эта дисциплина?"));
        messages.add(new Message("Играт Имран Захаев Однорукий", "не закончилась"));
        messages.add(new Message("Mal' Ganis", "У них она позже нас началась"));
        messages.add(new Message("Играт Имран Захаев Однорукий", "завтра ласт"));
        messages.add(new Message("Играт Имран Захаев Однорукий", "у вас не было игры в собеседование?"));
        messages.add(new Message("Иван Калинин", "Была"));
        messages.add(new Message("Иван Калинин", "И типо будет собесы у вас"));
        messages.add(new Message("Играт Имран Захаев Однорукий", "да"));
        messages.add(new Message("Играт Имран Захаев Однорукий", "мне нужно поготовиться как интервьюеру"));
        messages.add(new Message("Иван Калинин", "Олег всех победил"));
        messages.add(new Message("Играт Имран Захаев Однорукий", "как"));
        messages.add(new Message("Иван Калинин", "Доказал что не терпила и вышел с Николаем на ринг"));
        messages.add(new Message("Иван Калинин", "У нас там многие импровизировали даже"));
        messages.add(new Message("Иван Калинин", "Типо не жестко, не будет ктакого что она скажет что вы плохо всё сделали и я не засчитываю это"));
        messages.add(new Message("Иван Калинин", "Просто как получится"));
        messages.add(new Message("Иван Калинин", "Ещё вот если не сдавал задания ей то надо сдать все, по крайне мере у нас во время этих собесов она их проверяла"));
        messages.add(new Message("Играт Имран Захаев Однорукий", "Матвей скидывает имбу я так понял"));
        messages.add(new Message("Mal' Ganis", "Да"));
        messages.add(new Message("Играт Имран Захаев Однорукий", "хахаха"));
        messages.add(new Message("Играт Имран Захаев Однорукий", "я ей последние два на сайте отправил вчера ночью, не знаю, проверит ли"));
        messages.add(new Message("Mal' Ganis", "Файл 192 мб весит"));
        messages.add(new Message("Иван Калинин", "Я решил не рисковать, там у неё с сайтом траблы были, дак распечатал всё"));
        messages.add(new Message("Играт Имран Захаев Однорукий", "тоже распечатаю утром видимо на всякий"));
        messages.add(new Message("Mal' Ganis", "Ну или так посмотри)"));
        messages.add(new Message("Играт Имран Захаев Однорукий", "хахахахаха ОЛЕГ ЛЕГЕНДА на опыте"));
        messages.add(new Message("Mal' Ganis", "Размер видоса до 202мб поднялся"));
        messages.add(new Message("Играт Имран Захаев Однорукий", "перекодирование в 4к в реальном времени"));
        messages.add(new Message("Mal' Ganis", "Примерно так собеседование идёт [Файл]"));
        messages.add(new Message("Иван Калинин", "Потому что у Олега всё больше вопросов появляется"));
        messages.add(new Message("Играт Имран Захаев Однорукий", "ахахахахах"));
        messages.add(new Message("Mal' Ganis", "Здравствуйте, я представитель компании орифлейм"));

        messages.add(new Message("OleSTEEP", "Ща как напишу Пышницкому Макс на swing-е"));
        messages.add(new Message("Иван Калинин", "Ключевая особенность Макса это поиск впна на устройстве и передача этой инфы в нужное место, у вас будет такая фича?"));
        messages.add(new Message("Играт Имран Захаев Однорукий", "хахахаххаахаха"));
        messages.add(new Message("Играт Имран Захаев Однорукий", "для последней лабы?"));
        messages.add(new Message("OleSTEEP", "Да"));
        messages.add(new Message("Играт Имран Захаев Однорукий", "имба???"));
        messages.add(new Message("Играт Имран Захаев Однорукий", "а"));
        messages.add(new Message("Играт Имран Захаев Однорукий", "свинг это для курсача же..."));
        messages.add(new Message("Играт Имран Захаев Однорукий", "спринг"));
        messages.add(new Message("Играт Имран Захаев Однорукий", "я перепутал"));
        messages.add(new Message("OleSTEEP", "Не, курсач там на vaadin"));
        messages.add(new Message("OleSTEEP", "swing это типа винформ"));
        messages.add(new Message("Играт Имран Захаев Однорукий", "поооон"));
        messages.add(new Message("Играт Имран Захаев Однорукий", "let him cook"));
    }
}
