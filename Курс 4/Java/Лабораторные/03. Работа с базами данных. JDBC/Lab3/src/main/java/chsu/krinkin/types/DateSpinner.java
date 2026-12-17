package chsu.krinkin.types;

import javax.swing.*;
import java.time.LocalDate;

public class DateSpinner extends JPanel {

    private final JSpinner day_spinner = new JSpinner(new SpinnerNumberModel(1, 1, 31, 1));
    private final JSpinner month_spinner = new JSpinner(new SpinnerNumberModel(1, 1, 12, 1));
    private final JSpinner year_spinner = new JSpinner(new SpinnerNumberModel(2026, 1900, 2100, 1));

    public DateSpinner() {
        super();
        day_spinner.setBounds(0, 0, 40, 20);
        month_spinner.setBounds(40, 0, 40, 20);
        year_spinner.setBounds(80, 0, 60, 20);
        this.add(day_spinner);
        this.add(month_spinner);
        this.add(year_spinner);
    }

    @Override
    public void setBounds(int x, int y, int width, int height) {
        super.setBounds(x, y, width+200, height+30);
    }

    public LocalDate getDate() {
        return LocalDate.of((int)year_spinner.getValue(), (int)month_spinner.getValue(), (int)day_spinner.getValue());
    }
}
