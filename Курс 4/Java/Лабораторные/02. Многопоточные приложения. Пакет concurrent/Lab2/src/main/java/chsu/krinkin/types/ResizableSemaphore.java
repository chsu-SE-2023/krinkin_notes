package chsu.krinkin.types;

import java.util.concurrent.Semaphore;

/**
 * Семафор, размер которого можно изменить, сохранив
 * текущее состояние
 */
public class ResizableSemaphore extends Semaphore {
    private int maxPermits;

    public ResizableSemaphore(int initialPermits) {
        super(initialPermits, false);
        this.maxPermits = initialPermits;
    }

    public synchronized void setMaxPermits(int newMaxPermits) {
        if (newMaxPermits < 0) {
            throw new IllegalArgumentException("Permits cannot be negative");
        }
        int delta = newMaxPermits - this.maxPermits;
        if (delta > 0) {
            release(delta);
        } else if (delta < 0) {
            reducePermits(-delta);
        }
        this.maxPermits = newMaxPermits;
    }

    public synchronized int getMaxPermits() {
        return this.maxPermits;
    }
}