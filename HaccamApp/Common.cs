using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HaccamApp
{
    internal class Common
    {
    }//-class-//
    public class CommonScripts
    {
        public string get_ZodiacSign(DateTime birthdate){
            int day = birthdate.Day;
            int month = birthdate.Month;
            return (month == 3 && day >= 21) || (month == 4 && day <= 19) ? "Koç"
            : (month == 4 && day >= 20) || (month == 5 && day <= 20) ? "Boğa"
            : (month == 5 && day >= 21) || (month == 6 && day <= 20) ? "İkizler"
            : (month == 6 && day >= 21) || (month == 7 && day <= 22) ? "Yengeç"
            : (month == 7 && day >= 23) || (month == 8 && day <= 22) ? "Aslan"
            : (month == 8 && day >= 23) || (month == 9 && day <= 22) ? "Başak"
            : (month == 9 && day >= 23) || (month == 10 && day <= 22) ? "Terazi"
            : (month == 10 && day >= 23) || (month == 11 && day <= 21) ? "Akrep"
            : (month == 11 && day >= 22) || (month == 12 && day <= 21) ? "Yay"
            : (month == 12 && day >= 22) || (month == 1 && day <= 19) ? "Oğlak"
            : (month == 1 && day >= 20) || (month == 2 && day <= 18) ? "Kova"
            : "Balık";
        }//-string-//
    }//-class-//
    public static class CommonUI{

    }//-class-//
}//-namespace-//
