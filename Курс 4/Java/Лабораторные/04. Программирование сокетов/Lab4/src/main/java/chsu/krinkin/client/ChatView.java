package chsu.krinkin.client;

import java.awt.Component;
import java.awt.GridBagConstraints;
import java.awt.GridBagLayout;
import java.awt.Insets;
import javax.swing.*;

/**
 * Компонент панель с чатом
 */
public class ChatView extends JPanel {
    public enum Side { LEFT, RIGHT }

    private final GridBagConstraints gbc = new GridBagConstraints();
    private final Component topGlue = Box.createVerticalGlue();
    private int messageRow = 1;

    public ChatView() {
        super(new GridBagLayout());
        gbc.gridx = 0;
        gbc.weightx = 1.0;
        initTopGlue();
    }

    private void initTopGlue() {
        GridBagConstraints glueGbc = new GridBagConstraints();
        glueGbc.gridx = 0;
        glueGbc.gridy = 0;
        glueGbc.weightx = 1.0;
        glueGbc.weighty = 1.0;
        glueGbc.fill = GridBagConstraints.BOTH;
        super.add(topGlue, glueGbc);
    }

    public void addItem(Component comp, Side side) {
        int row = messageRow++;

        gbc.gridy = row;
        gbc.weighty = 0.0;
        gbc.fill = GridBagConstraints.NONE;
        gbc.insets = new Insets(row == 1 ? 0 : 10, 0, 0, 0);
        gbc.anchor = (side == Side.LEFT)
                ? GridBagConstraints.LINE_START
                : GridBagConstraints.LINE_END;

        add(comp, gbc);
        revalidate();
        repaint();
    }

    public void clear() {
        messageRow = 1;
        this.removeAll();
        initTopGlue();
        revalidate();
        repaint();
    }
}
