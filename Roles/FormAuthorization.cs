using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Roles.ModelFolder;

namespace Roles
{
    public partial class FormAuthorization : Form
    {
        public FormAuthorization()
        {
            InitializeComponent();
        }

        public static Users Enter_user;

        private void buttonEnter_Click(object sender, EventArgs e)
        {
            Enter_user = null;
            ModelEF modelEF = new ModelEF();
            Enter_user = modelEF.Users.FirstOrDefault(x => x.Login == textBoxLogin.Text && x.Password == textBoxPassword.Text);
            if ( Enter_user != null )
            {
                switch (Enter_user.RoleID)
                {
                    case 1:
                        FormManager formManager = new FormManager();
                        formManager.ShowDialog();
                        break;
                    case 2:
                        FormSeller formSeller = new FormSeller();
                        formSeller.ShowDialog();
                        break;
                    case 3:
                        FormDirector formDirector = new FormDirector();
                        formDirector.ShowDialog();
                        break;
                        default: throw new ArgumentException("Роль не найдена!");
                }
            }
        }
    }
}
