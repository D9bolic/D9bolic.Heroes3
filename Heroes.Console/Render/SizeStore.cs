using System;
using System.Collections.Generic;
using System.Text;

namespace Heroes.UI.Console.Render
{
    internal interface ISizeStore
    {
        int Height { get; set; }
        
        int Width { get; set; }

        void Reset();
    }

    internal class SizeStore : ISizeStore
    {
        public int Height { get; set; }

        public int Width { get; set; }

        public void Reset()
        {
            Height = 0;
            Width = 0;
        }
    }
}
