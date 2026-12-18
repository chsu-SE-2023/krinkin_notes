package chsu.oakrinkin;

import chsu.oakrinkin.types.BinaryFile;
import com.vaadin.flow.component.button.Button;
import com.vaadin.flow.component.html.Div;
import com.vaadin.flow.component.html.H2;
import com.vaadin.flow.component.html.Paragraph;
import com.vaadin.flow.component.orderedlayout.VerticalLayout;
import com.vaadin.flow.component.textfield.IntegerField;
import com.vaadin.flow.component.textfield.TextArea;
import com.vaadin.flow.component.textfield.TextField;
import com.vaadin.flow.router.Route;

import javax.swing.*;
import java.io.EOFException;
import java.io.IOException;
import java.nio.file.Path;
import java.util.ArrayList;

@Route
public class MainView extends VerticalLayout {

    private final IntegerField countField = new IntegerField();
    private final IntegerField minValue = new IntegerField();
    private final IntegerField maxValue = new IntegerField();
    private final TextField filename = new TextField();
    private final TextArea binaryText = new TextArea();
    private final TextArea primeNums = new TextArea();

    public MainView() {
        var label = new H2("Лабораторная работа №5");
        add(label);

        var error = new Paragraph();
        error.getStyle().set("color", "red");
        add(error);

        var controls = new Div();
        controls.getStyle().set("display", "grid");
        controls.getStyle().set("grid-template-columns", "auto auto");
        controls.getStyle().set("grid-gap", "0 0.5rem");

        var fileDiv = new Div();
        fileDiv.getStyle().set("display", "grid");
        fileDiv.getStyle().set("align-content", "start");

        filename.setLabel("Имя файла");
        filename.setPlaceholder("filename.bin");
        filename.setValue("numbers.bin");
        fileDiv.add(filename);

        var readButton = new Button("Прочесть",
            event -> {
                try {
                    readAndCalculate();
                } catch (IOException e) {
                    error.setText("Произошла ошибка чтения: "+e.getMessage());
                }
            }
        );
        fileDiv.add(readButton);
        controls.add(fileDiv);

        var genDiv = new Div();
        genDiv.getStyle().set("display", "grid");

        countField.setStepButtonsVisible(true);
        countField.setLabel("Количество чисел (до)");
        countField.setValue(500);
        genDiv.add(countField);

        minValue.setStepButtonsVisible(true);
        minValue.setLabel("Минимальное значение");
        minValue.setValue(0);
        genDiv.add(minValue);

        maxValue.setStepButtonsVisible(true);
        maxValue.setLabel("Максимальное значение");
        maxValue.setValue(65565);
        genDiv.add(maxValue);
        controls.add(genDiv);

        var genButton = new Button("Сгенерировать", event -> {
            try {
                generateFileHandler();
                readAndCalculate();
            } catch (IOException e) {
                error.setText("Произошла ошибка: "+e.getMessage());
            }
        });
        genDiv.add(genButton);

        add(controls);

        var textBoxes = new Div();
        textBoxes.getStyle().set("display", "grid");
        textBoxes.getStyle().set("grid-template-columns", "auto auto");
        textBoxes.getStyle().set("grid-gap", "0 0.5rem");

        binaryText.setWidthFull();
        binaryText.setLabel("Содержимое файла");
        textBoxes.add(binaryText);

        primeNums.setWidthFull();
        primeNums.setLabel("Простые числа");
        textBoxes.add(primeNums);

        add(textBoxes);
    }

    void generateFileHandler() throws IOException {
        var file = new BinaryFile(Path.of(filename.getValue()));
        file.generateFile(countField.getValue(), minValue.getValue(), maxValue.getValue());
    }

    /**
     * Чтение из файла и подсчёт простых. Суть в том, чтобы прочесть
     * одно число, сравнить с текущим максимумом и если оно больше, то
     * просчитать все простые числа до него. Наконец каждое прочитанное число
     * удаляется из массива простых и это будет верно, потому что простые
     * до него самого уже просчитаны и это число будет удалено если оно там было
     */
    void readAndCalculate() throws IOException {
        var primes = new ArrayList<Integer>();
        var maxValue = 0;

        var file = new BinaryFile(Path.of(filename.getValue()));
        try (var stream = file.getFileStream()) {
            int number;
            binaryText.setValue("");
            while ((number = stream.readInt()) != -1) {
                binaryText.setValue(binaryText.getValue() + number + "\n");
                if (number > maxValue) {
                    for (int num = maxValue; num <= number; num++) {
                        if (isPrime(num)) primes.add(num);
                    }
                    maxValue = number;
                }
                primes.remove((Object)number);
            }
        }
        catch (EOFException ignored) {}

        primeNums.setValue("");
        primes.forEach((x) -> primeNums.setValue(primeNums.getValue() + x + "\n"));
    }

    /**
     * Какой-то умный алгоритм нахождения простых чисел из Интернета
     * Он работает - я проверил, а как он работает - я не проверил
     */
    private static boolean isPrime(int n) {
        if (n < 2) {
            return false;
        }
        if (n == 2 || n == 3) {
            return true;
        }
        if (n % 2 == 0 || n % 3 == 0) {
            return false;
        }
        for (long i = 5; i * i <= n; i += 6) {
            if (n % i == 0 || n % (i + 2) == 0) {
                return false;
            }
        }
        return true;
    }
}
