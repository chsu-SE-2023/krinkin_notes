package chsu.krinkin;

import chsu.krinkin.types.CallState;
import chsu.krinkin.types.Customer;

import javax.swing.*;
import java.awt.*;
import java.awt.event.WindowAdapter;
import java.awt.event.WindowEvent;

public class CustomerWindow extends JFrame {

    private final Label state = new Label();
    private final Customer customer = new Customer();
    private final Button call;
    private final Button hangout;

    // Окно звонящего
    public CustomerWindow() throws HeadlessException {
        super();
        this.setTitle("Абонент");
        this.setSize(250, 350);
        this.setLayout(null);
        this.setResizable(false);
        
        this.addWindowListener(new WindowAdapter() {
            @Override
            public void windowClosing(WindowEvent e) {
                customer.hang();
                e.getWindow().dispose();
            }
        });

        Label number = new Label(customer.getNumber());
        number.setAlignment(Label.CENTER);
        number.setFont(new Font("Arial", Font.PLAIN, 20));
        number.setBounds(15, 50, 200, 30);
        this.add(number);

        call = new Button("Вызов");
        call.setBounds(85, 270, 70, 30);
        call.addActionListener((e) -> customer.call());
        this.add(call);

        hangout = new Button("Сбросить");
        hangout.setBounds(70, 270, 100, 30);
        hangout.addActionListener((e) -> customer.hang());
        this.add(hangout);

        state.setAlignment(Label.CENTER);
        state.setBounds(40, 100, 150, 30);
        customer.setUpdateHandler(this::updateUI);
        this.add(state);

        customer.call();
        this.updateUI();

        this.setVisible(true);
    }

    void updateUI() {
        if (customer.state == CallState.WAITING) state.setText("Ожидание...");
        if (customer.state == CallState.IN_CALL) state.setText("Вызов: %d ceк".formatted(customer.duration));
        if (customer.state == CallState.HANGED) state.setText("Вызов завершён");
        
        if (customer.state == CallState.HANGED) {
            call.setVisible(true);
            hangout.setVisible(false);
        }
        else {
            call.setVisible(false);
            hangout.setVisible(true);
        }
    }
}
