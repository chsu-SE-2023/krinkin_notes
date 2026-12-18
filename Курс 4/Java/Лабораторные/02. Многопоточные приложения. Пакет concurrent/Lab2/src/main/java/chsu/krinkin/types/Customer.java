package chsu.krinkin.types;

import chsu.krinkin.Main;

import java.util.Random;

public class Customer {
    
    public Thread call;
    public CallState state = CallState.WAITING;
    public int duration = 0;
    
    private final String number = genNumber();
    private Runnable updateHandler = null;
    private Thread callRequest;
    
    public String getNumber() {
        return number;
    }

    private String genNumber() {
        Random r = new Random();
        return "+7" +
                String.format("%03d", r.nextInt(1000)) +
                String.format("%03d", r.nextInt(1000)) +
                String.format("%02d", r.nextInt(100)) +
                String.format("%02d", r.nextInt(100));
    }

    /**
     * Создание нового потока вызова и отправка запроса на Станцию
     */
    public void call() {
        state = CallState.WAITING;
        call = new Thread(() -> {
            while (true) {
                try {
                    Thread.sleep(1000);
                } catch (InterruptedException e) {
                    throw new RuntimeException(e);
                }
                duration++;
                doUpdate();
            }
        });
        
        callRequest = new Thread(() -> {
            doUpdate();
            Main.carrier.requestOperator(this);
            state = CallState.IN_CALL;
            doUpdate();
        });
        callRequest.start();
    }

    /**
     * Запрос на завершение вызова
     */
    public void hang() {
        if (state == CallState.HANGED) return;
        if (state == CallState.WAITING)
            callRequest.interrupt();
        else
            Main.carrier.hangCall(this);
        duration = 0;
        state = CallState.HANGED;
        doUpdate();
    }

    /**
     * Установка функции обработчика, которая будет вызвана
     * при обновлении состояния звонка
     * @param handler - функция
     */
    public void setUpdateHandler(Runnable handler) {
        updateHandler = handler;
    }
    
    private void doUpdate() {
        if (updateHandler != null)
            updateHandler.run();
    }
}
