package chsu.krinkin.types;

import java.util.ArrayList;
import java.util.List;

public class Carrier {

    private final List<Customer> operators = new ArrayList<>();
    private Runnable updateHandler = null;
    private final ResizableSemaphore semaphore = new ResizableSemaphore(1);
    
    public void setOperatorsCount(int count) {
        if (operators.size() < count) {
            for (int i = 0; i < count-operators.size(); i++) {
                operators.add(null);
            }
        }
        if (operators.size() > count) {
            for (int i = 0; i < operators.size()-count; i++) {
                Customer toDrop = operators.getLast();
                if (toDrop != null) toDrop.hang();
                operators.removeLast();
            }
        }
        semaphore.setMaxPermits(count);
        doUpdate();
    }
    
    public List<Customer> getStatus() {
        return operators;
    }
    
    public void requestOperator(Customer customer) {
        try {
            semaphore.acquire();
            var free = operators.indexOf(null);
            operators.set(free, customer);
            customer.call.start();
            doUpdate();
        } catch (InterruptedException e) {
            throw new RuntimeException(e);
        }
    }
    
    public void hangCall(Customer customer) {
        var index = operators.indexOf(customer);
        operators.set(index, null);
        customer.call.interrupt();
        semaphore.release();
        doUpdate();
    }
    
    public void setUpdateHandler(Runnable handler) {
        updateHandler = handler;
    }
    
    private void doUpdate() {
        if (updateHandler != null)
            updateHandler.run();
    }
}
