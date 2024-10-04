using BLLClassLibrary.Entities;
using BLLClassLibrary.Enums;
using Size = System.Drawing.Size;

namespace Desktop_App
{
    public partial class MainForm : Form
    {
        private Rectangle buttonOriginalSize;
        private Rectangle originalFormSize;
        private Rectangle LoginTxtBoxOriginalSize;
        private Rectangle PasswordTxtBoxOriginalSize;
        private Rectangle ImageOriginalSize;
        private Rectangle WelcomeLabelOriginalSize;

        
        public MainForm()
        {
            InitializeComponent();
        }
        private void SubmitButton_Click(object sender, EventArgs e)
        {
            string login = LoginTxtBox.Text;
            string password = (PasswordTxtBox.Text);
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please fill in all the required data");
                return;
            }
            if (login == "Admin" && password == "123")
            {
                User employee = new Employee(0, login, null, "+31687224488", "admin@gmail.com", null, password, Role.Admin);
                EmployeeForm employeeForm = new EmployeeForm(employee);
                employeeForm.Show();
            }
            else
            {
                MessageBox.Show("Incorrect cridentials");
            }

        }

        // form resize 
        private void MainForm_Load(object sender, EventArgs e)
        {
            originalFormSize = new Rectangle(this.Location.X, this.Location.Y, this.Size.Width, this.Size.Height);
            buttonOriginalSize = new Rectangle(SubmitButton.Location.X, SubmitButton.Location.Y, SubmitButton.Size.Width, SubmitButton.Size.Height);
            LoginTxtBoxOriginalSize = new Rectangle(LoginTxtBox.Location.X, LoginTxtBox.Location.Y, LoginTxtBox.Size.Width, LoginTxtBox.Size.Height);
            PasswordTxtBoxOriginalSize = new Rectangle(PasswordTxtBox.Location.X, PasswordTxtBox.Location.Y, PasswordTxtBox.Size.Width, PasswordTxtBox.Size.Height);
            ImageOriginalSize = new Rectangle(PictureBox.Location.X, PictureBox.Location.Y,
                PictureBox.Size.Width, PictureBox.Size.Height);
            WelcomeLabelOriginalSize = new Rectangle(WelcomeLabel.Location.X, WelcomeLabel.Location.Y,
                WelcomeLabel.Size.Width, WelcomeLabel.Size.Height);
        }

        private void resizeControl(Rectangle r, Control c)
        {
            float xRatio = (float)(this.Width) / (float)(originalFormSize.Width);
            float yRatio = (float)(this.Height) / (float)(originalFormSize.Height);

            int newX = (int)(r.Location.X * xRatio);
            int newY = (int)(r.Location.Y * yRatio);

            int newWidth = (int)(r.Width * xRatio);
            int newHeight = (int)(r.Height * yRatio);

            c.Location = new Point(newX, newY);
            c.Size = new Size(newWidth, newHeight);
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
            resizeControl(buttonOriginalSize, SubmitButton);
            resizeControl(LoginTxtBoxOriginalSize, LoginTxtBox);
            resizeControl(PasswordTxtBoxOriginalSize, PasswordTxtBox);
            resizeControl(ImageOriginalSize, PictureBox);
            resizeControl(WelcomeLabelOriginalSize, WelcomeLabel);


        }
    }
}
