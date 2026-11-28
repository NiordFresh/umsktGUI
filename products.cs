using System.Collections.Generic;

namespace umsktgui
{
    class ProductData
    {
        public string[] Binks;
        public string Channel;
        public string Sequence;
        public ProductData(string[] binks, string channel, string sequence) { Binks = binks; Channel = channel; Sequence = sequence; }
    }

    static class Products
    {
        public static readonly Dictionary<string, ProductData> List = new Dictionary<string, ProductData>
        {
            // Windows 98
            { "Windows 98 (Retail)",                            new ProductData(new[] { "02" }, "0", "0") },
            { "Windows 98 (MSDN Retail)",                       new ProductData(new[] { "02" }, "335", "0") },
            { "Windows 98 (Microsoft Select Retail)",           new ProductData(new[] { "02" }, "270", "0") },
            { "Windows 98 (OEM)",                               new ProductData(new[] { "03" }, "776", "0") },
            { "Windows 98 (Dell Inspiron OEM?)",                new ProductData(new[] { "03" }, "701", "0") },
            // Windows 2000
            { "Windows 2000 Professional (Retail)",        new ProductData(new[] { "12" }, "0", "0") },
            { "Windows 2000 Professional (MSDN Retail)",        new ProductData(new[] { "12" }, "335", "0") },
            { "Windows 2000 Professional (Microsoft Select Retail)", new ProductData(new[] { "12" }, "270", "0") },
            { "Windows 2000 Professional (OEM)",                new ProductData(new[] { "13" }, "2", "0") },
            { "Windows 2000 Server",                            new ProductData(new[] { "0A" }, "2", "0") },
            // Windows ME
            { "Windows ME (Retail)",                       new ProductData(new[] { "1C" }, "0", "0") },
            { "Windows ME (MSDN Retail)",                       new ProductData(new[] { "1C" }, "335", "0") },
            { "Windows ME (Microsoft Select Retail)",           new ProductData(new[] { "1C" }, "270", "0") },
            { "Windows ME (OEM)",                               new ProductData(new[] { "1D" }, "2", "0") },
            // Windows XP Home Edition Edition
            { "Windows XP Home Edition (Retail)",              new ProductData(new[] { "2A" }, "005", "0") },
            { "Windows XP Home Edition (60 Day Trial)",        new ProductData(new[] { "2A" }, "337", "0") },
            { "Windows XP Home Edition (OEM:COA)",                      new ProductData(new[] { "2B" }, "402", "0") },
            { "Windows XP Home Edition (OEM:SLP)",                        new ProductData(new[] { "2B" }, "119", "1") },
            { "Windows XP Home Edition (OEM:SLP Acer)",                   new ProductData(new[] { "2B" }, "119", "100") },
            { "Windows XP Home Edition (OEM:SLP Compaq)",                 new ProductData(new[] { "2B" }, "119", "101") },
            { "Windows XP Home Edition (OEM:SLP Dell/Averatec)",          new ProductData(new[] { "2B" }, "119", "102") },
            { "Windows XP Home Edition (OEM:SLP eMachines)",              new ProductData(new[] { "2B" }, "119", "103") },
            { "Windows XP Home Edition (OEM:SLP Hewlett-Packard & Compaq)", new ProductData(new[] { "2B" }, "119", "106") },
            { "Windows XP Home Edition (OEM:SLP IBM)",                    new ProductData(new[] { "2B" }, "119", "107") },
            { "Windows XP Home Edition (OEM:SLP Samsung)",                new ProductData(new[] { "2B" }, "119", "108") },
            { "Windows XP Home Edition (OEM:SLP NEC & Packard Bell)",     new ProductData(new[] { "2B" }, "119", "109") },
            { "Windows XP Home Edition (OEM:SLP Sony)",                   new ProductData(new[] { "2B" }, "119", "110") },
            { "Windows XP Home Edition (OEM:SLP Toshiba)",                new ProductData(new[] { "2B" }, "119", "111") },
            { "Windows XP Home Edition (OEM:SLP MaxData)",                new ProductData(new[] { "2B" }, "119", "113") },
            { "Windows XP Home Edition (OEM:SLP Hitachi)",                new ProductData(new[] { "2B" }, "119", "114") },
            { "Windows XP Home Edition (OEM:SLP Fujitsu-Siemens)",        new ProductData(new[] { "2B" }, "119", "117") },
            { "Windows XP Home Edition (OEM:SLP Medion)",                 new ProductData(new[] { "2B" }, "119", "126") },
            { "Windows XP Home Edition (OEM:SLP Cicero)",                 new ProductData(new[] { "2B" }, "119", "133") },
            { "Windows XP Home Edition (OEM:SLP Everex)",                 new ProductData(new[] { "2B" }, "119", "134") },
            { "Windows XP Home Edition (OEM:SLP Legend/Lenovo)",          new ProductData(new[] { "2B" }, "119", "155") },
            { "Windows XP Home Edition (OEM:SLP TCL)",                    new ProductData(new[] { "2B" }, "119", "160") },
            { "Windows XP Home Edition (OEM:SLP Hedy)",                   new ProductData(new[] { "2B" }, "119", "166") },
            { "Windows XP Home Edition (OEM:SLP Tsinghua Tongfang Computer)", new ProductData(new[] { "2B" }, "119", "179") },
            { "Windows XP Home Edition (OEM:SLP Type: -Tablet [Seq 307])", new ProductData(new[] { "2B" }, "119", "307") },
            { "Windows XP Home Edition (OEM:SLP Type: -Tablet [Seq 329])", new ProductData(new[] { "2B" }, "119", "329") },
            { "Windows XP Home Edition (OEM:SLP ViewSonic)",              new ProductData(new[] { "2B" }, "119", "1074") },
            // Windows XP Professional 
            { "Windows XP Professional (Retail)",              new ProductData(new[] { "2C" }, "005", "0") },
            { "Windows XP Professional (60 Day Trial)",        new ProductData(new[] { "2C" }, "337", "0") },
            { "Windows XP Professional (OEM:COA)",                           new ProductData(new[] { "2D" }, "402", "0") },
            { "Windows XP Professional (OEM:SLP)",                        new ProductData(new[] { "2D" }, "005", "1") },
            { "Windows XP Professional (OEM:SLP Acer)",                   new ProductData(new[] { "2D" }, "005", "100") },
            { "Windows XP Professional (OEM:SLP Compaq)",                 new ProductData(new[] { "2D" }, "005", "101") },
            { "Windows XP Professional (OEM:SLP Dell/Averatec)",          new ProductData(new[] { "2D" }, "005", "102") },
            { "Windows XP Professional (OEM:SLP eMachines)",              new ProductData(new[] { "2D" }, "005", "103") },
            { "Windows XP Professional (OEM:SLP Hewlett-Packard & Compaq)", new ProductData(new[] { "2D" }, "005", "106") },
            { "Windows XP Professional (OEM:SLP IBM)",                    new ProductData(new[] { "2D" }, "005", "107") },
            { "Windows XP Professional (OEM:SLP Samsung)",                new ProductData(new[] { "2D" }, "005", "108") },
            { "Windows XP Professional (OEM:SLP NEC & Packard Bell)",     new ProductData(new[] { "2D" }, "005", "109") },
            { "Windows XP Professional (OEM:SLP Sony)",                   new ProductData(new[] { "2D" }, "005", "110") },
            { "Windows XP Professional (OEM:SLP Toshiba)",                new ProductData(new[] { "2D" }, "005", "111") },
            { "Windows XP Professional (OEM:SLP MaxData)",                new ProductData(new[] { "2D" }, "005", "113") },
            { "Windows XP Professional (OEM:SLP Hitachi)",                new ProductData(new[] { "2D" }, "005", "114") },
            { "Windows XP Professional (OEM:SLP Fujitsu-Siemens)",        new ProductData(new[] { "2D" }, "005", "117") },
            { "Windows XP Professional (OEM:SLP Medion)",                 new ProductData(new[] { "2D" }, "005", "126") },
            { "Windows XP Professional (OEM:SLP Cicero)",                 new ProductData(new[] { "2D" }, "005", "133") },
            { "Windows XP Professional (OEM:SLP Everex)",                 new ProductData(new[] { "2D" }, "005", "134") },
            { "Windows XP Professional (OEM:SLP Legend/Lenovo)",          new ProductData(new[] { "2D" }, "005", "155") },
            { "Windows XP Professional (OEM:SLP TCL)",                    new ProductData(new[] { "2D" }, "005", "160") },
            { "Windows XP Professional (OEM:SLP Hedy)",                   new ProductData(new[] { "2D" }, "005", "166") },
            { "Windows XP Professional (OEM:SLP Tsinghua Tongfang Computer)", new ProductData(new[] { "2D" }, "005", "179") },
            { "Windows XP Professional (OEM:SLP Type: -Tablet [Seq 307])", new ProductData(new[] { "2D" }, "005", "307") },
            { "Windows XP Professional (OEM:SLP Type: -Tablet [Seq 329])", new ProductData(new[] { "2D" }, "005", "329") },
            { "Windows XP Professional (OEM:SLP ViewSonic)",              new ProductData(new[] { "2D" }, "005", "1074") },
            // XP IA-64 / 64-bit edition
            { "Windows XP Professional IA-64",                           new ProductData(new[] { "2C" }, "311", "0") },

            { "Windows XP Professional VLK",                    new ProductData(new[] { "2E" }, "640", "0") },
            { "Windows XP Professional VLK v2",                    new ProductData(new[] { "2E" }, "704", "0") },
            { "Windows XP Professional VLK (Unused OEM BINK?)",          new ProductData(new[] { "2F" }, "640", "0") },
            // XP x64 Professional
            { "Windows XP x64 Professional (Retail)",         new ProductData(new[] { "66" }, "0", "0") },
            { "Windows XP x64 Professional (OEM)",            new ProductData(new[] { "67" }, "0", "0") },
            { "Windows XP x64 Professional VLK (Retail)",     new ProductData(new[] { "64" }, "652", "0") },
            { "Windows XP x64 Professional (Evaluation)", new ProductData(new[] { "64" }, "1", "0") }, // testowaæ trzeba
            { "Windows XP x64 Professional VLK (Unused OEM)", new ProductData(new[] { "65" }, "652", "0") },

            // Tablet PC Edition (VL) (nie ma sensu 
            { "Windows XP Tablet PC Edition (Retail)",              new ProductData(new[] { "2C" }, "360", "699") },
            { "Windows XP Tablet PC Edition (VL)",              new ProductData(new[] { "2E" }, "699", "699") },
            //
            { "Windows XP Professional K (Retail)",             new ProductData(new[] { "30" }, "0", "0") },
            { "Windows XP Professional K (OEM)",                new ProductData(new[] { "31" }, "0", "0") },
            { "Windows XP Professional Evaluation (Retail)",    new ProductData(new[] { "28" }, "112", "0") },
            { "Windows XP Professional Evaluation (OEM)",       new ProductData(new[] { "29" }, "112", "0") },
            // Windows XP Media Center Edition [do sprawdzenia]
            { "Windows XP Media Center Edition (Retail)",          new ProductData(new[] { "2C" }, "005", "0") },
            { "Windows XP Media Center Edition (OEM:COA)",         new ProductData(new[] { "2D" }, "402", "0") },
            { "Windows XP Media Center Edition (OEM:SLP)",         new ProductData(new[] { "2D" }, "005", "1") },

            // Windows XP Media Center Edition 2005 [do sprawdzenia]
            { "Windows XP Media Center Edition 2005 (Retail)",     new ProductData(new[] { "2C" }, "005", "0") },
            { "Windows XP Media Center Edition 2005 (OEM:COA)",    new ProductData(new[] { "2D" }, "402", "0") },
            { "Windows XP Media Center Edition 2005 (OEM:SLP)",    new ProductData(new[] { "2D" }, "005", "1") },
            // XP Starter Edition
            { "Windows XP Starter Edition (Retail)",            new ProductData(new[] { "32" }, "0", "0") },
            { "Windows XP Starter Edition (OEM)",               new ProductData(new[] { "33" }, "0", "0") },
            // XP FLP
            { "Windows XP Fundamentals for Legacy PCs ",new ProductData(new[] { "2E" }, "1", "1") },
            { "Windows XP Fundamentals for Legacy PCs ( unused OEM)",   new ProductData(new[] { "2F" }, "1", "1") },
            // Windows Embedded POSReady 2009
            { "Windows Embedded POSReady 2009 (OEM v1)",                 new ProductData(new[] { "0D" }, "215", "0") },
            { "Windows Embedded POSReady 2009 (OEM v2)",                 new ProductData(new[] { "0D" }, "620", "0") },
            { "Windows Embedded POSReady 2009 (VL)",                 new ProductData(new[] { "0D" }, "621", "0") },
            { "Windows Embedded POSReady 2009 (125 Days Trial)",                 new ProductData(new[] { "0D" }, "622", "0") },
            { "Windows Embedded POSReady 2009 (370 Days Trial)",                 new ProductData(new[] { "0D" }, "623", "0") },
            // Windows Embedded Standard 2009
            { "Windows Embedded Standard 2009 (OEM)",                 new ProductData(new[] { "0D" }, "900", "0") },
            { "Windows Embedded Standard 2009 (Evaluation)",                 new ProductData(new[] { "0D" }, "992 ", "0") },
            { "Windows Embedded Standard 2009 (370 Days Trial)",                 new ProductData(new[] { "0D" }, "997", "0") },
            { "Windows Embedded Standard 2009 (No Expiration Runtime)",                 new ProductData(new[] { "0D" }, "940", "0") },
            // Windows Longhorn
            { "Windows Longhorn 6.0.3683-4029 (Retail)",        new ProductData(new[] { "40" }, "100", "0") },
            { "Windows Longhorn 6.0.3683-4029 (OEM)",           new ProductData(new[] { "41" }, "100", "0") },
            { "Windows Longhorn 6.0.4033 (Retail)",             new ProductData(new[] { "54" }, "71", "0") },
            { "Windows Longhorn 6.0.4033 (OEM)",                new ProductData(new[] { "55" }, "71", "0") },
            { "Windows Longhorn 6.0.4039.0 - Pre PIDGENX (Retail)",             new ProductData(new[] { "74" }, "103", "0") },
            { "Windows Longhorn 6.0.4039.0 - Pre PIDGENX (OEM)",                new ProductData(new[] { "75" }, "103", "0") },
            // Windows Server 2003 (trzeba sprawdziæ)
            { "Windows Server 2003 (Retail)",                   new ProductData(new[] { "54" }, "071", "0") },
            { "Windows Server 2003 (OEM)",                      new ProductData(new[] { "55" }, "132", "0") },

            { "Windows Server 2003 VLK (Retail)",               new ProductData(new[] { "5A" }, "640", "0") },
            { "Windows Server 2003 VLK (Unused OEM)",           new ProductData(new[] { "5B" }, "640", "0") },

            { "Windows Server 2003 x64 (Retail)",            new ProductData(new[] { "68" }, "0", "0") },
            { "Windows Server 2003 x64 (OEM)",               new ProductData(new[] { "69" }, "0", "0") },

            { "Windows Server 2003 x64 VLK (Retail)",        new ProductData(new[] { "6C" }, "1", "1") },
            { "Windows Server 2003 x64 VLK (Unused OEM)",    new ProductData(new[] { "6D" }, "1", "1") },
            // Office
            { "Office 2000 (Retail)",                           new ProductData(new[] { "04" }, "0", "0") },
            { "Office 2000 (OEM)",                              new ProductData(new[] { "05" }, "0", "0") },
            { "Office XP (Retail)",                             new ProductData(new[] { "22" }, "0", "0") },
            { "Office XP (OEM)",                                new ProductData(new[] { "23" }, "0", "0") },
            { "Office XP Applications (Retail)",                new ProductData(new[] { "20" }, "0", "0") },
            { "Office XP Applications (OEM)",                   new ProductData(new[] { "21" }, "0", "0") },
            { "Office 2003 Applications (Retail)",              new ProductData(new[] { "6E" }, "0", "0") },
            { "Office 2003 Applications (OEM)",                 new ProductData(new[] { "6F" }, "0", "0") },
            { "Office 2003 Small Business (Retail)",            new ProductData(new[] { "70" }, "0", "0") },
            { "Office 2003 Small Business (OEM)",               new ProductData(new[] { "71" }, "0", "0") },
            { "Office 2003 Student and Teacher",                new ProductData(new[] { "70" }, "1", "1") },
            { "Office 2003 Professional (Retail)",              new ProductData(new[] { "72" }, "0", "0") },
            { "Office 2003 Professional (OEM)",                 new ProductData(new[] { "73" }, "0", "0") },
            { "Office 2007 Applications (Retail)",              new ProductData(new[] { "7E" }, "0", "0") },
            { "Office 2007 Applications (OEM)",                 new ProductData(new[] { "7F" }, "0", "0") },
            { "Office 2007 Basic / Small Business (Retail)",    new ProductData(new[] { "80" }, "0", "0") },
            { "Office 2007 Basic / Small Business (OEM)",       new ProductData(new[] { "81" }, "0", "0") },
            { "Office 2007 Standard / Professional / Ultimate / Enterprise (Retail)", new ProductData(new[] { "82" }, "0", "0") },
            { "Office 2007 Standard / Professional / Ultimate / Enterprise (OEM)",    new ProductData(new[] { "83" }, "0", "0") },
            { "Office 2007 Hybrid (Retail)",                    new ProductData(new[] { "84" }, "0", "0") },
            { "Office 2007 Hybrid (OEM)",                       new ProductData(new[] { "85" }, "0", "0") },
            { "Office 2007 Home Edition & Student (Retail)",            new ProductData(new[] { "88" }, "0", "0") },
            { "Office 2007 Home Edition & Student (OEM)",               new ProductData(new[] { "89" }, "0", "0") },
            { "Office Accounting 2006/2007/2008/2009 (Retail)", new ProductData(new[] { "52" }, "0", "0") },
            { "Office Accounting 2006/2007/2008/2009 (OEM)",    new ProductData(new[] { "53" }, "0", "0") },
            { "Office Communicator 2007 (Retail)",              new ProductData(new[] { "0C" }, "0", "0") },
            { "Office Communicator 2007 (OEM)",                 new ProductData(new[] { "0D" }, "0", "0") },
            { "Office for Mac 2004 / 2008 (Retail)",           new ProductData(new[] { "18" }, "0", "0") },
            { "Office for Mac 2004 / 2008 (OEM)",              new ProductData(new[] { "19" }, "0", "0") },
            // VS .NET / .NET 2003
            { "Visual Studio .Net / .Net 2003 (Retail)",        new ProductData(new[] { "24" }, "0", "0") },
            { "Visual Studio .Net / .Net 2003 (OEM)",           new ProductData(new[] { "25" }, "0", "0") },
            // Visual Studio 2005 & 2008
            { "Visual Studio 2005 (Retail)",                    new ProductData(new[] { "52" }, "1", "1") },
            { "Visual Studio 2005 (OEM)",                       new ProductData(new[] { "53" }, "1", "1") },
            { "Visual Studio 2008 (Retail)",                    new ProductData(new[] { "78" }, "0", "0") },
            { "Visual Studio 2008 (OEM)",                       new ProductData(new[] { "79" }, "0", "0") },
            // Other Microsoft Products
            { "Expression Web 2007 / Sharepoint Server 2007 (Retail)", new ProductData(new[] { "76" }, "0", "0") },
            { "Expression Web 2007 / Sharepoint Server 2007 (OEM)",    new ProductData(new[] { "77" }, "0", "0") },
            { "Sharepoint Designer 2007 (Retail)",              new ProductData(new[] { "7C" }, "0", "0") },
            { "Sharepoint Designer 2007 (OEM)",                 new ProductData(new[] { "7D" }, "0", "0") },
            { "Identity Lifecycle Manager 2007 (Retail)",       new ProductData(new[] { "78" }, "1", "1") },
            { "Identity Lifecycle Manager 2007 (OEM)",          new ProductData(new[] { "79" }, "1", "1") },
            { "Commerce Server 2002 (Retail)",                  new ProductData(new[] { "0E" }, "0", "0") },
            { "Commerce Server 2002 (OEM)",                     new ProductData(new[] { "0F" }, "0", "0") },
            { "Passport Manager",                               new ProductData(new[] { "10" }, "0", "0") },
            { "Works Suite 2003 and 2004 (Retail)",             new ProductData(new[] { "20" }, "1", "1") },
            { "Works Suite 2003 and 2004 (OEM)",                new ProductData(new[] { "21" }, "1", "1") },
            { "PLUS! for Windows XP (Retail)",                  new ProductData(new[] { "08" }, "1", "1") },
            { "PLUS! for Windows XP (OEM)",                     new ProductData(new[] { "09" }, "1", "1") },
            { "Plus! Digital Media Edition for Windows XP (Retail)", new ProductData(new[] { "52" }, "1", "1") },
            { "Plus! Digital Media Edition for Windows XP (OEM)",    new ProductData(new[] { "53" }, "1", "1") },
            { "Internet Security and Acceleration (ISA) Server 2004 (Retail)", new ProductData(new[] { "06" }, "1", "1") },
            { "Internet Security and Acceleration (ISA) Server 2004 (OEM)",    new ProductData(new[] { "07" }, "1", "1") },
            // Windows CE
            { "Windows CE Platform Builder 3",                  new ProductData(new[] { "00" }, "1", "1") },
            { "Windows CE .Net Platform Builder 4",             new ProductData(new[] { "00" }, "1", "1") },
            { "Windows CE .Net Platform Builder 5",             new ProductData(new[] { "0D" }, "1", "1") },
            // Halo: Combat Evolved
            { "Halo: Combat Evolved",                           new ProductData(new[] { "50" }, "35", "0") },
            { "Halo: Combat Evolved (OEM)",                     new ProductData(new[] { "51" }, "35", "0") },
            { "Halo: Custom Edition",                           new ProductData(new[] { "50" }, "35", "0") },
            { "Halo: Custom Edition (OEM)",                     new ProductData(new[] { "51" }, "35", "0") },
            // Rise of Nations
            { "Rise Of Nations",                                new ProductData(new[] { "50" }, "91", "0") },
            { "Rise Of Nations: Thrones & Patriots",            new ProductData(new[] { "50" }, "100", "0") },
            { "Rise Of Nations: Gold",                          new ProductData(new[] { "50" }, "123", "0") },
        };
    }
}
