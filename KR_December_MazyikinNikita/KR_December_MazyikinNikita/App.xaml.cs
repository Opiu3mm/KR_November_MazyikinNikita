using KR_December_MazyikinNikita.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace KR_December_MazyikinNikita
{
    /// <summary>
    /// Логика взаимодействия для App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static KR_December_MazyikinnNIkitaEntities2 DB = new KR_December_MazyikinnNIkitaEntities2();
        public static Users LogedUser;
    }
}
