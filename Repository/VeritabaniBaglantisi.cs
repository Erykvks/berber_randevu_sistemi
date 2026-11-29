using System;
using MySql.Data.MySqlClient;

namespace berber_randevu_sistemi.Repository
{
    
    public class VeritabaniBaglantisi
    {
        
        private static string baglantiCumlesi = "Server=localhost;Port=3306;Database=BerberDB;Uid=root;Pwd=erykvks;";

        
        public static MySqlConnection BaglantiGetir()
        {
            return new MySqlConnection(baglantiCumlesi);
        }
    }
}