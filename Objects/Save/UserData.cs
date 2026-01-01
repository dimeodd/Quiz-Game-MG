using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuessWordMG.Objects.Data
{
    [Serializable]
    public class UserData
    {
        public string CultureName { get; set; }
        public int Record { get; set; }

        public CultureInfo GetCulture()
        {
            return new CultureInfo(CultureName);
        }
    }
}
