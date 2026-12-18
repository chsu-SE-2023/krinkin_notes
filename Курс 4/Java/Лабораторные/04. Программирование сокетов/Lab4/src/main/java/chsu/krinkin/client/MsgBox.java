package chsu.krinkin.client;

import chsu.krinkin.types.Message;

import javax.swing.*;
import java.awt.*;

public class MsgBox extends JLabel {

    public MsgBox(Message msg) {
        super();
        this.setMaximumSize(new Dimension(220, Integer.MAX_VALUE));
        this.setFont(this.getFont().deriveFont(Font.PLAIN));
        this.setText("<html><div><b>"+msg.user+"</b></div><div style='width: 220px;border: 1px solid black;'>"+msg.text+"</div></html>");

    }
}
