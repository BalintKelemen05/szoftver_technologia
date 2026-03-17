using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hajos
{
    public class ValaszGomb : TextBox
    {
        public ValaszGomb()
        {
            BackColor = Color.LightGray;
            Multiline = true; // hogy kiférjen a szöveg
            ReadOnly = true;
            BorderStyle = BorderStyle.None;
            Cursor = Cursors.Hand;

            MouseEnter += ValaszGomb_MouseEnter;
            MouseLeave += ValaszGomb_MouseLeave;
            
        }

        private void ValaszGomb_MouseLeave(object? sender, EventArgs e)
        {
            BorderStyle = BorderStyle.None;
        }

        private void ValaszGomb_MouseEnter(object? sender, EventArgs e)
        {
            BorderStyle = BorderStyle.FixedSingle;
        }
    }
}
