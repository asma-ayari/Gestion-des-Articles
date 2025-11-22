using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;
using WebApplication2.Models;
using WebApplication2.Models.Help;
using WebApplication2.Models.Repositories;
using WebApplication2.ViewModels;

namespace WebApplication2.Controllers
{
    public class PanierController : Controller
    {
        readonly IProductRepository productRepository;
        readonly IOrderRepository orderRepository;
        private readonly UserManager<IdentityUser> userManager;

        public PanierController(IProductRepository productRepository,
        IOrderRepository orderRepository,
        UserManager<IdentityUser> userManager)
        {
            this.productRepository = productRepository;
            this.orderRepository = orderRepository;
            this.userManager = userManager;
        }

        public ActionResult Index()
        {
            ViewBag.Liste = ListeCart.Instance.Items;
            ViewBag.total = ListeCart.Instance.GetSubTotal();
            return View();
        }

        public ActionResult AddProduct(int id)
        {
            Product pp = productRepository.GetById(id);
            ListeCart.Instance.AddItem(pp);
            ViewBag.Liste = ListeCart.Instance.Items;
            ViewBag.total = ListeCart.Instance.GetSubTotal();
            return View();
        }

        [HttpPost]
        public ActionResult PlusProduct(int id)
        {
            Product pp = productRepository.GetById(id);
            ListeCart.Instance.AddItem(pp);

            Item trouve = ListeCart.Instance.Items.FirstOrDefault(a => a.Prod.ProductId == pp.ProductId);

            var results = new
            {
                ct = 1,
                Total = ListeCart.Instance.GetSubTotal(),
                Quatite = trouve.quantite,
                TotalRow = trouve.TotalPrice
            };

            return Json(results);
        }

        [HttpPost]
        public ActionResult MinusProduct(int id)
        {
            Product pp = productRepository.GetById(id);
            ListeCart.Instance.SetLessOneItem(pp);

            Item trouve = ListeCart.Instance.Items.FirstOrDefault(a => a.Prod.ProductId == pp.ProductId);

            if (trouve != null)
            {
                var results = new
                {
                    Total = ListeCart.Instance.GetSubTotal(),
                    Quatite = trouve.quantite,
                    TotalRow = trouve.TotalPrice,
                    ct = 1
                };
                return Json(results);
            }
            else
            {
                return Json(new { ct = 0 });
            }
        }

        [HttpPost]
        public ActionResult RemoveProduct(int id)
        {
            Product pp = productRepository.GetById(id);
            ListeCart.Instance.RemoveItem(pp);

            return Json(new
            {
                Total = ListeCart.Instance.GetSubTotal(),
            });
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Checkout()
        {
            if (!User.Identity.IsAuthenticated)
                return RedirectToAction("Login", "Account", new { returnUrl = Request.Path });

            if (!ListeCart.Instance.Items.Any())
            {
                TempData["ErrorMessage"] = "Votre panier est vide.";
                return RedirectToAction("Index");
            }

            var user = await userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account", new { returnUrl = Request.Path });

            var cartItems = ListeCart.Instance.Items.ToList();
            var totalAmount = ListeCart.Instance.GetSubTotal();

            var userNameParts = user.UserName?.Split(' ') ?? new string[0];
            var firstName = userNameParts.Length > 0 ? userNameParts[0] : "";
            var lastName = userNameParts.Length > 1 ? string.Join(" ", userNameParts.Skip(1)) : "";

            var viewModel = new OrderViewModel
            {
                FirstName = firstName,
                LastName = lastName,
                Email = user.Email,
                Phone = "",
                Address = "",
                PaymentMethod = "Carte",
                CartItems = cartItems.Select(item => new CartItemViewModel
                {
                    ProductName = item.Prod.Name,
                    Quantity = item.quantite,
                    Price = item.Prod.Price
                }).ToList(),
                TotalAmount = totalAmount
            };

            return View(viewModel);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(OrderViewModel model)
        {
            ModelState.Remove("CartItems");
            ModelState.Remove("TotalAmount");

            if (!ModelState.IsValid)
            {
                await ReloadCartData(model);
                return View(model);
            }

            if (string.IsNullOrWhiteSpace(model.FirstName) ||
                string.IsNullOrWhiteSpace(model.LastName) ||
                string.IsNullOrWhiteSpace(model.Email) ||
                string.IsNullOrWhiteSpace(model.Address) ||
                string.IsNullOrWhiteSpace(model.PaymentMethod))
            {
                ModelState.AddModelError("", "Veuillez remplir tous les champs obligatoires.");
                await ReloadCartData(model);
                return View(model);
            }

            try
            {
                var user = await userManager.GetUserAsync(User);
                if (user == null)
                {
                    TempData["ErrorMessage"] = "Utilisateur non authentifié.";
                    return RedirectToAction("Login", "Account");
                }

                if (!ListeCart.Instance.Items.Any())
                {
                    TempData["ErrorMessage"] = "Votre panier est vide.";
                    return RedirectToAction("Index");
                }

                var cartItems = ListeCart.Instance.Items.ToList();

                var order = new Order
                {
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    Email = model.Email,
                    Phone = model.Phone ?? "Non fourni",
                    Address = model.Address,
                    PaymentMethod = model.PaymentMethod,
                    TotalAmount = ListeCart.Instance.GetSubTotal(),
                    OrderDate = DateTime.Now,
                    UserId = user.Id,
                    Status = "Confirmée",
                    Items = cartItems.Select(item => new OrderItem
                    {
                        ProductId = item.Prod.ProductId,
                        ProductName = item.Prod.Name,
                        Quantity = item.quantite,
                        Price = item.Prod.Price
                    }).ToList()
                };

                orderRepository.Add(order);

                ListeCart.Instance.Items.Clear();

                TempData["SuccessMessage"] = "Votre commande a été passée avec succès !";

                return RedirectToAction("Confirmation", new { id = order.Id });
            }
            catch
            {
                TempData["ErrorMessage"] = "Une erreur est survenue lors du traitement.";
                await ReloadCartData(model);
                return View(model);
            }
        }

        private async Task ReloadCartData(OrderViewModel model)
        {
            var cartItems = ListeCart.Instance.Items.ToList();
            model.CartItems = cartItems.Select(item => new CartItemViewModel
            {
                ProductName = item.Prod.Name,
                Quantity = item.quantite,
                Price = item.Prod.Price
            }).ToList();
            model.TotalAmount = ListeCart.Instance.GetSubTotal();
        }

        public IActionResult Confirmation(int id)
        {
            var order = orderRepository.GetById(id);

            if (order == null)
            {
                TempData["ErrorMessage"] = "Commande non trouvée.";
                return RedirectToAction("Index");
            }

            return View(order);
        }
    }
}
