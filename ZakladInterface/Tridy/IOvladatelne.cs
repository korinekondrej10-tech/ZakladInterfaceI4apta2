using System;
using System.Collections.Generic;
using System.Text;

namespace ZakladInterface.Tridy
{
    public interface IOvladatelne
    {
        public bool JeZapnuto { get; set; }

        public void Zapni();

        public void Vypni();
    }
}
