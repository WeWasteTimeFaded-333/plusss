using System.Web;

namespace WinFormsApp1
{
    public partial class FormGame : Form
    {
        int num = 1;
        int target = 15;
        int countSteps = 0;
        Random rnd = new Random();
        public FormGame()
        {
            InitializeComponent();
        }

        int CalcSteps(int num)
        {
            int count = 0;
            while (num > 1)
            {
                if (num % 2 == 0)

                    num = num / 2;

                else

                    num--;
                count++;
            }
            return count;
        }

        void CheckStep()
        {
            countSteps++;
            labelCountSteps.Text = "Steps:" + countSteps.ToString();
            labelCurrent.Text = num.ToString();
            string message = "";

            if (num == target)
            {
                int rightSteps = CalcSteps(target);
                if (rightSteps == countSteps)
                {
                    message = "Win, congratulations!";
                }
                else
                {
                    message = "Not worth";
                }
            }
            else
                if (num > target)
                    message = "Loss, good luck next time!";
            if (message != "")
            {
                MessageBox.Show(message);
                num = 1;
                labelCurrent.Text = num.ToString();
                countSteps = 0;
                labelCountSteps.Text = "Steps:" + countSteps.ToString();
            }
        }

        private void buttonPlus_Click(object sender, EventArgs e)
        {
            num++;
            CheckStep();
        }

        private void buttonMulti_Click(object sender, EventArgs e)
        {
            num *= 2;
            CheckStep();
        }

        private void buttonRandom_Click(object sender, EventArgs e)
        {
            target = rnd.Next(10, 200);
            labelTarget.Text = target.ToString();
        }

        private void buttonSetNum_Click(object sender, EventArgs e)
        {
            try
            {


                target = Convert.ToInt32(textBoxInput.Text);
                labelTarget.Text = target.ToString();
            }
            catch
            {
                MessageBox.Show("Need a number");
            }
        }

        private void buttonReset_Click(object sender, EventArgs e)
        {
            num = 1;
            target = 15;          
            countSteps = 0;

            labelCurrent.Text = num.ToString();
            labelCountSteps.Text = "Steps:" + countSteps.ToString();

            textBoxInput.Clear(); 

            
            labelTarget.Text = target.ToString();
        }
    }
}
