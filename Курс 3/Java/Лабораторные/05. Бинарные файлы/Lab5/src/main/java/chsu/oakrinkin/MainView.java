package chsu.oakrinkin;

import chsu.oakrinkin.types.BinaryFile;
import com.vaadin.flow.component.Unit;
import com.vaadin.flow.component.button.Button;
import com.vaadin.flow.component.html.Div;
import com.vaadin.flow.component.html.H2;
import com.vaadin.flow.component.orderedlayout.VerticalLayout;
import com.vaadin.flow.component.textfield.IntegerField;
import com.vaadin.flow.component.textfield.TextArea;
import com.vaadin.flow.component.textfield.TextField;
import com.vaadin.flow.router.Route;

import java.io.EOFException;
import java.io.IOException;
import java.nio.file.Path;

@Route
public class MainView extends VerticalLayout {

    private final IntegerField countField = new IntegerField();
    private final TextField filename = new TextField();
    private final TextArea binaryText = new TextArea();

    public MainView() {
        var label = new H2("Лабораторная работа №5");
        add(label);

        var fileCreate = new Div();
        fileCreate.getStyle().set("display", "grid");
        fileCreate.getStyle().set("grid-template-columns", "auto auto");
        fileCreate.getStyle().set("grid-gap", "0 1rem");

        var genButton = new Button("Сгенерировать",
                event -> generateFileHandler());
        fileCreate.add(genButton);

        filename.setPlaceholder("Имя файла");
        filename.setValue("numbers.bin");
        fileCreate.add(filename);

        var readButton = new Button("Прочесть",
                event -> {
                    try {
                        readFileHandler();
                    } catch (IOException e) {
                        throw new RuntimeException(e);
                    }
                });
        fileCreate.add(readButton);

        countField.setStepButtonsVisible(true);
        countField.setLabel("Количество чисел");
        countField.setValue(20);
        fileCreate.add(countField);

        add(fileCreate);

        binaryText.setWidthFull();
        binaryText.setMaxWidth(50, Unit.PERCENTAGE);
        binaryText.setLabel("Содержимое файла");
        add(binaryText);
    }

    void generateFileHandler() {
        var file = new BinaryFile(Path.of(filename.getValue()));
        file.generateFile(countField.getValue());
    }

    void readFileHandler() throws IOException {
        var file = new BinaryFile(Path.of(filename.getValue()));
        try (var stream = file.getFileStream()) {
            int number = -1;
            binaryText.setValue("");
            while ((number = stream.readInt()) != -1) {
                binaryText.setValue(binaryText.getValue() + number + "\n");
            }
        } catch (EOFException ignored) {}
    }
}
