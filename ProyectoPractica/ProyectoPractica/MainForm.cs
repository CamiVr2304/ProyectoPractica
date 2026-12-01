/*
 * Created by SharpDevelop.
 * User: CC2_PC20
 * Date: 01/12/2026
 * Time: 01:36 p. m.
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ProyectoPractica
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class FrmLogin : Form
	{
		public FrmLogin()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void MainFormLoad(object sender, EventArgs e)
		{
			
		}
		void BtnEntrarClick(object sender, EventArgs e)
		{
			 if (txtUsuario.Text == "" || txtContraseña.Text == "")
            {
                MessageBox.Show("Escribe tu usuario y contraseña");
            }
            else
            {
                FrmLogin menu = new FrmLogin();
                this.Hide();
                menu.ShowDialog();
                this.Close();
            }
		}
	}
}
