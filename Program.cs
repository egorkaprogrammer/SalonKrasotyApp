using System;
using System.Collections.Generic;
using System.Text;
using SalonKrasotyApp.ModelEF;

namespace SalonKrasotyApp
{
    public static class Program
    {
        public static BeautySalonDB Db = new BeautySalonDB();
        public static ModelLitera.LiteraDB Litera = new ModelLitera.LiteraDB();
        public static List<int> SelectedIds = new List<int>();
    }
}