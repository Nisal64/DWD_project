using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using DWD_project.Data;
using System;
using System.Linq;

namespace DWD_project.Models;

public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using (var context = new DWD_projectContext(
            serviceProvider.GetRequiredService<
                DbContextOptions<DWD_projectContext>>()))
        {
            // 1. Seed Members (only if empty)
            if (!context.Member.Any())
            {
                context.Member.AddRange(
                    new Member
                    {
                        FirstName = "John",
                        LastName = "Doe",
                        Email = "john@example.com",
                        Password = "Password123", // In a real app, this would be hashed
                        RegistrationDate = DateTime.Now,
                        EventPreferences = "Music, Technology"
                    },
                    new Member
                    {
                        FirstName = "Jane",
                        LastName = "Smith",
                        Email = "jane@example.com",
                        Password = "Password123",
                        RegistrationDate = DateTime.Now,
                        EventPreferences = "Art, Culture"
                    }
                );
                context.SaveChanges();
            }

            // 2. Seed Events (only if empty)
            if (!context.Event.Any())
            {
                context.Event.AddRange(
                    new Event
                    {
                        Name = "Tech Workshop 2026",
                        Description = "A deep dive into ASP.NET Core MVC development.",
                        Category = "Workshop",
                        StartDate = DateTime.Parse("2026-06-15 09:00:00"),
                        EndDate = DateTime.Parse("2026-06-15 17:00:00"),
                        Venue = "Innovation Hub, Hall A",
                        TicketPrice = 25.00M,
                        TotalTickets = 50
                    },
                    new Event
                    {
                        Name = "Grand Orchestral Night",
                        Description = "Classical music performance by the Metropolitan Council.",
                        Category = "Concert",
                        StartDate = DateTime.Parse("2026-07-20 19:30:00"),
                        EndDate = DateTime.Parse("2026-07-20 22:00:00"),
                        Venue = "City Opera House",
                        TicketPrice = 75.50M,
                        TotalTickets = 150
                    }
                );
                context.SaveChanges();
            }

            // 3. Seed Bookings (only if empty and we have data to link to)
            if (!context.Booking.Any() && context.Member.Any() && context.Event.Any())
            {
                var firstMember = context.Member.First();
                var firstEvent = context.Event.First();

                context.Booking.Add(new Booking
                {
                    MemberID = firstMember.MemberID,
                    EventID = firstEvent.EventID,
                    BookingDate = DateTime.Now,
                    NumberOfTickets = 2,
                    SeatType = "Standard",
                    TotalPrice = firstEvent.TicketPrice * 2
                });
            }

            // 4. Seed Reviews (only if empty)
            if (!context.Review.Any() && context.Member.Any() && context.Event.Any())
            {
                context.Review.Add(new Review
                {
                    MemberID = context.Member.First().MemberID,
                    EventID = context.Event.First().EventID,
                    Rating = 5,
                    Comment = "Excellent workshop, very informative!",
                    ReviewDate = DateTime.Now
                });
            }

            // 5. Seed Inquiries (only if empty)
            if (!context.Inquiry.Any())
            {
                context.Inquiry.Add(new Inquiry
                {
                    Name = "Guest User",
                    Email = "guest@example.com",
                    Subject = "Membership Question",
                    Message = "How do I upgrade to a premium membership?",
                    InquiryDate = DateTime.Now,
                    Status = "New"
                });
            }

            context.SaveChanges();
        }
    }
}