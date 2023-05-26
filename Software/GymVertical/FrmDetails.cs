using GymVertical.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GymVertical
{
    public partial class FrmDetails : Form
    {
        public Member member;

        public FrmDetails(Models.Member selectedMember)
        {
            InitializeComponent();
            member = selectedMember;
            txtFirstName.Text = member.Ime;
            txtCardNumber.Text = member.BrojKartice.ToString();
            txtLastName.Text = member.Prezime;
            txtLivingPlace.Text = member.MjestoStanovanja;
            txtPhoneNumber.Text = member.BrojMobitela;
        }
        
        
    }
}
