using System;
using System.Media;

namespace poepart03
{
    public class voice_greeting
    {
        internal void greet()
        {
            throw new NotImplementedException();
            string auto_path = AppDomain.CurrentDomain.BaseDirectory.Replace(@"\bin\Debug\", @"C:\Users\Student\source\repos\poepart03");


            SoundPlayer greetMe = new SoundPlayer(auto_path);
            //then greet
            greetMe.Play();


        }//end of greet method



    }//end of class
}//end of namespace
       


       