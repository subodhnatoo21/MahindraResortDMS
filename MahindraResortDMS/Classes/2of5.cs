using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.VisualBasic;

namespace BarcodePRINTER
{
  public  class _2of5
    {
        private string Text_Input;
        private string Text_Raw;
        private string End_Sequence;
        private Char Start_Code;
        private Char Stop_Code;
        private string Function_1;
        private int F;
        private string Text_Output;
        private string Correct_Text;
        private string Printable_Text;
        private string Enc_Method;
        private long PreCheckTotal;
        private int PreCheckVal;
        private long Current_Val;
        private int Check_Val;
        private int Switch;
        private int I;
        private int Check_Digit;
        private string Current_Method;
        private string New_Line;
        private string This_Char;
        private int  This_CharNum;
        private int Lead_Char;
        private string AddOn_2;
        private string AddOn_5;
        private string AddOn_TextFinal;
        private string HR_Text;
        private int Text_Len;
        //END OF DECLARACTIONS


        public string PrecisionID_ITF(string Text_Input)
        {
            End_Sequence = "  ";
            Text_Output = ""; 
            Text_Input =Text_Input.Trim();
            Correct_Text = "";
            Text_Len = Text_Input.Length;
            for (I = 1; I <= Text_Len; I++)
            {
              
               // if (Information.IsNumeric(Strings.Mid(Text_Input, I, 1)))
                    Correct_Text = Correct_Text + Strings.Mid(Text_Input, I, 1);
            }
           
            Text_Input = Correct_Text;
            if ((Text_Input.Length  % 2) == 1)
                Text_Input = "0" + Text_Input;
            Start_Code = Strings.ChrW(203);
            Stop_Code = Strings.ChrW(204);
            Text_Len = Strings.Len(Text_Input);
            for (I = 1; I <= Text_Len; I += 2)
            {
                This_CharNum = Convert.ToInt32(Conversion.Val((Strings.Mid(Text_Input, I, 2))));
                if (This_CharNum < 94)
                    Text_Output = Text_Output + Strings.ChrW(This_CharNum + 33);
                if (This_CharNum > 93)
                    Text_Output = Text_Output + Strings.ChrW(This_CharNum + 103);
            }
            return Start_Code + Text_Output + Stop_Code + End_Sequence;
        }


        //public string PrecisionID_MOD10(string Text_Input)
        //{
        //    // This is a general MOD10 function like the one required for EAN and UPC
        //    Correct_Text = "";
        //    Text_Len = Strings.Len(Text_Input);
        //    for (I = 1; I <= Text_Len; I++)
        //    {
        //        //Add all numbers to Correct_Text string
        //        if (Information.IsNumeric(Strings.Mid(Text_Input, I, 1)))
        //            Correct_Text = Correct_Text + Strings.Mid(Text_Input, I, 1);
        //    }
        //    //<<<< Generate MOD 10 check digit >>>>
        //    Switch = 3;
        //    PreCheckTotal = 0;
        //    Text_Len = Strings.Len(Text_Input);
        //    for (I = Text_Len; I >= 1; I += -1)
        //    {
        //        //Get the value of each number starting at the end
        //        This_CharNum = Strings.Mid(Text_Input, I, 1);
        //        //multiply by the weighting Switch which is 3,1,3,1...
        //        //and add the sum together
        //        PreCheckTotal = PreCheckTotal + This_CharNum * Switch;
        //        //change Switch for next calculation
        //        Switch = 4 - Switch;
        //    }
        //    //Find the Check_Digit by finding the smallest number that = a multiple of 10
        //    I = (PreCheckTotal % 10);
        //    if (I != 0)
        //    {
        //        Check_Digit = (10 - I);
        //    }
        //    else
        //    {
        //        Check_Digit = 0;
        //    }
        //    MOD10 = Conversion.Str(Check_Digit);
        //}

    }
}
