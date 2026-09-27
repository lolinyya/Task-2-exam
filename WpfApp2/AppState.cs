using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfApp2.Models;

namespace WpfApp2
{
    public static class AppState
    {
        public static WpfApp2.Models.User? CurrentUser { get; set; }
    }

}