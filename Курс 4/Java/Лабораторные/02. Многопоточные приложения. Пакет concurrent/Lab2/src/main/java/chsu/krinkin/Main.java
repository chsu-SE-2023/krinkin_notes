package chsu.krinkin;

import javax.swing.*;
import javax.swing.table.DefaultTableModel;

import chsu.krinkin.types.Carrier;

import java.awt.*;
import java.util.Arrays;

public class Main {

    public static Carrier carrier = new Carrier();
    private static JTable table = null;

    // Окно Станции
    public static void main(String[] args) {
        JFrame window = new JFrame("Lab2");
        window.setLayout(null);
        window.setDefaultCloseOperation(WindowConstants.EXIT_ON_CLOSE);
        window.setSize(500, 500);
        window.setResizable(false);

        String[] columnNames = { "Оператор", "Абонент" };
        DefaultTableModel data = new DefaultTableModel(columnNames, 0);
        table = new JTable(data);
        JScrollPane sp = new JScrollPane(table);
        sp.setBounds(20, 20, 450, 380);
        window.add(sp);

        Label countL = new Label("Операторов:");
        countL.setAlignment(Label.RIGHT);
        countL.setBounds(90, 415, 90, 30);
        window.add(countL);

        SpinnerNumberModel model = new SpinnerNumberModel(5, 0, Integer.MAX_VALUE, 1);
        JSpinner count = new JSpinner(model);
        count.setBounds(180, 415, 60, 30);
        count.addChangeListener((e) -> carrier.setOperatorsCount((int)count.getValue()));
        window.add(count);
        
        carrier.setOperatorsCount(3);
        count.setValue(3);
        
        Button newC = new Button("Новый абонент");
        newC.setBounds(240, 415, 130, 30);
        newC.addActionListener((e) -> new CustomerWindow());
        window.add(newC);
        
        carrier.setUpdateHandler(Main::updateUI);
        updateUI();

        window.setVisible(true);
    }

    private synchronized static void updateUI() {
        DefaultTableModel tm = (DefaultTableModel)table.getModel();
        var status = carrier.getStatus();
        tm.setRowCount(0);
        for (int i = 0; i < status.size(); i++) {
            tm.addRow(Arrays.asList("Оператор "+(i+1), status.get(i) == null ? "Свободен" : status.get(i).getNumber()).toArray());
        }
    }
}
