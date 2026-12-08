using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DataBaseApp
{
    public partial class DbConnectionDialog : Form
    {
        public RemoteConnection? Connection = null;

        public DbConnectionDialog()
        {
            InitializeComponent();
            buttonOK.DialogResult = DialogResult.None;
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            Connection = new RemoteConnection()
            {
                address = textBoxAddress.Text,
                userId = textBoxUserId.Text,
                password = textBoxPassword.Text
            };
            this.DialogResult = DialogResult.OK;
        }
    }
}
