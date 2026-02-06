namespace Login_Registion.Models
{
    public class User
    {
        public int UserId { get; set; }

        public string FristName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public string Password { get; set; }

        public int IsActive { get; set; } = 1;  // Default value set to 1 (active)

        public DateTime CreatedOn { get; set; } = DateTime.Now; // Default to current date and time



    }
}
