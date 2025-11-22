using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebApplication2.ViewModels
{
    public class OrderViewModel
    {
        [Required(ErrorMessage = "Le prénom est obligatoire")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "L'email est obligatoire")]
        [EmailAddress(ErrorMessage = "Email invalide")]
        public string Email { get; set; }

        public string Phone { get; set; }

        [Required(ErrorMessage = "L'adresse est obligatoire")]
        public string Address { get; set; }

        [Required(ErrorMessage = "La méthode de paiement est obligatoire")]
        public string PaymentMethod { get; set; }

        public List<CartItemViewModel> CartItems { get; set; }
        public float TotalAmount { get; set; }
    }

  
}