using Microsoft.VisualBasic;
using System;
using System.Windows.Forms;

namespace Homework10csharp
{
    public partial class Form1 : Form
    {

        TextBox txtName;
        RadioButton rdoYes, rdoNo, ConfirmYes, ConfirmNo;
        CheckBox chkAttractive, chkIntelligent, chkHumble;
       
        public Form1()
        {
            this.Text = "Sinner Application Form";
            this.Size = new Size(530, 520);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblTitle = new Label();
            lblTitle.Text = "Sinner Application Form";
            lblTitle.Font = new Font("Arial", 10, FontStyle.Bold);
            lblTitle.AutoSize = true;
            lblTitle.Left = (this.ClientSize.Width/2 - lblTitle.Width);
            this.Controls.Add(lblTitle);

            Label lblName = new Label();
            lblName.Text = "Name:";
            lblName.AutoSize = true;
            lblName.Location = new Point(30, 60);
            this.Controls.Add(lblName);

            txtName = new TextBox();
            txtName.Location = new Point(120, 58);
            txtName.Width = 150;
            this.Controls.Add(txtName);


            GroupBox q1 = new GroupBox();
            q1.Text = "Are you a Liar?";
            q1.AutoSize = true;
            q1.Location = new Point(30, 95);
            this.Controls.Add(q1);

            rdoYes = new RadioButton();
            rdoYes.Text = "Yes";
            rdoYes.AutoSize = true;
            rdoYes.Location = new Point(20, 25);
            q1.Controls.Add(rdoYes);
            
             rdoNo = new RadioButton();
            rdoNo.Text = "No";
            rdoNo.AutoSize = true;
            rdoNo.Location = new Point(20, 50);
            q1.Controls.Add(rdoNo);

            GroupBox q2 = new GroupBox();
            q2.Text = "What was your response to the previous question?";
            q2.AutoSize = true;
            q2.Location = new Point(30, 200);
            this.Controls.Add(q2);

            ConfirmYes = new RadioButton();
            ConfirmYes.Text = "Yes";
            ConfirmYes.AutoSize = true;
            ConfirmYes.Location = new Point(20, 35);
            q2.Controls.Add(ConfirmYes);

            ConfirmNo = new RadioButton();
            ConfirmNo.Text = "No";
            ConfirmNo.AutoSize = true;
            ConfirmNo.Location = new Point(20, 60);
            q2.Controls.Add(ConfirmNo);

            GroupBox q3 = new GroupBox();
            q3.Text = "Describe yourself (check all that apply)";
            q3.AutoSize = true;
            q3.Location = new Point(30, 305);
            this.Controls.Add(q3);

            chkAttractive = new CheckBox();
            chkAttractive.Text = "Attractive";
            chkAttractive.AutoSize = true;
            chkAttractive.Location = new Point(20, 35);
            q3.Controls.Add(chkAttractive);

            chkIntelligent = new CheckBox();
            chkIntelligent.Text = "Intelligent";
            chkIntelligent.AutoSize = true;
            chkIntelligent.Location = new Point(20, 60);
            q3.Controls.Add(chkIntelligent);

            chkHumble = new CheckBox();
            chkHumble.Text = "Humble";
            chkHumble.AutoSize = true;
            chkHumble.Location = new Point(20, 85);
            q3.Controls.Add(chkHumble);

            Button btnApply = new Button();
            btnApply.Text = "Apply";
            btnApply.Location = new Point(70, 450);
            btnApply.Width = 80;
            btnApply.Click += BtnApply_Click;
            this.Controls.Add(btnApply);

            Button btnExit = new Button();
            btnExit.Text = "Exit";
            btnExit.Location = new Point(170, 450);
            btnExit.Width = 80;
            btnExit.Click += (s, e) => this.Close();
            this.Controls.Add(btnExit);



        }

        private void BtnApply_Click(object sender, EventArgs e)
        {
            string name = string.IsNullOrWhiteSpace(txtName.Text) ? "Nameless user" : txtName.Text.Trim();


            bool isLazy = false;
            bool isLiar = false;
            bool isPrideful = false;
            bool liarComputable; // true if we can evaluate liar/honest
            bool LiarKnowable = false;
            bool devious = false;
            string msg = name + " , you are ";
            List<string> sins = new List<string>();
            List<string> goodTraits = new List<string>();

            if (ConfirmNo.Checked || ConfirmYes.Checked)
                LiarKnowable = true;

            if (rdoYes.Checked)
            {
                liarComputable = false;
                devious = true;
            }
            else
                liarComputable = true;

            if (name == "Nameless user" || LiarKnowable == false)
                isLazy = true;

            if (LiarKnowable)
            {
                if (rdoNo.Checked && ConfirmNo.Checked || rdoYes.Checked && ConfirmYes.Checked)
                    isLiar = false;
                else
                    isLiar = true;

                if (isLiar == false)
                {
                    if (chkAttractive.Checked || chkIntelligent.Checked || chkHumble.Checked)
                        isPrideful = true;
                    else
                        isPrideful = false;
                }

                if (isLiar)
                {
                    if (chkAttractive.Checked && chkIntelligent.Checked && chkHumble.Checked)
                        isPrideful = false;
                    else
                        isPrideful = true;
                }


            }

            if (isLazy)
                sins.Add("lazy");
            else
                goodTraits.Add("diligent");

            if (devious)
                sins.Add("devious");


            if (isLiar && LiarKnowable)
                sins.Add("a liar");
            else if (!isLiar && LiarKnowable)
                goodTraits.Add("honest");

            if (isPrideful && LiarKnowable)
                sins.Add("prideful");
            else if (!isPrideful && LiarKnowable)
                goodTraits.Add("humble");
            if(sins.Count > 0)
            {
                for(int i = 0; i<sins.Count;i++)
                {
                    msg += sins[i];
                    if(i< sins.Count-1) 
                        msg += " and ";
                }
                
                if(goodTraits.Count >0)
                {
                    msg += ", but you are ";
                    for(int j = 0; j< goodTraits.Count;j++)
                    {
                        msg += goodTraits[j];
                        if (j < goodTraits.Count - 1)
                            msg += " and ";
                    }
                }
            }
            else
            {
                if(goodTraits.Count >0)
                {
                    for(int i =0;i<goodTraits.Count;i++)
                    {
                        msg += goodTraits[i];
                        if(i < goodTraits.Count - 1)
                            msg += " and ";
                    }
                }
            }
            msg += "\nsinner status: ";
            if (sins.Count > 0)
            {
                msg += "Yes";
                if (goodTraits.Count > 0)
                    msg += ", but barely";
            }
            else
            {
                msg += "No";
            }
                MessageBox.Show(msg);
            
        }

    }
}
