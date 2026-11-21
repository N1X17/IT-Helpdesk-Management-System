
using ITHMS.Models;
using ITHMS.Models.Enums;
using Microsoft.AspNetCore.Identity;
using System.Runtime.Serialization;
using System.Security;

namespace ITHMS.Services
{
    // Stores and manages helpdesk data.
    public static class HelpdeskStore
    {
        // Lists to store users, tickets and comments.
        public static List<User> Users = new List<User>();
        public static List<Ticket> Tickets = new List<Ticket>();
        public static List<TicketComment> Comments =new List<TicketComment>();
        private static int nextTicketId = 1;
        private static int nextCommentId = 1;

        // Adds sample users to the system.
        static HelpdeskStore()
        {
            Users.Add(new User() { UserId = 1, FullName = "Demo Employee", Email = "employee@example.com", Password = "Demo123!", Role = UserRole.Employee });
            Users.Add(new User() { UserId = 2, FullName = "Demo Technician", Email = "technician@example.com", Password = "Demo123!", Role = UserRole.Technician });
            Users.Add(new User() { UserId = 3, FullName = "Demo Administrator", Email = "admin@example.com", Password = "Demo123!", Role = UserRole.Administrator }); 
        }

        // Returns all users.
        public static List<User> GetUsers()
        {
            return Users;
        }

        public static User RegisterEmployee(string fullName, string email, string password)
        {
            fullName = fullName.Trim();
            email=email.Trim();
            if (string.IsNullOrWhiteSpace(fullName))
                throw new ArgumentException("Full name is required");
            if (string.IsNullOrWhiteSpace(email)) 
                throw new ArgumentException("Email is required");
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Password is required");

            if(Users.Any(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException("An account with this email exists.");
            }

            User newUser = new User
            {
                UserId = Users.Count == 0 ? 1 : Users.Max(u => u.UserId + 1),
                FullName = fullName,
                Email = email,
                Password = password,
                Role = UserRole.Employee
            };
            Users.Add(newUser);
            return newUser;
        }

        // Returns all tickets.
        public static List<Ticket> GetTickets()
        {
            return Tickets;
        }

        // Finds a ticket using its ID. retuen value might be null
        public static Ticket? GetTicket(int id) 
        {
            foreach (Ticket ticket in Tickets)
            {
                if (ticket.TicketId == id)
                {
                    return ticket;
                }
            }

            return null;
        }

        // Creates a new ticket.
        public static Ticket CreateTicket(int userId, string title, string description, TicketPriority priority, string category)
        {
            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(description))
            {
                throw new Exception("Title and description cannot be empty.");
            }

            Ticket ticket = new ()
            {
                TicketId = nextTicketId,
                UserId = userId,
                Title = title,
                Description = description,
                Priority = priority,
                Category = category,
                Status = TicketStatus.Open,
                CreatedAt = DateTime.Now
            };

            Tickets.Add(ticket);
            nextTicketId++;
            return ticket;
        }

        // Changes a ticket's status.
        public static void UpdateStatus(int ticketId, TicketStatus status)
        {
            Ticket? ticket = GetTicket(ticketId); //nullable 
            if (ticket == null)
            {
                throw new Exception("Ticket not found.");
            }
            ticket.Status = status;
        }

        // Assigns a technician to a ticket.
        public static void AssignTechnician(int ticketId, int technicianId)
        {
            Ticket? ticket = GetTicket(ticketId);
            if (ticket == null)
            {
                throw new Exception("Ticket not found.");
            }
            ticket.AssignedTechnicianId = technicianId;
        }

        // Returns comments belonging to a ticket.
        public static List<TicketComment> GetComments(int ticketId)
        {
            List<TicketComment> result =new List<TicketComment>();
            foreach (TicketComment comment in Comments)
            {
                if (comment.TicketId == ticketId)
                {
                    result.Add(comment);
                }
            }
            return result;
        }

        // Adds a comment to a ticket.
        public static void AddComment(int ticketId, int userId, string message)
        {
            if (GetTicket(ticketId) == null)
            {
                throw new Exception("Ticket not found.");
            }

            if (string.IsNullOrWhiteSpace(message))
            {
                throw new Exception("Comment cannot be empty.");
            }

            TicketComment comment = new TicketComment()
            { CommentId = nextCommentId, TicketId = ticketId, UserId = userId, Message = message.Trim() };
            Comments.Add(comment);
            nextCommentId++;
        }

        public static User? ValidateLogin(string email,  string password)
        {
            return Users.FirstOrDefault(u =>
                u.Email.Equals(email.Trim(), StringComparison.OrdinalIgnoreCase)
                && u.Password == password);
        }

        // TODO Phase 2:
        // Ensure only an authenticated Administrator can access the Create User functionality.
        // Replace plaintext password storage with secure password hashing.
        //Only for admin usage 
        public static User CreateUser(string fullName, string email, string password, UserRole role)
        {
            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password)) {

                throw new ArgumentException("All fields required.");
            }

            fullName = fullName.Trim();
            email = email.Trim();
            password = password.Trim();

            if (Users.Any(u => u.Email.ToLower() == email.ToLower()))
            {
                throw new InvalidOperationException("An account with this email already exists.");
            }

            int newID = Users.Count == 0 ? 1 : Users.Max(u => u.UserId) + 1;
            User newUser = new User { UserId = newID, FullName = fullName, Email = email, Password = password, Role = role };
            Users.Add(newUser);
            return newUser;
        }
    }
}
