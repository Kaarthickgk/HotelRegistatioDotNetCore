using HotelRegistration.Models;
using System.Data.SqlClient;

namespace HotelRegistration.Dal
{
   
    public class HotelDal
    {

        private readonly String _connectionString;

        public HotelDal(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("Myconnection");
        }

        public void AddCheckIn(HotelCheckInModel checkIn)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO HotelCheckIn (GuestName, RoomNumber, CheckInDate, NumberOfNights, ContactNumber, Email) " +
                    "VALUES (@GuestName, @RoomNumber, @CheckInDate, @NumberOfNights, @ContactNumber, @Email)", con);
                cmd.Parameters.AddWithValue("@GuestName", checkIn.GuestName);
                cmd.Parameters.AddWithValue("@RoomNumber", checkIn.RoomNumber);
                cmd.Parameters.AddWithValue("@CheckInDate", checkIn.CheckInDate);
                cmd.Parameters.AddWithValue("@NumberOfNights", checkIn.NumberOfNights);
                cmd.Parameters.AddWithValue("@ContactNumber", checkIn.ContactNumber ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Email", checkIn.Email ?? (object)DBNull.Value);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

    }
}
