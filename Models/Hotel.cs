using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace cloudFinal.Models
{
    public class Hotel
    {
        public string id { get; set; }              // מזהה ייחודי
        public string HotelName { get; set; }        // שם המלון
        public double Stars { get; set; }
        public bool HasPool { get; set; }

        public Room[] Rooms { get; set; }             // חדרים
        public Employee[] Employees { get; set; }   //עובדי המלון
        public override string ToString()
        {
            string result = "";

            result += "Hotel ID: " + id + "\n";
            result += "Hotel Name: " + HotelName + "\n";
            result += "Stars: " + Stars + "\n";
            result += "Has Pool: " + HasPool + "\n";

            result += "Rooms:\n";
            if (Rooms != null)
            {
                for (int i = 0; i < Rooms.Length; i++)
                {
                    result += "  Room " + Rooms[i].RoomNumber +
                              " | " + Rooms[i].RoomType +
                              " | " + Rooms[i].PricePerNight +
                              " | Rating " + Rooms[i].Rating + "\n";
                }
            }

            result += "Employees:\n";
            if (Employees != null)
            {
                for (int i = 0; i < Employees.Length; i++)
                {
                    result += "  " + Employees[i].FirstName + " " +
                              Employees[i].LastName +
                              " | " + Employees[i].Role +
                              " | Salary " + Employees[i].Salary + "\n";
                }
            }

            return result;
        }

        public static List<Hotel> ConvertStringIntoList(string hotelAsStr)
        {
            if (string.IsNullOrEmpty(hotelAsStr)) return new List<Hotel>();
            return System.Text.Json.JsonSerializer.Deserialize<List<Hotel>>(hotelAsStr);
        }
    }

}
