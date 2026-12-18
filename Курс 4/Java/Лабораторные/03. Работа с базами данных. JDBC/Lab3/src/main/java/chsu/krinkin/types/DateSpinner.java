package chsu.krinkin.types;

import javax.swing.*;
import java.time.LocalDate;

public class DateSpinner extends JPanel {

    private final JSpinner day_spinner = new JSpinner(new SpinnerNumberModel(1, 1, 31, 1));
    private final JSpinner month_spinner = new JSpinner(new SpinnerNumberModel(6, 1, 12, 1));
    private final JSpinner year_spinner = new JSpinner(new SpinnerNumberModel(2021, 1900, 2100, 1));

    /**
     * Компонент задания даты
     */
    public DateSpinner() {
        super();
        this.add(day_spinner);
        this.add(month_spinner);
        this.add(year_spinner);
    }

    public LocalDate getDate() {
        return LocalDate.of((int)year_spinner.getValue(), (int)month_spinner.getValue(), (int)day_spinner.getValue());
    }
}
