using DataAccessLayer.Entity;
using DataAccessLayer.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Teknoroma.Business.Concrete
{
    public class SupportTicketManager
    {
        private readonly Repository<SupportTicket> ticketRepository = new Repository<SupportTicket>();

        public SupportTicketManager(){}

        public void CreateTicket(SupportTicket ticket)
        {
            ticket.Status = "Bekliyor";
            ticketRepository.Add(ticket);
        }

        public void UpdateTicketStatus(int ticketId, string newStatus)
        {
            var ticket = ticketRepository.Get(x => x.Id == ticketId);
            if (ticket == null)
            {
                throw new Exception("Belirtilen sorun kaydı bulunamadı.");
            }

            ticket.Status = newStatus;
            ticketRepository.Update(ticket);
        }

        public List<SupportTicket> GetPendingTickets()
        {
            return ticketRepository.GetAll(x => x.IsActive && x.Status != "Tamamlandı").ToList();
        }

        public void AddTicket(SupportTicket ticket)
        {
            if (ticket.CreatedDate == default(DateTime))
            {
                ticket.CreatedDate = DateTime.Now;
            }

            ticketRepository.Add(ticket);
        }

        public List<SupportTicket> GetTicketsByUserId(int userId)
        {
            return ticketRepository.GetAll(x => x.ReportedByUserId == userId)
                                    .OrderByDescending(x => x.CreatedDate)
                                    .ToList();
        }

        public List<SupportTicket> GetAllTickets()
        {
            return ticketRepository.GetAll().ToList();
        }

        public SupportTicket GetTicketById(int id)
        {
            return ticketRepository.Get(x => x.Id == id);
        }

        public void UpdateTicket(SupportTicket ticket)
        {
            ticketRepository.Update(ticket);
        }
    }
}